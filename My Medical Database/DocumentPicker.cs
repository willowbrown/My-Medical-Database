namespace My_Medical_Database
{
    /// <summary>Lets the user tick one or more documents that are already stored in Documents &amp; Images.</summary>
    internal static class DocumentPicker
    {
        public static List<AttachedDocument> Pick(IWin32Window owner, IReadOnlyList<AttachedDocument> documents)
        {
            using var form = new Form
            {
                Text = "Add Documents",
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(460, 340),
                MinimumSize = new Size(320, 240),
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                ShowIcon = false,
            };

            var prompt = new Label
            {
                Text = "Tick the documents to attach to this medication:",
                Dock = DockStyle.Top,
                Height = 28,
                Padding = new Padding(8, 8, 8, 0),
            };

            var list = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                CheckOnClick = true,
                IntegralHeight = false,
                Font = new Font("Microsoft Sans Serif", 9.75F),
            };
            foreach (var d in documents)
                list.Items.Add(new Item(d));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 4, 8, 0) };
            body.Controls.Add(list);

            var ok = new Button { Text = "Add", DialogResult = DialogResult.OK, Size = new Size(80, 28), Enabled = false };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Size = new Size(80, 28) };
            // ItemCheck fires before the check changes, so look again once it has.
            list.ItemCheck += (_, _) => form.BeginInvoke(() => ok.Enabled = list.CheckedItems.Count > 0);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 40,
                Padding = new Padding(6),
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(ok);

            form.Controls.Add(body);
            form.Controls.Add(prompt);
            form.Controls.Add(buttons);
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            if (form.ShowDialog(owner) != DialogResult.OK) return [];
            return list.CheckedItems.Cast<Item>().Select(i => i.Doc).ToList();
        }

        private sealed record Item(AttachedDocument Doc)
        {
            public override string ToString()
            {
                string title = Doc.Title.Length > 0 ? Doc.Title : Doc.FileName;
                return Doc.FileName.Length > 0 && Doc.FileName != title ? $"{title}   ({Doc.FileName})" : title;
            }
        }
    }
}
