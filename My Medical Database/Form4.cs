using My_Medical_Database.Properties;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;


namespace My_Medical_Database
{
    public partial class Form4 : Form
    {
        private static string? folderPath => Db.Folder + Path.DirectorySeparatorChar;

        private int? _recordId;
        private string? _databasename;
        private string? _modding;

     
        public string med_name => medNameBox.Text;
        public string Dose_unit_name => doseUnitNameBox.Text;
        public string Dose_form_name => doseFormBox.Text;
        public string Freq_int_name => frequencyBox.Text;
        public string Dose_freq_name => freqDailyBox.Text;
        public string Medreason_note_name => doseReasonBox.Text;
        public string Dose_quant => freqCountBox.Value.ToString(CultureInfo.CurrentCulture);   // 0.5 for a half tablet
        public string Strength => DosageBox.Text;
        public string Num_of_intv => freqTimeBox.Text;
        public string Pract_id => practitionerBox.Text;   // stored in medication.practitioner_name
        public string Start_date => startDateBox.Text;
        public string End_date => endDateBox.Text;
        public string Pharm_id => pharmacyBox.Text;       // stored in medication.pharmacy_name
        public string Last_update => lastUpdatedBox.Text;
        public string quantonhand => quantityOnHandBox.Text;
        public string Refill_date => refillBox.Text;
 
        public Form4(int recordId, string databasename, string modding)
        {
            InitializeComponent();
            _recordId = recordId!;
            _databasename = folderPath + databasename;
            _modding = modding;          
        }







        private readonly ToolTip noteToolTip = new();

        // The button beside Reason / Note opens a bigger window for notes too long for the box.
        private void NoteBtn_Click(object? sender, EventArgs e)
        {
            string? text = NoteDialog.Edit(this, "Reason / Note", doseReasonBox.Text);
            if (text != null)
            {
                doseReasonBox.Text = text;
                doseReasonBox.SelectionStart = 0;   // show the start of the note in the one-line box
            }
        }

        private void Form4_Load(object? sender, EventArgs e)
        {
            noteToolTip.SetToolTip(button1, "Open a larger window to read or type the note");

            using var conn = Db.OpenCurrent();

            // Prescriber and pharmacy drop-downs: real names, for both adding and editing.
            FillNames(conn, practitionerBox, "SELECT practitioner_name FROM Practitioner ORDER BY practitioner_name");
            FillNames(conn, pharmacyBox, "SELECT pharmacy_name FROM Pharmacy ORDER BY pharmacy_name");

            MedicationDocuments.EnsureTable(conn);
            if (_modding == "Editing" && _recordId != null)
            {
                foreach (var d in MedicationDocuments.ForMedication(conn, _recordId.Value))
                    _docs.Add(new PendingDoc { DocId = d.DocId, Title = d.Title, FileName = d.FileName });
            }
            RefreshDocsBox();

            if (_modding != "Editing") return;

            const string sql = @"SELECT medication_name, dosage_unit_name, dosage_form_name, frequency_interval_name, reason_note,
                                        dose_quantity, strength, number_of_intervals, practitioner_name, start_date, end_date,
                                        pharmacy_name, last_update, quantity_on_hand, refill_date
                                 FROM Medication WHERE MedicationID = @id";
            using var comm = new SQLiteCommand(sql, conn);
            comm.Parameters.AddWithValue("@id", _recordId);
            using var reader = comm.ExecuteReader();
            if (!reader.Read()) return;

            medNameBox.Text = reader.Str(0);
            // dosage_unit_name is saved as "<strength> <unit>", e.g. "10 mg"
            string[] dosage = reader.Str(1).Split(' ', 2);
            doseUnitNameBox.Text = dosage.Length > 1 ? dosage[1] : dosage[0];
            doseFormBox.Text = reader.Str(2);
            doseReasonBox.Text = reader.Str(4);
            SetNumber(freqCountBox, reader.Str(5));
            DosageBox.Text = reader.Str(6);
            SetNumber(freqDailyBox, reader.Str(7));
            practitionerBox.Text = reader.Str(8);
            if (Db.TryDate(reader.Str(9), out var start)) startDateBox.Value = start;
            if (Db.TryDate(reader.Str(10), out var end)) endDateBox.Value = end;
            pharmacyBox.Text = reader.Str(11);
            if (Db.TryDate(reader.Str(12), out var updated)) lastUpdatedBox.Value = updated;
            quantityOnHandBox.Text = reader.Str(13);
            if (Db.TryDate(reader.Str(14), out var refill)) refillBox.Value = refill;

            // frequency_interval_name is e.g. "2 Tablets Every 4 Hours" or "Daily..."
            string fb = reader.Str(3);
            string[] parts = fb.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int every = Array.FindIndex(parts, p => p.Equals("Every", StringComparison.OrdinalIgnoreCase));
            var savedDays = every >= 0 ? FindDays(string.Join(' ', parts.Skip(every + 1))) : [];
            if (savedDays.Count > 0)
            {
                // e.g. "1/2 Tablet Every Monday, Wednesday and Friday"
                SetDays(savedDays);
                frequencyBox.Text = DaysOfWeekMode;
            }
            else if (every >= 0)
            {
                frequencyBox.Text = "Every";
                if (parts.Length > every + 1) SetNumber(freqDailyBox, parts[every + 1]);
                if (parts.Length > every + 2) freqTimeBox.Text = parts[every + 2];
            }
            else
            {
                string[] known = ["Daily", "Hourly", "Weekly", "Monthly", "As Needed"];
                frequencyBox.Text = known.FirstOrDefault(k => fb.StartsWith(k, StringComparison.OrdinalIgnoreCase)) ?? fb;
            }
        }

