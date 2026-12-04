using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace My_Medical_Database
{
    /// <summary>
    /// Add/edit window for one record, built from the section's field list. Values are stored exactly as the
    /// Windows app's RecordEditorForm stores them, so either app can read records made by the other.
    /// </summary>
    internal sealed class RecordEditorWindow : Window
    {
        private readonly Page _page;
        private readonly long? _id;
        private readonly Dictionary<string, Control> _inputs = [];
        private readonly TextBlock _error = new() { Foreground = Brushes.Firebrick, IsVisible = false, TextWrapping = TextWrapping.Wrap };
        private byte[]? _fileBytes;
        private string? _fileName;
        private TextBlock? _fileLabel;

        private SectionDef Section => _page.Section;

        public RecordEditorWindow(Page page, long? id)
        {
            _page = page;
            _id = id;
            Title = (id.HasValue ? "Edit " : "Add ") + page.Section.SingularName;
            Width = 600;
            SizeToContent = SizeToContent.Height;
            MaxHeight = 800;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;

            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("170,*"), Margin = new Thickness(20, 16, 20, 8) };
            int row = 0;
            foreach (var field in Section.Fields)
            {
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var label = new TextBlock
                {
                    Text = field.Label + (field.Required ? " *" : ""),
                    FontWeight = FontWeight.SemiBold,
                    VerticalAlignment = field.Kind == FieldKind.MultiLine ? VerticalAlignment.Top : VerticalAlignment.Center,
                    Margin = new Thickness(0, 6, 12, 6),
                };
                Control input = MakeInput(field);
                input.Margin = new Thickness(0, 4);
                Grid.SetRow(label, row);
                Grid.SetRow(input, row);
                Grid.SetColumn(input, 1);
                grid.Children.Add(label);
                grid.Children.Add(input);
                row++;
            }

            var save = new Button { Content = "Save", IsDefault = true, MinWidth = 90 };
            save.Classes.Add("accent");
            var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 90 };
            save.Click += (_, _) => { if (TrySave()) Close(true); };
            cancel.Click += (_, _) => Close(false);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(20, 4, 20, 16) };
            buttons.Children.Add(cancel);
            buttons.Children.Add(save);

            var title = new TextBlock { Text = Title, FontSize = 20, FontWeight = FontWeight.SemiBold, Foreground = AppColors.Accent, Margin = new Thickness(20, 16, 20, 0) };
            var dock = new DockPanel();
            DockPanel.SetDock(title, Dock.Top);
            DockPanel.SetDock(buttons, Dock.Bottom);
            DockPanel.SetDock(_error, Dock.Bottom);
            _error.Margin = new Thickness(20, 0);
            dock.Children.Add(title);
            dock.Children.Add(buttons);
            dock.Children.Add(_error);
            dock.Children.Add(new ScrollViewer { Content = grid });
            Content = dock;

            if (id.HasValue) LoadValues(Records.Load(Section, id.Value));
        }

        private Control MakeInput(FieldDef field)
        {
            Control input;
            switch (field.Kind)
            {
                case FieldKind.MultiLine:
                    input = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 80 };
                    break;
                case FieldKind.Combo:
                    var options = field.Options.ToList();
                    if (_page.OptionsSql.TryGetValue(field.Column, out var sql))
                        options.AddRange(Records.Strings(sql).Where(s => !options.Contains(s, StringComparer.CurrentCultureIgnoreCase)));
                    input = new ComboBox { IsEditable = true, ItemsSource = options, HorizontalAlignment = HorizontalAlignment.Stretch };
                    break;
                case FieldKind.Date:
                    input = new CalendarDatePicker { SelectedDate = DateTime.Today, SelectedDateFormat = CalendarDatePickerFormat.Long, HorizontalAlignment = HorizontalAlignment.Stretch };
                    break;
                case FieldKind.OptionalDate:
                    var picker = new CalendarDatePicker { SelectedDate = DateTime.Today, SelectedDateFormat = CalendarDatePickerFormat.Long, IsEnabled = false, MinWidth = 260 };
                    var check = new CheckBox { VerticalAlignment = VerticalAlignment.Center };
                    check.IsCheckedChanged += (_, _) => picker.IsEnabled = check.IsChecked == true;
                    var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Tag = (check, picker) };
                    panel.Children.Add(check);
                    panel.Children.Add(picker);
                    input = panel;
                    break;
                case FieldKind.Time:
                    input = new TimePicker { SelectedTime = DateTime.Now.TimeOfDay, ClockIdentifier = "12HourClock" };
                    break;
                case FieldKind.Practitioner:
                    var items = new List<object> { "(none)" };
                    items.AddRange(Records.PractitionerList());
                    input = new ComboBox { ItemsSource = items, SelectedIndex = 0, HorizontalAlignment = HorizontalAlignment.Stretch };
                    break;
                case FieldKind.Bool:
                    input = new CheckBox();
                    break;
                case FieldKind.File:
                    _fileLabel = new TextBlock { Text = "No file chosen", VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
                    var choose = new Button { Content = "Choose File..." };
                    choose.Click += async (_, _) =>
                    {
                        string? path = await Dialogs.OpenFile(this, "Choose a file to attach");
                        if (path == null) return;
                        _fileBytes = await File.ReadAllBytesAsync(path);
                        _fileName = Path.GetFileName(path);
                        _fileLabel.Text = _fileName;
                    };
                    var filePanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
                    filePanel.Children.Add(choose);
                    filePanel.Children.Add(_fileLabel);
                    input = filePanel;
                    break;
                default:   // Text, Integer, Decimal
                    input = new TextBox();
                    break;
            }
            _inputs[field.Column] = input;
            return input;
        }

        private void LoadValues(Dictionary<string, object?> values)
        {
            foreach (var field in Section.Fields)
            {
                values.TryGetValue(field.Column, out var value);
                Control input = _inputs[field.Column];
                switch (field.Kind)
                {
                    case FieldKind.Date:
                        if (TryGetDate(value, out var d)) ((CalendarDatePicker)input).SelectedDate = d;
                        break;
                    case FieldKind.OptionalDate:
                        var (check, picker) = ((CheckBox, CalendarDatePicker))((StackPanel)input).Tag!;
                        bool has = TryGetDate(value, out var od);
                        check.IsChecked = has;
                        if (has) picker.SelectedDate = od;
                        break;
                    case FieldKind.Time:
                        if (TryGetDate(value, out var t)) ((TimePicker)input).SelectedTime = t.TimeOfDay;
                        break;
                    case FieldKind.Practitioner:
                        var combo = (ComboBox)input;
                        if (value != null && long.TryParse(value.ToString(), out long pid))
                            combo.SelectedItem = combo.Items.OfType<PractitionerItem>().FirstOrDefault(p => p.Id == pid) ?? (object)"(none)";
                        break;
                    case FieldKind.Bool:
                        ((CheckBox)input).IsChecked = value != null && Convert.ToInt32(value, CultureInfo.InvariantCulture) != 0;
                        break;
                    case FieldKind.File:
                        if (field.FileNameColumn != null && values.TryGetValue(field.FileNameColumn, out var fn) && fn is string name && name != "")
                            _fileLabel!.Text = name + "  (keep this file, or choose a new one)";
                        break;
                    case FieldKind.Combo:
                        ((ComboBox)input).Text = ToText(value);
                        break;
                    default:
                        ((TextBox)input).Text = ToText(value);
                        break;
                }
            }
        }

        private static string ToText(object? value) => value == null ? "" : Convert.ToString(value, CultureInfo.CurrentCulture) ?? "";

        private static bool TryGetDate(object? value, out DateTime result)
        {
            if (value is DateTime dt) { result = dt; return true; }
            result = default;
            return value != null && DateTime.TryParse(value.ToString(), CultureInfo.CurrentCulture, DateTimeStyles.None, out result);
        }

        private static string FormatDate(DateTime value, FieldDef field) =>
            field.StorageFormat != null ? value.ToString(field.StorageFormat, CultureInfo.InvariantCulture) : value.ToLongDateString();

        private bool TrySave()
        {
            var values = new List<(string, object?)>();
            foreach (var field in Section.Fields)
            {
                Control input = _inputs[field.Column];
                object? value;
                switch (field.Kind)
                {
                    case FieldKind.Date:
                        value = FormatDate(((CalendarDatePicker)input).SelectedDate ?? DateTime.Today, field);
                        break;
                    case FieldKind.OptionalDate:
                        var (check, picker) = ((CheckBox, CalendarDatePicker))((StackPanel)input).Tag!;
                        value = check.IsChecked == true ? FormatDate(picker.SelectedDate ?? DateTime.Today, field) : "";
                        break;
                    case FieldKind.Time:
                        var time = ((TimePicker)input).SelectedTime ?? DateTime.Now.TimeOfDay;
                        value = (DateTime.Today + time).ToString(field.StorageFormat ?? "HH:mm", CultureInfo.InvariantCulture);
                        break;
                    case FieldKind.Integer:
                    case FieldKind.Decimal:
                        string text = (((TextBox)input).Text ?? "").Trim();
                        if (text.Length == 0) value = null;
                        else if (field.Kind == FieldKind.Integer && int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int i)) value = i;
                        else if (field.Kind == FieldKind.Decimal && double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double dbl)) value = dbl;
                        else return Fail($"{field.Label} must be {(field.Kind == FieldKind.Integer ? "a whole number" : "a number")}.", input);
                        break;
                    case FieldKind.Practitioner:
                        value = (((ComboBox)input).SelectedItem as PractitionerItem)?.Id;
                        break;
                    case FieldKind.Bool:
                        value = ((CheckBox)input).IsChecked == true ? 1 : 0;
                        break;
                    case FieldKind.File:
                        if (_fileBytes == null)
                        {
                            if (!_id.HasValue && field.Required) return Fail("Please choose a file to attach.", input);
                            continue;   // editing without a new file: keep the stored one
                        }
                        values.Add((field.Column, _fileBytes));
                        if (field.FileNameColumn != null) values.Add((field.FileNameColumn, _fileName));
                        continue;
                    case FieldKind.Combo:
                        value = (((ComboBox)input).Text ?? "").Trim();
                        break;
                    default:
                        value = (((TextBox)input).Text ?? "").Trim();
                        break;
                }

                if (field.Required && (value == null || value is string { Length: 0 }))
                    return Fail($"Please enter {field.Label}.", input);
                values.Add((field.Column, value));
            }

            try
            {
                Records.Save(Section, _id, values);
                return true;
            }
            catch (Exception ex)
            {
                return Fail("The record could not be saved: " + ex.Message, null);
            }
        }

        private bool Fail(string message, Control? input)
        {
            _error.Text = message;
            _error.IsVisible = true;
            input?.Focus();
            return false;
        }
    }
}
