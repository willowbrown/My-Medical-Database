using System.Diagnostics;
using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace My_Medical_Database
{
    internal static class AppColors
    {
        public static readonly IBrush Accent = new SolidColorBrush(Color.Parse("#0F766E"));
        public static readonly IBrush Header = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Color.Parse("#062A2A"), 0), new GradientStop(Color.Parse("#0F766E"), 1) },
        };
        public static readonly IBrush Sidebar = new SolidColorBrush(Color.Parse("#E3EEED"));
        public static readonly IBrush SoftText = new SolidColorBrush(Color.Parse("#545A70"));
    }

    /// <summary>The main window: profile picker on top, sections on the left, the selected section's list on the right.</summary>
    internal sealed class MainWindow : Window
    {
        private readonly ComboBox _profiles = new() { MinWidth = 240 };
        private readonly ListBox _pages = new() { Background = Brushes.Transparent };
        private readonly TextBlock _pageTitle = new() { FontSize = 22, FontWeight = FontWeight.SemiBold, Foreground = AppColors.Accent, VerticalAlignment = VerticalAlignment.Center };
        private readonly DataGrid _grid = new()
        {
            AutoGenerateColumns = false, IsReadOnly = true, SelectionMode = DataGridSelectionMode.Single,
            CanUserReorderColumns = false, GridLinesVisibility = DataGridGridLinesVisibility.All,
            HeadersVisibility = DataGridHeadersVisibility.Column, Background = Brushes.White,
        };
        private readonly Button _add = Btn("Add"), _edit = Btn("Edit"), _delete = Btn("Delete"), _open = Btn("Open File");
        private readonly TextBlock _empty = new() { Foreground = AppColors.SoftText, Margin = new Thickness(4, 12), IsVisible = false };
        private bool _loadingProfiles;
        private static readonly string TempDocs = Path.Combine(Path.GetTempPath(), "MyMedicalDatabase-documents");

        private Page CurrentPage => MacSections.Pages[Math.Max(0, _pages.SelectedIndex)];

        public MainWindow()
        {
            Title = "My Medical Database";
            Width = 1280;
            Height = 780;
            MinWidth = 900;
            MinHeight = 560;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            try { Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://MyMedicalDatabase/Assets/AppIcon.png"))); } catch { }

            Content = BuildLayout();
            IsEnabled = false;   // until the key is unlocked
            Opened += async (_, _) => await StartAsync();
            Closed += (_, _) => CleanUpTempDocuments();
        }

        private static Button Btn(string text) => new() { Content = text, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };

        private Control BuildLayout()
        {
            // Header: app name, profile picker, profile actions.
            var logo = new Image { Width = 40, Height = 40, Margin = new Thickness(0, 0, 12, 0) };
            try { logo.Source = new Bitmap(AssetLoader.Open(new Uri("avares://MyMedicalDatabase/Assets/AppIcon.png"))); } catch { }
            var name = new TextBlock { Text = "My Medical Database", FontSize = 22, FontWeight = FontWeight.Bold, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center };
            var profileLabel = new TextBlock { Text = "Person:", Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(28, 0, 8, 0) };
            var addProfile = Btn("Add Person");
            var editProfile = Btn("Edit Person");
            var deleteProfile = Btn("Delete Person");
            var backup = Btn("Back Up Key...");
            foreach (var b in new[] { addProfile, editProfile, deleteProfile, backup })
            {
                b.Background = Brushes.White;   // light buttons read clearly on the dark header
                b.Foreground = AppColors.Accent;
            }
            _profiles.Background = Brushes.White;
            addProfile.Click += async (_, _) => await AddProfileAsync(firstRun: false);
            editProfile.Click += async (_, _) => await EditProfileAsync();
            deleteProfile.Click += async (_, _) => await DeleteProfileAsync();
            backup.Click += async (_, _) => await ExportKeyAsync();
            _profiles.SelectionChanged += (_, _) => OnProfileChanged();

            var header = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            header.Children.Add(logo);
            header.Children.Add(name);
            header.Children.Add(profileLabel);
            header.Children.Add(_profiles);
            header.Children.Add(new Border { Width = 10 });
            header.Children.Add(addProfile);
            header.Children.Add(editProfile);
            header.Children.Add(deleteProfile);
            header.Children.Add(new Border { Width = 18 });
            header.Children.Add(backup);
            var headerBar = new Border { Background = AppColors.Header, Padding = new Thickness(18, 12), Child = header };

            // Sidebar: one entry per section.
            _pages.ItemsSource = MacSections.Pages.Select(p => p.Title).ToList();
            _pages.SelectionChanged += (_, _) => ShowPage();
            var sidebar = new Border { Background = AppColors.Sidebar, Width = 210, Padding = new Thickness(6, 10), Child = _pages };

            // List area.
            _add.Classes.Add("accent");
            _add.Click += async (_, _) => await AddRecordAsync();
            _edit.Click += async (_, _) => await EditRecordAsync();
            _delete.Click += async (_, _) => await DeleteRecordAsync();
            _open.Click += async (_, _) => await OpenDocumentAsync();
            _grid.DoubleTapped += async (_, _) =>
            {
                if (CurrentPage.Section == Sections.Documents) await OpenDocumentAsync();
                else await EditRecordAsync();
            };
            _grid.SelectionChanged += (_, _) => UpdateButtons();

            var toolbar = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            actions.Children.Add(_add);
            actions.Children.Add(_edit);
            actions.Children.Add(_delete);
            actions.Children.Add(_open);
            DockPanel.SetDock(actions, Dock.Right);
            toolbar.Children.Add(actions);
            toolbar.Children.Add(_pageTitle);

            var main = new DockPanel { Margin = new Thickness(18, 14, 18, 18) };
            DockPanel.SetDock(toolbar, Dock.Top);
            DockPanel.SetDock(_empty, Dock.Top);
            main.Children.Add(toolbar);
            main.Children.Add(_empty);
            main.Children.Add(new Border { BorderBrush = new SolidColorBrush(Color.Parse("#D3E3E2")), BorderThickness = new Thickness(1), Child = _grid });

            var root = new DockPanel { Background = new SolidColorBrush(Color.Parse("#F2F7F7")) };
            DockPanel.SetDock(headerBar, Dock.Top);
            DockPanel.SetDock(sidebar, Dock.Left);
            root.Children.Add(headerBar);
            root.Children.Add(sidebar);
            root.Children.Add(main);
            return root;
        }

        // ---------- Startup: unlock the key, then load the profiles ----------

        private async Task StartAsync()
        {
            try
            {
                Directory.CreateDirectory(Db.Folder);
                if (!KeyStore.TryUnlock(out bool createdNewKey) && !await ImportKeyAtStartupAsync())
                {
                    Close();
                    return;
                }

                Profiles.EnsureMainDatabase();
                NameCipher.UpgradeAll(Db.MainDbPath);   // names in records copied from an older Windows version
                IsEnabled = true;

                if (createdNewKey &&
                    await Dialogs.Confirm(this, "Back up your key",
                        "Your records are protected by a key kept in this Mac's Keychain, so only your Mac account can open them.\n\n" +
                        "If you move to a new Mac, you'll need a backup of this key to open your records. Create a password-protected backup now?\n\n" +
                        "(You can also do it later with Back Up Key...)", "Back Up Now", "Later"))
                    await ExportKeyAsync();

                var profiles = LoadProfiles(Profiles.GetState("current_database"));
                if (profiles == 0) await AddProfileAsync(firstRun: true);
                if (_pages.SelectedIndex < 0) _pages.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                await Dialogs.Message(this, "My Medical Database", "Something went wrong opening your records:\n\n" + ex.Message);
                Close();
            }
        }

        /// <summary>Records exist but this computer has no key for them (new Mac, or records copied from Windows).</summary>
        private async Task<bool> ImportKeyAtStartupAsync()
        {
            while (true)
            {
                if (!await Dialogs.Confirm(this, "Unlock My Medical Database",
                        "Your medical records are encrypted, and this Mac doesn't have their key yet.\n\n" +
                        "This happens on a new Mac, or with records copied from Windows. To open them, choose the backup key file " +
                        "(.mmdkey) you exported with Back Up Key... (or Profile → Export Backup Key... on Windows).\n\nChoose the backup key file now?",
                        "Choose File...", "Quit"))
                    return false;

                string? path = await Dialogs.OpenFile(this, "Choose your backup key", "Backup key", "*.mmdkey");
                if (path == null) continue;
                string? password = await Dialogs.Password(this, "Enter the password you chose when you exported this backup key.", confirm: false);
                if (password == null) continue;

                byte[] key;
                try { key = KeyBackup.Read(await File.ReadAllBytesAsync(path), password); }
                catch (CryptographicException)
                {
                    await Dialogs.Message(this, "Unlock failed", "That password is wrong, or the file isn't a My Medical Database backup key.");
                    continue;
                }
                if (!KeyStore.KeyOpensRecords(key))
                {
                    await Dialogs.Message(this, "Unlock failed", "That backup key is for different records. Choose the key that was exported with these records.");
                    continue;
                }
                KeyStore.UseImportedKey(key);
                await Dialogs.Message(this, "My Medical Database", "Backup key imported. Your records are unlocked.");
                return true;
            }
        }

        private async Task ExportKeyAsync()
        {
            string? password = await Dialogs.Password(this,
                "Choose a password for the backup key. You'll need it to open your records on another computer.\n" +
                "Keep the file and the password somewhere safe (not only on this computer).", confirm: true);
            if (password == null) return;
            string? path = await Dialogs.SaveFile(this, "Save backup key", $"My Medical Database backup key {DateTime.Now:yyyy-MM-dd}.mmdkey", "Backup key", "mmdkey");
            if (path == null) return;
            await File.WriteAllBytesAsync(path, KeyStore.CreateBackup(password));
            await Dialogs.Message(this, "Backup key saved", "Backup key saved to:\n" + path);
        }

        // ---------- Profiles ----------

        private int LoadProfiles(string? select)
        {
            var list = Profiles.List();
            _loadingProfiles = true;
            _profiles.ItemsSource = list;
            var pick = list.FirstOrDefault(p => p.DbName == select) ?? list.FirstOrDefault();
            _profiles.SelectedItem = pick;
            _loadingProfiles = false;
            if (pick != null) Profiles.Use(pick.DbName);
            ShowPage();
            return list.Count;
        }

        private void OnProfileChanged()
        {
            if (_loadingProfiles || _profiles.SelectedItem is not ProfileItem p || p.DbName == Db.CurrentDatabase) return;
            Profiles.Use(p.DbName);
            ShowPage();
        }

        private async Task AddProfileAsync(bool firstRun)
        {
            var win = new ProfileWindow(null, firstRun);
            if (!await win.ShowDialog<bool>(this)) return;
            string dbName = Profiles.Add(win.Result);
            LoadProfiles(dbName);
        }

        private async Task EditProfileAsync()
        {
            if (_profiles.SelectedItem is not ProfileItem p) return;
            var win = new ProfileWindow(Profiles.Load(p.DbName));
            if (!await win.ShowDialog<bool>(this)) return;
            Profiles.Update(p.DbName, win.Result);
            LoadProfiles(p.DbName);
        }

        private async Task DeleteProfileAsync()
        {
            if (_profiles.SelectedItem is not ProfileItem p) return;
            string deleted = Path.Combine(Db.Folder, "Deleted");
            if (!await Dialogs.Confirm(this, "Delete Person",
                    $"Delete \"{p.Display}\" and all of their medical records?\n\nTheir database file will be moved to:\n{deleted}\nso it can be recovered if this was a mistake.",
                    "Delete", "Cancel"))
                return;
            _grid.ItemsSource = null;
            Db.CurrentDatabase = null;
            try { Profiles.Delete(p.DbName); }
            catch (IOException ex)
            {
                await Dialogs.Message(this, "Delete Person", "The profile couldn't be deleted because its file is in use:\n\n" + ex.Message);
            }
            if (LoadProfiles(null) == 0) await AddProfileAsync(firstRun: true);
        }

        // ---------- Lists and records ----------

        private void ShowPage()
        {
            var page = CurrentPage;
            _pageTitle.Text = page.Title;
            _open.IsVisible = page.Section == Sections.Documents;
            _grid.Columns.Clear();
            for (int i = 0; i < page.Columns.Length; i++)
                _grid.Columns.Add(new DataGridTextColumn
                {
                    Header = page.Columns[i].Header,
                    Binding = new Binding($"Cells[{i}]"),
                    Width = i == page.Columns.Length - 1 ? new DataGridLength(Math.Max(page.Columns[i].Width, 200), DataGridLengthUnitType.Pixel) : new DataGridLength(page.Columns[i].Width),
                });

            if (Db.CurrentDatabase == null)
            {
                _grid.ItemsSource = null;
                _empty.IsVisible = false;
                UpdateButtons();
                return;
            }
            var rows = Records.List(page);
            _grid.ItemsSource = rows;
            _empty.Text = $"No {page.Title.ToLowerInvariant()} yet. Click Add to add one.";
            _empty.IsVisible = rows.Count == 0;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasProfile = Db.CurrentDatabase != null, selected = _grid.SelectedItem is RowItem;
            _add.IsEnabled = hasProfile;
            _edit.IsEnabled = _delete.IsEnabled = _open.IsEnabled = hasProfile && selected;
        }

        private async Task AddRecordAsync()
        {
            if (Db.CurrentDatabase == null) return;
            if (await new RecordEditorWindow(CurrentPage, null).ShowDialog<bool>(this)) ShowPage();
        }

        private async Task EditRecordAsync()
        {
            if (_grid.SelectedItem is not RowItem row) return;
            long id = row.Id;
            if (await new RecordEditorWindow(CurrentPage, id).ShowDialog<bool>(this))
            {
                ShowPage();
                _grid.SelectedItem = (_grid.ItemsSource as List<RowItem>)?.FirstOrDefault(r => r.Id == id);
            }
        }

        private async Task DeleteRecordAsync()
        {
            if (_grid.SelectedItem is not RowItem row) return;
            var page = CurrentPage;
            string what = row.Cells.FirstOrDefault(c => c.Length > 0) ?? page.Section.SingularName;
            string extra = page.Section.Table == "Practitioner" ? "\n\nRecords that name this practitioner keep their details, without a practitioner." : "";
            if (!await Dialogs.Confirm(this, "Delete " + page.Section.SingularName, $"Delete \"{what}\"? This can't be undone.{extra}", "Delete", "Cancel"))
                return;
            Records.Delete(page.Section, row.Id);
            ShowPage();
        }

        /// <summary>Saves the document to a temporary file and opens it in its usual app (deleted when this app closes).</summary>
        private async Task OpenDocumentAsync()
        {
            if (_grid.SelectedItem is not RowItem row) return;
            var (data, fileName) = Records.Document(row.Id);
            if (data == null)
            {
                await Dialogs.Message(this, "Open File", "This document has no file attached.");
                return;
            }
            Directory.CreateDirectory(TempDocs);
            string safeName = string.Concat((fileName.Length > 0 ? fileName : "document").Split(Path.GetInvalidFileNameChars()));
            string path = Path.Combine(TempDocs, $"{row.Id}_{safeName}");
            await File.WriteAllBytesAsync(path, data);
            if (OperatingSystem.IsMacOS()) Process.Start("open", [path]);
            else Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }

        private static void CleanUpTempDocuments()
        {
            try { if (Directory.Exists(TempDocs)) Directory.Delete(TempDocs, recursive: true); } catch { }
        }
    }
}
