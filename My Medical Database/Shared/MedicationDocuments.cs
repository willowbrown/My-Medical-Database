using System.Data.SQLite;

namespace My_Medical_Database
{
    /// <summary>A document (from the Document table) attached to a medication.</summary>
    public sealed record AttachedDocument(long DocId, string Title, string FileName);

    /// <summary>
    /// Links between medications and documents (the Medication_Docs table). A medication can have any
    /// number of documents, and the same document can be attached to more than one medication.
    /// The files themselves live in the Document table, so they also show under Documents and Images.
    /// </summary>
    public static class MedicationDocuments
    {
        public const string CreateTableSql =
            "CREATE TABLE IF NOT EXISTS Medication_Docs (ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "medication_id INTEGER REFERENCES Medication(MedicationID) ON DELETE CASCADE, " +
            "doc_id INTEGER REFERENCES Document(ID) ON DELETE CASCADE, " +
            "UNIQUE (medication_id, doc_id))";

        /// <summary>
        /// Creates the table if it's missing, and upgrades the older layout that allowed only one
        /// document per medication.
        /// </summary>
        public static void EnsureTable(SQLiteConnection conn)
        {
            string? existing;
            using (var cmd = new SQLiteCommand("SELECT sql FROM sqlite_master WHERE type = 'table' AND name = 'Medication_Docs'", conn))
                existing = cmd.ExecuteScalar() as string;

            if (existing == null)
            {
                Exec(conn, null, CreateTableSql);
                return;
            }

            string compact = string.Join(" ", existing.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            if (!compact.Contains("medication_id INTEGER UNIQUE", StringComparison.OrdinalIgnoreCase)) return;

            using var tx = conn.BeginTransaction();
            Exec(conn, tx, "ALTER TABLE Medication_Docs RENAME TO Medication_Docs_old");
            Exec(conn, tx, CreateTableSql);
            Exec(conn, tx, "INSERT OR IGNORE INTO Medication_Docs (medication_id, doc_id) " +
                           "SELECT medication_id, doc_id FROM Medication_Docs_old " +
                           "WHERE medication_id IS NOT NULL AND doc_id IS NOT NULL");
            Exec(conn, tx, "DROP TABLE Medication_Docs_old");
            tx.Commit();
        }

        /// <summary>Documents attached to one medication, by name.</summary>
        public static List<AttachedDocument> ForMedication(SQLiteConnection conn, long medicationId)
        {
            EnsureTable(conn);
            return Read(conn,
                "SELECT d.ID, IFNULL(d.document_title, ''), IFNULL(d.file_name, '') FROM Medication_Docs md " +
                "JOIN Document d ON d.ID = md.doc_id WHERE md.medication_id = @m " +
                "ORDER BY d.document_title COLLATE NOCASE",
                medicationId);
        }

        /// <summary>Every document in the profile (for attaching one that is already stored).</summary>
        public static List<AttachedDocument> All(SQLiteConnection conn) =>
            Read(conn, "SELECT ID, IFNULL(document_title, ''), IFNULL(file_name, '') FROM Document " +
                       "ORDER BY document_title COLLATE NOCASE", null);

        /// <summary>Stores a new file in the Document table and returns its ID.</summary>
        public static long AddFile(SQLiteConnection conn, SQLiteTransaction? tx, string title, string fileName, byte[] data)
        {
            using var cmd = new SQLiteCommand(
                "INSERT INTO Document (file_data, document_title, file_name, doc_date, include_in_report) " +
                "VALUES (@data, @title, @name, @date, 0)", conn, tx);
            cmd.Parameters.AddWithValue("@data", data);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@name", fileName);
            cmd.Parameters.AddWithValue("@date", DateTime.Today.ToLongDateString());   // same format as the Documents form
            cmd.ExecuteNonQuery();
            return conn.LastInsertRowId;
        }

        /// <summary>Makes the medication's attached documents exactly the given ones.</summary>
        public static void SetLinks(SQLiteConnection conn, SQLiteTransaction? tx, long medicationId, IEnumerable<long> docIds)
        {
            using (var del = new SQLiteCommand("DELETE FROM Medication_Docs WHERE medication_id = @m", conn, tx))
            {
                del.Parameters.AddWithValue("@m", medicationId);
                del.ExecuteNonQuery();
            }
            using var ins = new SQLiteCommand("INSERT OR IGNORE INTO Medication_Docs (medication_id, doc_id) VALUES (@m, @d)", conn, tx);
            ins.Parameters.AddWithValue("@m", medicationId);
            var d = ins.Parameters.Add("@d", System.Data.DbType.Int64);
            foreach (long id in docIds.Distinct())
            {
                d.Value = id;
                ins.ExecuteNonQuery();
            }
        }

        /// <summary>The stored bytes and file name of a document, or null if it has no file.</summary>
        public static (byte[] Data, string FileName)? ReadFile(SQLiteConnection conn, long docId)
        {
            using var cmd = new SQLiteCommand("SELECT file_data, file_name FROM Document WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", docId);
            using var r = cmd.ExecuteReader();
            if (!r.Read() || r.IsDBNull(0)) return null;
            return ((byte[])r[0], r.IsDBNull(1) ? "document" : r.GetString(1));
        }

        /// <summary>
        /// Drops links whose medication or document was deleted. (Foreign keys are switched off for this
        /// app's databases, so ON DELETE CASCADE doesn't do it.)
        /// </summary>
        public static void RemoveOrphans(SQLiteConnection conn)
        {
            EnsureTable(conn);
            Exec(conn, null, "DELETE FROM Medication_Docs WHERE medication_id NOT IN (SELECT MedicationID FROM Medication) " +
                             "OR doc_id NOT IN (SELECT ID FROM Document)");
        }

        private static List<AttachedDocument> Read(SQLiteConnection conn, string sql, long? medicationId)
        {
            var list = new List<AttachedDocument>();
            using var cmd = new SQLiteCommand(sql, conn);
            if (medicationId != null) cmd.Parameters.AddWithValue("@m", medicationId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new AttachedDocument(r.GetInt64(0), r.GetString(1), r.GetString(2)));
            return list;
        }

        private static void Exec(SQLiteConnection conn, SQLiteTransaction? tx, string sql)
        {
            using var cmd = new SQLiteCommand(sql, conn, tx);
            cmd.ExecuteNonQuery();
        }
    }
}
