using System.Data.SQLite;
using System.Globalization;

namespace My_Medical_Database
{
    /// <summary>The kind of input control a field gets in the editor.</summary>
    public enum FieldKind
    {
        Text,
        MultiLine,
        Combo,          // editable drop-down with suggested values
        Date,           // required date
        OptionalDate,   // date with a checkbox; unchecked = blank (e.g. "still ongoing")
        Time,
        Integer,
        Decimal,
        Practitioner,   // drop-down of practitioners; stores PractitionerID
        Bool,
        File            // file picker; stores bytes in the column and the name in FileNameColumn
    }

    public sealed class FieldDef
    {
        public required string Column { get; init; }
        public required string Label { get; init; }
        public FieldKind Kind { get; init; } = FieldKind.Text;
        public bool Required { get; init; }
        public string[] Options { get; init; } = [];
        public string? FileNameColumn { get; init; }
        /// <summary>
        /// Format used to store a Date/Time value. Needed for columns declared TIME/DATETIME, which the
        /// SQLite library parses back as DateTime and only understands ISO-style text for.
        /// Null = long date text (matches the rest of the app).
        /// </summary>
        public string? StorageFormat { get; init; }
    }

    /// <summary>Describes one section (table) that the generic editor can add/edit.</summary>
    public sealed class SectionDef
    {
        public required string Key { get; init; }          // matches groupBox1.Text in Form1
        public required string Table { get; init; }
        public string IdColumn { get; init; } = "ID";
        public required string SingularName { get; init; }  // "Condition", "Reading", ...
        public required FieldDef[] Fields { get; init; }
    }

    /// <summary>
    /// One reusable add/edit form for the simpler sections (conditions, readings, notes,
    /// insurance, documents, family history, contacts). Form1's Save and Cancel buttons drive it.
    /// </summary>
    public class RecordEditorForm : Form
    {
        private const int LabelX = 20, InputX = 175, InputWidth = 360, RowGap = 8;
        private static readonly Font LabelFont = new("Segoe UI", 9.75F, FontStyle.Bold);
        private static readonly Font InputFont = new("Segoe UI", 9.75F, FontStyle.Regular);

        private readonly SectionDef _section;
        private readonly string _dbPath;
        private readonly int? _recordId;
        private readonly Dictionary<string, Control> _inputs = [];

        // File field state (Documents)
        private byte[]? _fileBytes;
        private string? _fileName;
        private Label? _fileLabel;

        public SectionDef Section => _section;
        public bool IsEditing => _recordId.HasValue;

        public RecordEditorForm(SectionDef section, string dbPath, int? recordId)
        {
            _section = section;
            _dbPath = dbPath;
            _recordId = recordId;

            FormBorderStyle = FormBorderStyle.None;
            ControlBox = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = SystemColors.AppWorkspace;
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Text = section.SingularName;

            BuildLayout();
            if (IsEditing) LoadRecord();
        }

        private string ConnectionString => $"Data Source={_dbPath};Version=3;";

        private void BuildLayout()
        {
            var title = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = IsEditing ? Color.Blue : SystemColors.Highlight,
                Location = new Point(LabelX, 10),
                Text = (IsEditing ? "Edit " : "Add ") + _section.SingularName + " Record"
            };
            Controls.Add(title);

            int y = 50;
            foreach (var field in _section.Fields)
            {
                var label = new Label
                {
                    AutoSize = true,
                    Font = LabelFont,
                    Location = new Point(LabelX, y + 5),
                    Text = field.Label + (field.Required ? " *" : "")
                };
                Controls.Add(label);

                Control input = CreateInput(field);
                input.Location = new Point(InputX, y);
                input.Width = InputWidth;
                Controls.Add(input);
                _inputs[field.Column] = input;

                y += input.Height + RowGap;
            }

            ClientSize = new Size(InputX + InputWidth + 30, y + 10);
        }

