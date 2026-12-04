using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace My_Medical_Database
{
    /// <summary>Add or edit a person's profile: name, birth date, gender, height and blood type.</summary>
    internal sealed class ProfileWindow : Window
    {
        private readonly TextBox _first = new(), _last = new();
        private readonly CalendarDatePicker _birth = new() { SelectedDateFormat = CalendarDatePickerFormat.Long, HorizontalAlignment = HorizontalAlignment.Stretch };
        private readonly ComboBox _gender = new() { IsEditable = true, ItemsSource = new[] { "Female", "Male", "Other" }, HorizontalAlignment = HorizontalAlignment.Stretch };
        private readonly TextBox _feet = new() { Width = 60 }, _inches = new() { Width = 60 }, _cm = new() { Width = 80 };
        private readonly ComboBox _blood = new()
        {
            IsEditable = true,
            ItemsSource = new[] { "O Positive", "O Negative", "A Positive", "A Negative", "B Positive", "B Negative", "AB Positive", "AB Negative" },
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        private readonly TextBlock _error = new() { Foreground = Brushes.Firebrick, IsVisible = false, Margin = new Thickness(20, 0) };
        private bool _syncing;

        public ProfileData Result { get; } = new();

        public ProfileWindow(ProfileData? existing, bool firstRun = false)
        {
            Title = existing == null ? "Add Profile" : "Edit Profile";
            Width = 520;
            SizeToContent = SizeToContent.Height;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;

            // Height: feet + inches, or centimeters; each keeps the other in step.
            _feet.TextChanged += (_, _) => FromFeet();
            _inches.TextChanged += (_, _) => FromFeet();
            _cm.TextChanged += (_, _) => FromCm();
            var height = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            height.Children.Add(_feet); height.Children.Add(Small("ft"));
            height.Children.Add(_inches); height.Children.Add(Small("in   or"));
            height.Children.Add(_cm); height.Children.Add(Small("cm"));

            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("130,*"), Margin = new Thickness(20, 12, 20, 8) };
            AddRow(grid, "First Name *", _first);
            AddRow(grid, "Last Name *", _last);
            AddRow(grid, "Birth Date", _birth);
            AddRow(grid, "Gender", _gender);
            AddRow(grid, "Height", height);
            AddRow(grid, "Blood Type", _blood);

            var save = new Button { Content = "Save", IsDefault = true, MinWidth = 90 };
            save.Classes.Add("accent");
            var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 90 };
            save.Click += (_, _) => { if (Collect()) Close(true); };
            cancel.Click += (_, _) => Close(false);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(20, 8, 20, 16) };
            buttons.Children.Add(cancel);
            buttons.Children.Add(save);

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = Title, FontSize = 20, FontWeight = FontWeight.SemiBold, Foreground = AppColors.Accent, Margin = new Thickness(20, 16, 20, 0) });
            if (firstRun)
                stack.Children.Add(new TextBlock
                {
                    Text = "Welcome! Start with the first person whose records you'll keep. You can add more people later.",
                    TextWrapping = TextWrapping.Wrap, Margin = new Thickness(20, 6, 20, 0), Foreground = AppColors.SoftText,
                });
            stack.Children.Add(grid);
            stack.Children.Add(_error);
            stack.Children.Add(buttons);
            Content = stack;

            if (existing != null)
            {
                _first.Text = existing.First;
                _last.Text = existing.Last;
                _birth.SelectedDate = existing.BirthDate;
                _gender.Text = existing.Gender;
                _blood.Text = existing.BloodType;
                if (existing.HeightCm is double cm) _cm.Text = Math.Round(cm).ToString(CultureInfo.CurrentCulture);
            }
            Opened += (_, _) => _first.Focus();
        }

        private static TextBlock Small(string text) => new() { Text = text, VerticalAlignment = VerticalAlignment.Center };

        private static void AddRow(Grid grid, string label, Control input)
        {
            int row = grid.RowDefinitions.Count;
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var l = new TextBlock { Text = label, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 6, 12, 6) };
            input.Margin = new Thickness(0, 4);
            Grid.SetRow(l, row);
            Grid.SetRow(input, row);
            Grid.SetColumn(input, 1);
            grid.Children.Add(l);
            grid.Children.Add(input);
        }

        private void FromFeet()
        {
            if (_syncing) return;
            double ft = Db2(_feet.Text), inch = Db2(_inches.Text);
            _syncing = true;
            _cm.Text = ft == 0 && inch == 0 ? "" : Math.Round((ft * 12 + inch) * 2.54).ToString(CultureInfo.CurrentCulture);
            _syncing = false;
        }

        private void FromCm()
        {
            if (_syncing) return;
            double cm = Db2(_cm.Text);
            int totalInches = (int)Math.Round(cm / 2.54);
            _syncing = true;
            _feet.Text = cm == 0 ? "" : (totalInches / 12).ToString(CultureInfo.CurrentCulture);
            _inches.Text = cm == 0 ? "" : (totalInches % 12).ToString(CultureInfo.CurrentCulture);
            _syncing = false;
        }

        private static double Db2(string? text) =>
            double.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out var d) ? d : 0;

        private bool Collect()
        {
            Result.First = (_first.Text ?? "").Trim();
            Result.Last = (_last.Text ?? "").Trim();
            if (Result.First.Length == 0 || Result.Last.Length == 0)
            {
                _error.Text = "Please enter both a first and last name.";
                _error.IsVisible = true;
                return false;
            }
            Result.BirthDate = _birth.SelectedDate;
            Result.Gender = (_gender.Text ?? "").Trim();
            Result.BloodType = (_blood.Text ?? "").Trim();
            double cm = Db2(_cm.Text);
            Result.HeightCm = cm > 0 ? cm : null;
            return true;
        }
    }
}