        private static void SetNumber(NumericUpDown box, string text)
        {
            if (!decimal.TryParse(text, out var n)) return;
            if (n < box.Minimum) return;   // e.g. an old record with no dose saved: keep the default of 1
            box.Value = Math.Min(n, box.Maximum);
        }

        // ---------- Days of Week ("1/2 Tablet Every Monday, Wednesday and Friday") ----------

        public const string DaysOfWeekMode = "Days of Week";

        private static readonly DayOfWeek[] WeekOrder =
        [
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday,
        ];

        private readonly HashSet<DayOfWeek> _days = new();

        /// <summary>The ticked days, Monday first.</summary>
        public IReadOnlyList<DayOfWeek> SelectedDays => WeekOrder.Where(_days.Contains).ToList();

        public void SetDays(IEnumerable<DayOfWeek> days)
        {
            _days.Clear();
            _days.UnionWith(days);
            UpdateDaysButton();
        }

        /// <summary>"Monday", "Monday and Friday", "Monday, Wednesday and Friday".</summary>
        public static string DescribeDays(IEnumerable<DayOfWeek> days)
        {
            var names = WeekOrder.Where(days.Contains).Select(d => d.ToString()).ToList();
            return names.Count <= 1 ? string.Concat(names)
                : string.Join(", ", names.Take(names.Count - 1)) + " and " + names[^1];
        }

        /// <summary>The day names mentioned in a saved frequency, e.g. "... Every Monday, Wednesday and Friday".</summary>
        public static List<DayOfWeek> FindDays(string text) =>
            WeekOrder.Where(d => text.Contains(d.ToString(), StringComparison.OrdinalIgnoreCase)).ToList();

        private void UpdateDaysButton()
        {
            var days = SelectedDays;
            daysBtn.Text = (days.Count == 0 ? "Choose days" : string.Join(", ", days.Select(d => d.ToString()[..3]))) + " ▾";
        }

        private void DaysBtn_Click(object? sender, EventArgs e)
        {
            var list = new CheckedListBox
            {
                CheckOnClick = true,
                BorderStyle = BorderStyle.None,
                Font = new Font("Microsoft Sans Serif", 9.75F),
                IntegralHeight = false,
            };
            foreach (var d in WeekOrder) list.Items.Add(d, _days.Contains(d));
            list.Size = new Size(daysBtn.Width - 4, list.ItemHeight * WeekOrder.Length + 6);
            list.ItemCheck += (_, ev) =>
            {
                var day = (DayOfWeek)list.Items[ev.Index]!;
                if (ev.NewValue == CheckState.Checked) _days.Add(day); else _days.Remove(day);
                UpdateDaysButton();
            };

            var drop = new ToolStripDropDown { Padding = new Padding(2) };
            drop.Items.Add(new ToolStripControlHost(list) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = list.Size });
            drop.Closed += (_, _) => BeginInvoke(drop.Dispose);
            drop.Show(daysBtn, new Point(0, daysBtn.Height));
            list.Focus();
        }

        // ---------- Documents / Images ----------
        // Changes here are kept in memory and only written when the medication is saved,
        // so Cancel leaves everything as it was.

        private sealed class PendingDoc
        {
            public long? DocId;          // null = a new file, not stored yet
            public string Title = "";
            public string FileName = "";
            public byte[]? Data;         // only for new files
            public override string ToString() => Title.Length > 0 ? Title : FileName;
        }

        private readonly List<PendingDoc> _docs = new();

        private void RefreshDocsBox(PendingDoc? select = null)
        {
            documentsBox.Items.Clear();
            foreach (var d in _docs) documentsBox.Items.Add(d);
            if (select != null) documentsBox.SelectedItem = select;
            else if (_docs.Count > 0) documentsBox.SelectedIndex = 0;
            UpdateDocButtons();
        }

        private void UpdateDocButtons()
        {
            bool selected = documentsBox.SelectedItem != null;
            openDocBtn.Enabled = selected;
            removeBtn.Enabled = selected;
        }

        private void DocumentsBox_SelectedIndexChanged(object? sender, EventArgs e) => UpdateDocButtons();

