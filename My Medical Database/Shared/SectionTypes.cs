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

}
