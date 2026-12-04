namespace My_Medical_Database
{
    /// <summary>A larger window for typing a note that is too long for its one-line box.</summary>
    internal static class NoteDialog
    {
        /// <summary>Shows the note for editing. Returns the new text, or null if the user cancelled.</summary>
        public static string? Edit(IWin32Window? owner, string title, string text)
        {
            using var form = new Form
            {
                Text = title,
                StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent,
                ClientSize = new Size(520, 320),
                MinimumSize = new Size(320, 220),
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                ShowIcon = false,
                FormBorderStyle = FormBorderStyle.Sizable,
            };

            var box = new TextBox
            {
                Multiline = true,
                AcceptsReturn = true,
                AcceptsTab = false,
                WordWrap = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Microsoft Sans Serif", 9.75F),
                Text = (text ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n"),
                Dock = DockStyle.Fill,
            };

            var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Size = new Size(80, 28) };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Size = new Size(80, 28) };

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 40,
                Padding = new Padding(6),
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(ok);

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 8, 8, 0) };
            body.Controls.Add(box);

            form.Controls.Add(body);
            form.Controls.Add(buttons);
            form.AcceptButton = null;          // Enter adds a new line in the note
            form.CancelButton = cancel;

            form.Shown += (_, _) => { box.Focus(); box.SelectionStart = box.TextLength; };

            var result = owner == null ? form.ShowDialog() : form.ShowDialog(owner);
            return result == DialogResult.OK ? box.Text : null;
        }
    }
}