        private void AddDocBtn_Click(object? sender, EventArgs e)
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("New file from this PC...", null, (_, _) => AddNewFiles());
            menu.Items.Add("Document already in Documents && Images...", null, (_, _) => AddExistingDocuments());
            menu.Closed += (_, _) => BeginInvoke(menu.Dispose);
            menu.Show(addBtn, new Point(0, addBtn.Height));
        }

        private void AddNewFiles()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Choose documents or images for this medication",
                Filter = "Documents and images|*.pdf;*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tif;*.tiff;*.doc;*.docx;*.txt|All files|*.*",
                Multiselect = true,
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            PendingDoc? last = null;
            foreach (string path in dlg.FileNames)
            {
                var info = new FileInfo(path);
                if (info.Length > 50L * 1024 * 1024)
                {
                    MessageBox.Show($"\"{info.Name}\" is larger than 50 MB, so it wasn't added.", "File too large",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    continue;
                }
                last = new PendingDoc
                {
                    Title = Path.GetFileNameWithoutExtension(info.Name),
                    FileName = info.Name,
                    Data = File.ReadAllBytes(path),
                };
                _docs.Add(last);
            }
            if (last != null) RefreshDocsBox(last);
        }

        private void AddExistingDocuments()
        {
            List<AttachedDocument> available;
            using (var conn = Db.OpenCurrent())
                available = MedicationDocuments.All(conn);
            available.RemoveAll(a => _docs.Any(d => d.DocId == a.DocId));

            if (available.Count == 0)
            {
                MessageBox.Show("There are no other documents in Documents & Images yet.\n\nUse \"New file from this PC...\" to add one.",
                    "Add Document", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var picked = DocumentPicker.Pick(this, available);
            PendingDoc? last = null;
            foreach (var a in picked)
            {
                last = new PendingDoc { DocId = a.DocId, Title = a.Title, FileName = a.FileName };
                _docs.Add(last);
            }
            if (last != null) RefreshDocsBox(last);
        }

        private void RemoveDocBtn_Click(object? sender, EventArgs e)
        {
            if (documentsBox.SelectedItem is not PendingDoc d) return;
            int index = documentsBox.SelectedIndex;
            _docs.Remove(d);
            RefreshDocsBox(_docs.Count == 0 ? null : _docs[Math.Min(index, _docs.Count - 1)]);
        }

        private void OpenDocBtn_Click(object? sender, EventArgs e)
        {
            if (documentsBox.SelectedItem is not PendingDoc d) return;

            byte[]? data = d.Data;
            string name = d.FileName;
            if (data == null && d.DocId != null)
            {
                using var conn = Db.OpenCurrent();
                var file = MedicationDocuments.ReadFile(conn, d.DocId.Value);
                if (file != null) (data, name) = (file.Value.Data, file.Value.FileName);
            }
            if (data == null)
            {
                MessageBox.Show("No file is stored for this document.");
                return;
            }
            Form1.OpenDocumentFile(d.DocId?.ToString(CultureInfo.InvariantCulture) ?? "new", name, data);
        }

        /// <summary>
        /// Stores any new files and links this medication to exactly the documents in the list.
        /// Called by Form1 inside the same transaction that saves the medication.
        /// </summary>
        public void SaveDocuments(SQLiteConnection conn, SQLiteTransaction tx, long medicationId)
        {
            var ids = new List<long>();
            foreach (var d in _docs)
            {
                ids.Add(d.DocId ?? MedicationDocuments.AddFile(conn, tx, d.Title, d.FileName, d.Data!));
            }
            MedicationDocuments.SetLinks(conn, tx, medicationId, ids);
        }

        private static void FillNames(SQLiteConnection conn, ComboBox box, string sql)
        {
            box.Items.Clear();
            using var cmd = new SQLiteCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string name = r.Str(0);
                if (name.Length > 0 && !box.Items.Contains(name)) box.Items.Add(name);
            }
        }






        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Form1 restores its own buttons after Save/Cancel. (This used to create a hidden
            // second Form1, which re-ran the whole startup/database code for nothing.)
        }

        private void frequencyBox_TextChanged(object sender, EventArgs e)
        {
            // How many to take (1/2, 1, 1 1/2...) applies to every frequency, so it is always shown.
            // The "every N hours/days" boxes are only for "Every".
            // "Days of Week" shows the day picker instead.
            bool every = frequencyBox.Text == "Every";
            bool days = frequencyBox.Text == DaysOfWeekMode;
            label14.Text = frequencyBox.Text switch
            {
                "Daily" => "Per Day",
                "Hourly" => "Per Hour",
                "Weekly" => "Per Week",
                "Monthly" => "Per Month",
                "Every" => "Every",
                DaysOfWeekMode => "On",
                _ => "",
            };
            freqCountBox.Visible = true;
            freqDailyBox.Visible = every;
            freqTimeBox.Visible = every;
            daysBtn.Visible = days;
            if (days) UpdateDaysButton();
        }

        private void startDateBox_ValueChanged(object sender, EventArgs e)
        {
            textBox1.Text = startDateBox.Text;
        }
    }
}
