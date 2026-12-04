using Microsoft.Data.Sqlite;

namespace payrollfinals.Data
{
    // Taga-convert ng path ng mga file ng empleyado (larawan, resume, PSA)
    // Database: relative (Documents/<Id>/photo.jpg). App: buong path.
    public static class DocumentPaths
    {
        public static string Root =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PayrollFinals");

        // Para sa pag-save sa database
        public static string ToRelative(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return "";

            if (!Path.IsPathRooted(path))
                return path.Replace('\\', '/');

            string rel = Path.GetRelativePath(Root, path);

            // Kapag nasa labas ng PayrollFinals folder, iwan na lang
            if (rel.StartsWith("..") || Path.IsPathRooted(rel))
                return path;

            return rel.Replace('\\', '/');
        }

        // Para sa pagbasa mula sa database
        public static string ToAbsolute(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return "";
            if (Path.IsPathRooted(path)) return path;   // lumang record na buong path pa

            return Path.Combine(Root, path.Replace('/', Path.DirectorySeparatorChar));
        }

        // Ginagawang relative ang lahat ng lumang buong path sa database
        // (walang binubura, path lang sa database ang binabago, hindi ang mga file)
        public static void MigrateToRelative()
        {
            using var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();

            var rows = new List<(string Id, string Resume, string Psa, string Photo)>();

            using (var read = conn.CreateCommand())
            {
                read.CommandText =
                    "SELECT Id, ResumePath, PsaPath, PhotoPath FROM Employees";
                using var r = read.ExecuteReader();
                while (r.Read())
                {
                    rows.Add((
                        r.GetString(0),
                        r.IsDBNull(1) ? "" : r.GetString(1),
                        r.IsDBNull(2) ? "" : r.GetString(2),
                        r.IsDBNull(3) ? "" : r.GetString(3)));
                }
            }

            foreach (var row in rows)
            {
                string resume = ToRelative(row.Resume);
                string psa = ToRelative(row.Psa);
                string photo = ToRelative(row.Photo);

                // Laktawan kung relative na lahat
                if (resume == row.Resume && psa == row.Psa && photo == row.Photo)
                    continue;

                using var upd = conn.CreateCommand();
                upd.CommandText = @"
                    UPDATE Employees
                    SET ResumePath = $resume, PsaPath = $psa, PhotoPath = $photo
                    WHERE Id = $id";
                upd.Parameters.AddWithValue("$resume", resume);
                upd.Parameters.AddWithValue("$psa", psa);
                upd.Parameters.AddWithValue("$photo", photo);
                upd.Parameters.AddWithValue("$id", row.Id);
                upd.ExecuteNonQuery();
            }
        }
    }
}