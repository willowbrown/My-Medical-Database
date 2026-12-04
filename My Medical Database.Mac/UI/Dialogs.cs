using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace My_Medical_Database
{
    /// <summary>Small modal dialogs: messages, yes/no questions, passwords and file pickers.</summary>
    internal static class Dialogs
    {
        public static async Task Message(Window owner, string title, string text)
        {
            var dlg = Make(title, text, out var buttons);
            var ok = new Button { Content = "OK", IsDefault = true, IsCancel = true, MinWidth = 80 };
            ok.Classes.Add("accent");
            ok.Click += (_, _) => dlg.Close();
            buttons.Children.Add(ok);
            await dlg.ShowDialog(owner);
        }

        public static async Task<bool> Confirm(Window owner, string title, string text, string yes = "Yes", string no = "No")
        {
            var dlg = Make(title, text, out var buttons);
            var yesBtn = new Button { Content = yes, MinWidth = 80 };
            var noBtn = new Button { Content = no, IsDefault = true, IsCancel = true, MinWidth = 80 };
            yesBtn.Click += (_, _) => dlg.Close(true);
            noBtn.Click += (_, _) => dlg.Close(false);
            buttons.Children.Add(noBtn);
            buttons.Children.Add(yesBtn);
            return await dlg.ShowDialog<bool>(owner);
        }

        /// <summary>Asks for a password; with confirm, asks twice and requires at least 8 characters. Null if cancelled.</summary>
        public static async Task<string?> Password(Window owner, string prompt, bool confirm)
        {
            var dlg = Make("Backup key password", prompt, out var buttons);
            var body = (StackPanel)((Border)dlg.Content!).Child!;
            var first = new TextBox { PasswordChar = '•', Watermark = "Password", Width = 360, HorizontalAlignment = HorizontalAlignment.Left };
            var second = new TextBox { PasswordChar = '•', Watermark = "Type it again", Width = 360, HorizontalAlignment = HorizontalAlignment.Left };
            var error = new TextBlock { Foreground = Brushes.Firebrick, IsVisible = false };
            body.Children.Insert(1, first);
            if (confirm) body.Children.Insert(2, second);
            body.Children.Insert(body.Children.Count - 1, error);

            var ok = new Button { Content = "OK", IsDefault = true, MinWidth = 80 };
            ok.Classes.Add("accent");
            var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 80 };
            ok.Click += (_, _) =>
            {
                string p = first.Text ?? "";
                string? problem = p.Length == 0 ? "Please enter the password."
                    : confirm && p.Length < 8 ? "Please use at least 8 characters."
                    : confirm && p != second.Text ? "The two passwords don't match."
                    : null;
                if (problem != null) { error.Text = problem; error.IsVisible = true; return; }
                dlg.Close(p);
            };
            cancel.Click += (_, _) => dlg.Close(null);
            buttons.Children.Add(cancel);
            buttons.Children.Add(ok);
            dlg.Opened += (_, _) => first.Focus();
            return await dlg.ShowDialog<string?>(owner);
        }

        public static async Task<string?> OpenFile(Window owner, string title, string? typeName = null, string? pattern = null)
        {
            var options = new FilePickerOpenOptions { Title = title, AllowMultiple = false };
            if (typeName != null && pattern != null)
                options.FileTypeFilter = [new FilePickerFileType(typeName) { Patterns = [pattern] }, FilePickerFileTypes.All];
            var files = await owner.StorageProvider.OpenFilePickerAsync(options);
            return files.Count > 0 ? files[0].TryGetLocalPath() : null;
        }

        public static async Task<string?> SaveFile(Window owner, string title, string suggestedName, string typeName, string extension)
        {
            var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = title,
                SuggestedFileName = suggestedName,
                DefaultExtension = extension,
                ShowOverwritePrompt = true,
                FileTypeChoices = [new FilePickerFileType(typeName) { Patterns = ["*." + extension] }],
            });
            return file?.TryGetLocalPath();
        }

        private static Window Make(string title, string text, out StackPanel buttons)
        {
            buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
            var body = new StackPanel { Spacing = 10 };
            body.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = 440 });
            body.Children.Add(buttons);
            return new Window
            {
                Title = title,
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false,
                Content = new Border { Padding = new Thickness(20), Child = body },
            };
        }
    }
}
