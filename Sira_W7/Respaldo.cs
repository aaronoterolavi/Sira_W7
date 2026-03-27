using System.Data.SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sira_W7
{
    public class Respaldo
    {
        public string Backup(string rutaSqlite, string rutaBackupFolder)
        {
            Directory.CreateDirectory(rutaBackupFolder);

            string fileName = DateTime.Now.ToString("yyyy-MM-dd_hh_mm_ss_tt") + "_backupDb.sqlite";
            string destino = Path.Combine(rutaBackupFolder, fileName);

            using (SQLiteConnection source = new SQLiteConnection("Data Source=" + rutaSqlite))
            {
                using (SQLiteConnection destination = new SQLiteConnection("Data Source=" + destino))
                {
                    source.Open();
                    destination.Open();

                    source.BackupDatabase(destination, "main", "main", -1, null, 0);
                }
            }

            return destino;
        }
    }
}