        private Control CreateInput(FieldDef field)
        {
            switch (field.Kind)
            {
                case FieldKind.MultiLine:
                    return new TextBox { Font = InputFont, Multiline = true, Height = 80, ScrollBars = ScrollBars.Vertical };

                case FieldKind.Combo:
                    var combo = new ComboBox { Font = InputFont, DropDownStyle = ComboBoxStyle.DropDown };
                    combo.Items.AddRange(field.Options);
                    return combo;

                case FieldKind.Practitioner:
                    var pc = new ComboBox { Font = InputFont, DropDownStyle = ComboBoxStyle.DropDownList };
                    pc.Items.Add(new PractitionerItem(null, "(none)"));
                    foreach (var p in LoadPractitioners()) pc.Items.Add(p);
                    pc.SelectedIndex = 0;
                    return pc;

                case FieldKind.Date:
                    return new DateTimePicker { Font = InputFont, Format = DateTimePickerFormat.Long };

                case FieldKind.OptionalDate:
                    return new DateTimePicker { Font = InputFont, Format = DateTimePickerFormat.Long, ShowCheckBox = true, Checked = false };

                case FieldKind.Time:
                    return new DateTimePicker { Font = InputFont, Format = DateTimePickerFormat.Time, ShowUpDown = true };

                case FieldKind.Integer:
                case FieldKind.Decimal:
                    return new TextBox { Font = InputFont };

                case FieldKind.Bool:
                    return new CheckBox { Font = LabelFont, Text = "Yes", Height = 26 };

                case FieldKind.File:
                    var panel = new Panel { Height = 32 };
                    var browse = new Button { Text = "Choose File...", Location = new Point(0, 2), Size = new Size(110, 28) };
                    _fileLabel = new Label { AutoEllipsis = true, Location = new Point(118, 8), Size = new Size(InputWidth - 120, 20), Text = "(no file chosen)" };
                    browse.Click += (_, _) => ChooseFile();
                    panel.Controls.Add(browse);
                    panel.Controls.Add(_fileLabel);
                    return panel;

                default:
                    return new TextBox { Font = InputFont };
            }
        }

