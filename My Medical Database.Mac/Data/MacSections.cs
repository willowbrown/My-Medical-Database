namespace My_Medical_Database
{
    /// <summary>One column in a section's list.</summary>
    public sealed record ListColumn(string Column, string Header, string? Format = null, double Width = 150);

    /// <summary>A page in the Mac app: its list query and columns, and the fields its editor shows.</summary>
    public sealed class Page
    {
        public required string Title { get; init; }
        public required SectionDef Section { get; init; }
        public required string ListSql { get; init; }
        public required ListColumn[] Columns { get; init; }
        /// <summary>Columns whose drop-down suggestions come from the profile's own records (e.g. its pharmacies).</summary>
        public Dictionary<string, string> OptionsSql { get; init; } = [];
    }

    /// <summary>
    /// The pages of the Mac app, in the same order as the Windows app's toolbar. The simpler sections reuse the
    /// shared definitions in Sections.cs; medications, allergies, practitioners and pharmacies (custom forms on
    /// Windows) are described here with the same tables and columns, so records are interchangeable.
    /// </summary>
    internal static class MacSections
    {
        // Medication dates are stored as short dates (e.g. 12/4/2026), like the Windows app.
        private const string ShortDate = "M/d/yyyy";

        public static readonly SectionDef Medications = new()
        {
            Key = "Medications",
            Table = "Medication",
            IdColumn = "MedicationID",
            SingularName = "Medication",
            Fields =
            [
                new() { Column = "medication_name", Label = "Medication", Required = true },
                new() { Column = "dosage_unit_name", Label = "Dosage (e.g. 10 mg)" },
                new() { Column = "frequency_interval_name", Label = "Frequency", Kind = FieldKind.Combo,
                        Options = ["Daily 1 Tablet", "Daily 2 Tablets", "Twice a day", "Three times a day", "Weekly", "Monthly", "As Needed"] },
                new() { Column = "reason_note", Label = "Reason / Note", Kind = FieldKind.MultiLine },
                new() { Column = "practitioner_name", Label = "Prescriber", Kind = FieldKind.Combo },
                new() { Column = "pharmacy_name", Label = "Pharmacy", Kind = FieldKind.Combo },
                new() { Column = "start_date", Label = "Start Date", Kind = FieldKind.OptionalDate, StorageFormat = ShortDate },
                new() { Column = "end_date", Label = "End Date", Kind = FieldKind.OptionalDate, StorageFormat = ShortDate },
                new() { Column = "quantity_on_hand", Label = "Quantity On Hand", Kind = FieldKind.Integer },
                new() { Column = "refill_date", Label = "Refill Date", Kind = FieldKind.OptionalDate, StorageFormat = ShortDate },
            ]
        };

        public static readonly SectionDef Allergies = new()
        {
            Key = "Allergies",
            Table = "Allergy",
            SingularName = "Allergy",
            Fields =
            [
                new() { Column = "allergy_name", Label = "Allergy", Required = true },
                new() { Column = "type", Label = "Type", Kind = FieldKind.Combo, Options = ["Airborne", "Skin", "Medication", "Food", "Other"] },
                new() { Column = "severity", Label = "Severity", Kind = FieldKind.Combo, Options = ["Mild", "Moderate", "Severe"] },
                new() { Column = "start_date", Label = "Start Date", Kind = FieldKind.Date },
                new() { Column = "end_date", Label = "End Date", Kind = FieldKind.OptionalDate },
                new() { Column = "practioner_id", Label = "Practitioner", Kind = FieldKind.Practitioner },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef Practitioners = new()
        {
            Key = "Practitioners",
            Table = "Practitioner",
            IdColumn = "PractitionerID",
            SingularName = "Practitioner",
            Fields =
            [
                new() { Column = "practitioner_name", Label = "Name", Required = true },
                new() { Column = "specialty", Label = "Specialty" },
                new() { Column = "phone", Label = "Phone" },
                new() { Column = "fax", Label = "Fax" },
                new() { Column = "email", Label = "Email" },
                new() { Column = "web_link", Label = "Website" },
                new() { Column = "address", Label = "Address", Kind = FieldKind.MultiLine },
                new() { Column = "location", Label = "Location" },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly SectionDef Pharmacies = new()
        {
            Key = "Pharmacy",
            Table = "Pharmacy",
            SingularName = "Pharmacy",
            Fields =
            [
                new() { Column = "pharmacy_name", Label = "Name", Required = true },
                new() { Column = "location", Label = "Location", Kind = FieldKind.MultiLine },
                new() { Column = "phone", Label = "Phone" },
                new() { Column = "fax", Label = "Fax" },
                new() { Column = "web_link", Label = "Website" },
                new() { Column = "note", Label = "Note", Kind = FieldKind.MultiLine },
            ]
        };

        public static readonly Page[] Pages =
        [
            new()
            {
                Title = "Medications", Section = Medications,
                ListSql = "SELECT * FROM Medication ORDER BY medication_name COLLATE NOCASE",
                Columns = [new("medication_name", "Medication", Width: 190), new("dosage_unit_name", "Dosage", Width: 110),
                           new("frequency_interval_name", "Frequency", Width: 160), new("reason_note", "Reason/Note", Width: 180),
                           new("practitioner_name", "Prescriber"), new("start_date", "Start Date", Width: 110),
                           new("end_date", "End Date", Width: 110), new("pharmacy_name", "Pharmacy"),
                           new("quantity_on_hand", "On Hand", Width: 90), new("refill_date", "Refill On", Width: 110)],
                OptionsSql = new()
                {
                    ["practitioner_name"] = "SELECT practitioner_name FROM Practitioner WHERE practitioner_name <> '' ORDER BY practitioner_name COLLATE NOCASE",
                    ["pharmacy_name"] = "SELECT pharmacy_name FROM Pharmacy WHERE pharmacy_name <> '' ORDER BY pharmacy_name COLLATE NOCASE",
                },
            },
            new()
            {
                Title = "Pharmacies", Section = Pharmacies,
                ListSql = "SELECT * FROM Pharmacy ORDER BY pharmacy_name COLLATE NOCASE",
                Columns = [new("pharmacy_name", "Pharmacy", Width: 200), new("location", "Location", Width: 240), new("phone", "Phone"),
                           new("fax", "Fax"), new("web_link", "Website", Width: 220), new("note", "Note", Width: 300)],
            },
            new()
            {
                Title = "Allergies", Section = Allergies,
                ListSql = "SELECT a.*, p.practitioner_name AS practitioner FROM Allergy a LEFT JOIN Practitioner p ON p.PractitionerID = a.practioner_id ORDER BY a.allergy_name COLLATE NOCASE",
                Columns = [new("allergy_name", "Allergy", Width: 200), new("type", "Type", Width: 120), new("severity", "Severity", Width: 110),
                           new("start_date", "Start Date", Width: 200), new("end_date", "End Date", Width: 200),
                           new("practitioner", "Practitioner"), new("note", "Note", Width: 300)],
            },
            new()
            {
                Title = "Conditions", Section = Sections.Conditions,
                ListSql = "SELECT c.*, p.practitioner_name AS practitioner FROM Condition c LEFT JOIN Practitioner p ON p.PractitionerID = c.practioner_id ORDER BY c.condition_name COLLATE NOCASE",
                Columns = [new("condition_name", "Condition", Width: 220), new("type", "Type", Width: 140), new("severity", "Severity", Width: 110),
                           new("start_date", "Start Date", Width: 200), new("end_date", "End Date", Width: 200),
                           new("practitioner", "Practitioner"), new("note", "Note", Width: 300)],
            },
            new()
            {
                Title = "Readings", Section = Sections.Readings,
                ListSql = "SELECT * FROM reading ORDER BY created_at DESC, time DESC, ID DESC",
                Columns = [new("created_at", "Date", "ddd, MMM d, yyyy", 160), new("time", "Time", "t", 90), new("systolic", "Systolic", Width: 90),
                           new("diastolic", "Diastolic", Width: 90), new("pulse", "Pulse", Width: 80), new("weight", "Weight", Width: 90),
                           new("oxygen_saturation_percent", "Oxygen", Width: 90), new("glucose_mg_dL", "Glucose", Width: 90),
                           new("note", "Note", Width: 300)],
            },
            new()
            {
                Title = "Notes & Questions", Section = Sections.Notes,
                ListSql = "SELECT n.*, p.practitioner_name AS practitioner FROM Note n LEFT JOIN Practitioner p ON p.PractitionerID = n.practitioner_id ORDER BY n.ID DESC",
                Columns = [new("title", "Title", Width: 250), new("created_at", "Date", Width: 200), new("practitioner", "Practitioner"),
                           new("note", "Note", Width: 400)],
            },
            new()
            {
                Title = "Insurance", Section = Sections.Insurance,
                ListSql = "SELECT * FROM Insurance ORDER BY insurance_name COLLATE NOCASE",
                Columns = [new("insurance_name", "Insurance Name"), new("type", "Type", Width: 120), new("insurance_id", "Insurance ID"),
                           new("plan_name", "Plan Name"), new("plan_number", "Plan Number"), new("group_number", "Group Number"),
                           new("customer_service_phone", "Phone"), new("web_link", "Website", Width: 220),
                           new("start_date", "Start Date", Width: 200), new("end_date", "End Date", Width: 200), new("note", "Note", Width: 300)],
            },
            new()
            {
                Title = "Documents & Images", Section = Sections.Documents,
                // The file bytes are loaded only when a document is opened.
                ListSql = "SELECT ID, document_title, doc_date, file_name, CASE include_in_report WHEN 1 THEN 'Yes' ELSE '' END AS in_report, note FROM Document ORDER BY document_title COLLATE NOCASE",
                Columns = [new("document_title", "Document Name", Width: 200), new("doc_date", "Date", Width: 200),
                           new("file_name", "File (double-click to open)", Width: 250), new("in_report", "In Report", Width: 90), new("note", "Note", Width: 400)],
            },
            new()
            {
                Title = "Practitioners", Section = Practitioners,
                ListSql = "SELECT * FROM Practitioner ORDER BY practitioner_name COLLATE NOCASE",
                Columns = [new("practitioner_name", "Name", Width: 180), new("specialty", "Specialty"), new("phone", "Phone"), new("fax", "Fax"),
                           new("email", "Email", Width: 200), new("web_link", "Website", Width: 200), new("address", "Address", Width: 240),
                           new("location", "Location"), new("note", "Note", Width: 300)],
            },
            new()
            {
                Title = "Family History", Section = Sections.FamilyHistory,
                ListSql = "SELECT * FROM Family_History ORDER BY relationship, Medical_Event",
                Columns = [new("Medical_Event", "Medical Event", Width: 250), new("relationship", "Relationship"), new("age_years", "Age at Onset", Width: 110),
                           new("start_date", "Start Date", Width: 200), new("end_date", "End Date", Width: 200), new("note", "Note", Width: 300)],
            },
            new()
            {
                Title = "Contacts", Section = Sections.Contacts,
                ListSql = "SELECT * FROM Contact ORDER BY contact_name COLLATE NOCASE",
                Columns = [new("contact_name", "Name", Width: 200), new("relationship", "Relationship"), new("phone", "Phone"),
                           new("address", "Address", Width: 300), new("note", "Note", Width: 400)],
            },
        ];
    }
}
