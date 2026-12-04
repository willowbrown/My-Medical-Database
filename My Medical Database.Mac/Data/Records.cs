using System.Data.SQLite;
using System.Globalization;

namespace My_Medical_Database
{
    /// <summary>One row in a list: the record's ID and the text of each visible column.</summary>
    public sealed class RowItem
    {
        public required long Id { get; init; }
        public required string[] Cells { get; init; }
    }

    public sealed record PractitionerItem(long Id, string Name)
    {
        public override string ToString() => Name;
    }

    /// <summary>Reading and writing records in the current profile's database, the same way the Windows app does.</summary>
    internal static class Records
    {
        public static List<RowItem> List(Page page)
        {
            var rows = new List<RowItem>();
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand(page.ListSql, conn);
            using var r = cmd.ExecuteReader();
            int idOrdinal = r.GetOrdinal(page.Section.IdColumn);
            int[] ordinals = page.Columns.Select(c => r.GetOrdinal(c.Column)).ToArray();
            while (r.Read())
            {
                var cells = new string[ordinals.Length];
                for (int i = 0; i < ordinals.Length; i++)
                    cells[i] = FormatCell(r.IsDBNull(ordinals[i]) ? null : r.GetValue(ordinals[i]), page.Columns[i].Format);
                rows.Add(new RowItem { Id = Convert.ToInt64(r.GetValue(idOrdinal)), Cells = cells });
            }
            return rows;
        }

        private static string FormatCell(object? value, string? format)
        {
            if (value == null) return "";
            if (format != null)
            {
                if (value is DateTime dt) return dt.ToString(format, CultureInfo.CurrentCulture);
                if (DateTime.TryParse(value.ToString(), CultureInfo.CurrentCulture, DateTimeStyles.None, out var parsed))
                    return parsed.ToString(format, CultureInfo.CurrentCulture);
            }
            return Convert.ToString(value, CultureInfo.CurrentCulture) ?? "";
        }

        /// <summary>Column values of one record (file bytes are not loaded).</summary>
        public static Dictionary<string, object?> Load(SectionDef section, long id)
        {
            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand($"SELECT * FROM {section.Table} WHERE {section.IdColumn} = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return values;
            for (int i = 0; i < r.FieldCount; i++)
            {
                string name = r.GetName(i);
                if (section.Fields.Any(f => f.Kind == FieldKind.File && f.Column.Equals(name, StringComparison.OrdinalIgnoreCase))) continue;
                values[name] = r.IsDBNull(i) ? null : r.GetValue(i);
            }
            return values;
        }

        /// <summary>Inserts (id = null) or updates a record with the given column values.</summary>
        public static void Save(SectionDef section, long? id, IReadOnlyList<(string Column, object? Value)> values)
        {
            string sql = id.HasValue
                ? $"UPDATE {section.Table} SET {string.Join(", ", values.Select((v, i) => $"{v.Column} = @p{i}"))} WHERE {section.IdColumn} = @id"
                : $"INSERT INTO {section.Table} ({string.Join(", ", values.Select(v => v.Column))}) VALUES ({string.Join(", ", values.Select((_, i) => $"@p{i}"))})";
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand(sql, conn);
            for (int i = 0; i < values.Count; i++) cmd.Parameters.AddWithValue($"@p{i}", values[i].Value ?? DBNull.Value);
            if (id.HasValue) cmd.Parameters.AddWithValue("@id", id.Value);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(SectionDef section, long id)
        {
            using var conn = Db.OpenCurrent();
            using var tx = conn.BeginTransaction();
            if (section.Table == "Practitioner")
            {
                // Records that pointed at this practitioner keep their data, just without a practitioner (as on Windows).
                foreach (var (t, c) in new[] { ("Allergy", "practioner_id"), ("Condition", "practioner_id"), ("Note", "practitioner_id") })
                {
                    using var clear = new SQLiteCommand($"UPDATE {t} SET {c} = NULL WHERE {c} = @id", conn, tx);
                    clear.Parameters.AddWithValue("@id", id);
                    clear.ExecuteNonQuery();
                }
            }
            using var cmd = new SQLiteCommand($"DELETE FROM {section.Table} WHERE {section.IdColumn} = @id", conn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            tx.Commit();
        }

        public static List<PractitionerItem> PractitionerList()
        {
            var list = new List<PractitionerItem>();
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand("SELECT PractitionerID, practitioner_name FROM Practitioner ORDER BY practitioner_name COLLATE NOCASE", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(new PractitionerItem(r.GetInt64(0), r.Str(1)));
            return list;
        }

        public static List<string> Strings(string sql)
        {
            var list = new List<string>();
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(r.Str(0));
            return list.Distinct(StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        /// <summary>A stored document's bytes and file name.</summary>
        public static (byte[]? Data, string FileName) Document(long id)
        {
            using var conn = Db.OpenCurrent();
            using var cmd = new SQLiteCommand("SELECT file_data, file_name FROM Document WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read() || r.IsDBNull(0)) return (null, "");
            return ((byte[])r.GetValue(0), r.Str(1));
        }
    }
}
