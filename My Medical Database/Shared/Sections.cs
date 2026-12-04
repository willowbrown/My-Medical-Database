namespace My_Medical_Database
{
    /// <summary>
    /// Field layouts for the sections edited with the generic record editor (RecordEditorForm on Windows).
    /// Each Key must match the groupBox1.Text that Form1 sets when showing that list.
    /// Column names match the tables created in Form1.CreateDatabase.
    /// </summary>
    public static class Sections
    {
        public static readonly SectionDef Conditions = new()
        {
            Key = "Conditions",
            Table = "Condition",
            SingularName = "Condition",
            Fields =
            [
                new() { Column = "condition_name", Label = "Condition", Required = true },
                new() { Column = "type", Label = "Type", Kind = FieldKind.Combo,
                        Options = ["Chronic", "Acute", "Genetic", "Infectious", "Mental Health", "Injury", "Other"] },
                new() { Column = "severity", Label = "Severity", Kind = FieldKind.Combo, Options = ["Mild", "Moderate", "Severe"] },
                new() { Column = "start_date", Label = "Diagnosed / Start", Kind = FieldKind.Date },
                new() { Column = "end_date", Label = "Resolved / End", Kind = FieldKind.OptionalDate },
                new() { Column = "practioner_id", Label = "Practitioner", Kind = FieldKind.Practitioner },
                new() { Column = "note", Label = "Details / Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef Readings = new()
        {
            Key = "Readings",
            Table = "reading",
            SingularName = "Reading",
            Fields =
            [
                // These two columns are declared TIME in the table, so they must be stored as ISO text.
                new() { Column = "created_at", Label = "Date", Kind = FieldKind.Date, StorageFormat = "yyyy-MM-dd" },
                new() { Column = "time", Label = "Time", Kind = FieldKind.Time, StorageFormat = "HH:mm:ss" },
                new() { Column = "systolic", Label = "Systolic (top)", Kind = FieldKind.Integer },
                new() { Column = "diastolic", Label = "Diastolic (bottom)", Kind = FieldKind.Integer },
                new() { Column = "pulse", Label = "Pulse (bpm)", Kind = FieldKind.Integer },
                new() { Column = "weight", Label = "Weight", Kind = FieldKind.Decimal },
                new() { Column = "oxygen_saturation_percent", Label = "Oxygen (%)", Kind = FieldKind.Decimal },
                new() { Column = "glucose_mg_dL", Label = "Glucose (mg/dL)", Kind = FieldKind.Decimal },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef Notes = new()
        {
            Key = "Notes && Questions",
            Table = "Note",
            SingularName = "Note",
            Fields =
            [
                new() { Column = "title", Label = "Title", Required = true },
                new() { Column = "created_at", Label = "Date", Kind = FieldKind.Date },
                new() { Column = "practitioner_id", Label = "For Practitioner", Kind = FieldKind.Practitioner },
                new() { Column = "note", Label = "Note / Questions", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef Insurance = new()
        {
            Key = "Insurance",
            Table = "Insurance",
            SingularName = "Insurance",
            Fields =
            [
                new() { Column = "insurance_name", Label = "Insurance Name", Required = true },
                new() { Column = "type", Label = "Type", Kind = FieldKind.Combo,
                        Options = ["Medical", "Dental", "Vision", "Prescription", "Medicare", "Medicaid", "Supplemental", "Other"] },
                new() { Column = "insurance_id", Label = "Member / Insurance ID" },
                new() { Column = "plan_name", Label = "Plan Name" },
                new() { Column = "plan_number", Label = "Plan Number" },
                new() { Column = "group_number", Label = "Group Number" },
                new() { Column = "customer_service_phone", Label = "Phone" },
                new() { Column = "web_link", Label = "Website" },
                new() { Column = "start_date", Label = "Start Date", Kind = FieldKind.Date },
                new() { Column = "end_date", Label = "End Date", Kind = FieldKind.OptionalDate },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef Documents = new()
        {
            Key = "Documents && Images",
            Table = "Document",
            SingularName = "Document",
            Fields =
            [
                new() { Column = "file_data", Label = "File", Kind = FieldKind.File, Required = true, FileNameColumn = "file_name" },
                new() { Column = "document_title", Label = "Document Name", Required = true },
                new() { Column = "doc_date", Label = "Date", Kind = FieldKind.Date },
                new() { Column = "include_in_report", Label = "Include in Report", Kind = FieldKind.Bool },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef FamilyHistory = new()
        {
            Key = "Family History",
            Table = "Family_History",
            SingularName = "Family History",
            Fields =
            [
                new() { Column = "Medical_Event", Label = "Medical Event", Required = true },
                new() { Column = "relationship", Label = "Relationship", Kind = FieldKind.Combo,
                        Options = ["Mother", "Father", "Sister", "Brother", "Grandmother", "Grandfather",
                                   "Aunt", "Uncle", "Cousin", "Daughter", "Son", "Other"] },
                new() { Column = "age_years", Label = "Age at Onset", Kind = FieldKind.Integer },
                new() { Column = "start_date", Label = "Start Date", Kind = FieldKind.OptionalDate },
                new() { Column = "end_date", Label = "End Date", Kind = FieldKind.OptionalDate },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef Contacts = new()
        {
            Key = "Contacts",
            Table = "Contact",
            SingularName = "Contact",
            Fields =
            [
                new() { Column = "contact_name", Label = "Name", Required = true },
                new() { Column = "relationship", Label = "Relationship", Kind = FieldKind.Combo,
                        Options = ["Spouse", "Partner", "Parent", "Child", "Sibling", "Friend", "Caregiver", "Emergency Contact", "Other"] },
                new() { Column = "phone", Label = "Phone" },
                new() { Column = "address", Label = "Address", Kind = FieldKind.MultiLine },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef[] All = [Conditions, Readings, Notes, Insurance, Documents, FamilyHistory, Contacts];

        public static SectionDef? ForKey(string groupBoxText) => All.FirstOrDefault(s => s.Key == groupBoxText);
    }
}