        private void ChooseFile()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Choose a document or image",
                Filter = "Documents and images|*.pdf;*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tif;*.tiff;*.doc;*.docx;*.txt|All files|*.*"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            var info = new FileInfo(dlg.FileName);
            if (info.Length > 50L * 1024 * 1024)
            {
                MessageBox.Show("That file is larger than 50 MB. Please choose a smaller file.", "File too large",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _fileBytes = File.ReadAllBytes(dlg.FileName);
            _fileName = info.Name;
            _fileLabel!.Text = _fileName;

            // Pre-fill the title from the file name if the user hasn't typed one.
            var titleField = _section.Fields.FirstOrDefault(f => f.Required && f.Kind == FieldKind.Text);
            if (titleField != null && _inputs[titleField.Column] is TextBox tb && string.IsNullOrWhiteSpace(tb.Text))
                tb.Text = Path.GetFileNameWithoutExtension(_fileName);
        }

        private sealed record PractitionerItem(int? Id, string Name)
        {
            public override string ToString() => Name;
        }

        private List<PractitionerItem> LoadPractitioners()
        {
            var list = new List<PractitionerItem>();
            try
            {
                using var conn = new SQLiteConnection(ConnectionString);
                conn.Open();
                using var cmd = new SQLiteCommand("SELECT PractitionerID, practitioner_name FROM Practitioner ORDER BY practitioner_name", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(new PractitionerItem(r.GetInt32(0), r.IsDBNull(1) ? "(unnamed)" : r.GetString(1)));
            }
            catch (SQLiteException) { /* no practitioners table yet — leave list empty */ }
            return list;
        }

        // ---------- Loading ----------

        private void LoadRecord()
        {
            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SQLiteCommand($"SELECT * FROM {_section.Table} WHERE {_section.IdColumn} = @id", conn);
            cmd.Parameters.AddWithValue("@id", _recordId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return;

            foreach (var field in _section.Fields)
            {
                object value = r[field.Column];
                bool isNull = value is DBNull;
                Control input = _inputs[field.Column];

                switch (field.Kind)
                {
                    case FieldKind.Date:
                    case FieldKind.OptionalDate:
                        var dp = (DateTimePicker)input;
                        if (!isNull && TryGetDate(value, out var d))
                        {
                            dp.Value = d;
                            dp.Checked = true;
                        }
                        else if (field.Kind == FieldKind.OptionalDate) dp.Checked = false;
                        break;

                    case FieldKind.Time:
                        if (!isNull && TryGetDate(value, out var t))
                            ((DateTimePicker)input).Value = DateTime.Today + t.TimeOfDay;
                        break;

                    case FieldKind.Practitioner:
                        var pc = (ComboBox)input;
                        if (!isNull && int.TryParse(value.ToString(), out int pid))
                        {
                            for (int i = 0; i < pc.Items.Count; i++)
                                if (pc.Items[i] is PractitionerItem p && p.Id == pid) { pc.SelectedIndex = i; break; }
                        }
                        break;

                    case FieldKind.Bool:
                        ((CheckBox)input).Checked = !isNull && Convert.ToInt32(value) != 0;
                        break;

                    case FieldKind.File:
                        // Don't load the bytes; only replace them if the user picks a new file.
                        if (field.FileNameColumn != null && r[field.FileNameColumn] is string fn && fn != "")
                            _fileLabel!.Text = fn + "  (keep current file, or choose a new one)";
                        break;

                    default:
                        input.Text = isNull ? "" : Convert.ToString(value, CultureInfo.CurrentCulture);
                        break;
                }
            }
        }

        private static bool TryGetDate(object value, out DateTime result)
        {
            if (value is DateTime dt) { result = dt; return true; }
            return DateTime.TryParse(value.ToString(), CultureInfo.CurrentCulture, DateTimeStyles.None, out result);
        }

        private static string FormatDate(DateTime value, FieldDef field) =>
            field.StorageFormat != null ? value.ToString(field.StorageFormat, CultureInfo.InvariantCulture) : value.ToLongDateString();

        // ---------- Saving ----------

        /// <summary>Validates and writes the record. Returns false (and tells the user why) if it can't.</summary>
        public bool SaveRecord()
        {
            var columns = new List<string>();
            var values = new List<object?>();

            foreach (var field in _section.Fields)
            {
                Control input = _inputs[field.Column];
                object? value;

                switch (field.Kind)
                {
                    case FieldKind.Date:
                        value = FormatDate(((DateTimePicker)input).Value, field);
                        break;

                    case FieldKind.OptionalDate:
                        var dp = (DateTimePicker)input;
                        value = dp.Checked ? FormatDate(dp.Value, field) : "";
                        break;

                    case FieldKind.Time:
                        value = ((DateTimePicker)input).Value.ToString(field.StorageFormat ?? "HH:mm", CultureInfo.InvariantCulture);
                        break;

                    case FieldKind.Integer:
                        if (!TryParseNumber(input.Text, field, integer: true, out value)) return false;
                        break;

                    case FieldKind.Decimal:
                        if (!TryParseNumber(input.Text, field, integer: false, out value)) return false;
                        break;

                    case FieldKind.Practitioner:
                        value = (((ComboBox)input).SelectedItem as PractitionerItem)?.Id;
                        break;

                    case FieldKind.Bool:
                        value = ((CheckBox)input).Checked ? 1 : 0;
                        break;

                    case FieldKind.File:
                        if (_fileBytes == null)
                        {
                            if (!IsEditing && field.Required)
                            {
                                MessageBox.Show("Please choose a file to attach.", "Missing file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return false;
                            }
                            continue; // editing without a new file: leave the stored file alone
                        }
                        columns.Add(field.Column);
                        values.Add(_fileBytes);
                        if (field.FileNameColumn != null)
                        {
                            columns.Add(field.FileNameColumn);
                            values.Add(_fileName);
                        }
                        continue;

                    default:
                        value = input.Text.Trim();
                        break;
                }

                if (field.Required && (value == null || (value is string s && s.Length == 0)))
                {
                    MessageBox.Show($"Please enter {field.Label}.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    input.Focus();
                    return false;
                }

                columns.Add(field.Column);
                values.Add(value);
            }

            string sql;
            if (IsEditing)
            {
                var sets = columns.Select((c, i) => $"{c} = @p{i}");
                sql = $"UPDATE {_section.Table} SET {string.Join(", ", sets)} WHERE {_section.IdColumn} = @id";
            }
            else
            {
                var names = columns.Select((_, i) => $"@p{i}");
                sql = $"INSERT INTO {_section.Table} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", names)})";
            }

            try
            {
                using var conn = new SQLiteConnection(ConnectionString);
                conn.Open();
                using var cmd = new SQLiteCommand(sql, conn);
                for (int i = 0; i < values.Count; i++)
                    cmd.Parameters.AddWithValue($"@p{i}", values[i] ?? DBNull.Value);
                if (IsEditing) cmd.Parameters.AddWithValue("@id", _recordId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("The record could not be saved:\n\n" + ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool TryParseNumber(string text, FieldDef field, bool integer, out object? value)
        {
            text = text.Trim();
            value = null;
            if (text.Length == 0)
            {
                if (!field.Required) return true;
                MessageBox.Show($"Please enter {field.Label}.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _inputs[field.Column].Focus();
                return false;
            }

            if (integer && int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int i)) { value = i; return true; }
            if (!integer && double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double d)) { value = d; return true; }

            MessageBox.Show($"{field.Label} must be {(integer ? "a whole number" : "a number")}.", "Invalid number",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _inputs[field.Column].Focus();
            return false;
        }
    }
}
