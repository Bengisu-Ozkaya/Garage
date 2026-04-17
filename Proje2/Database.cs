using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Proje2
{
    internal class Database
    {
        private string connectionString = "Data Source=garaj.db";

        public void VeritabaniniOlustur()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Araclar (
                    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                    Marka   TEXT NOT NULL,
                    Model   TEXT NOT NULL,
                    Yil     TEXT NOT NULL,
                    Renk    TEXT NOT NULL
                )";
                using (var cmd = new SqliteCommand(sql, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool AracEkle(string marka, string model, string yil, string renk)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"INSERT INTO Araclar (Marka, Model, Yil, Renk) 
                                   VALUES (@Marka, @Model, @Yil, @Renk)";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Marka", marka);
                        cmd.Parameters.AddWithValue("@Model", model);
                        cmd.Parameters.AddWithValue("@Yil", yil);
                        cmd.Parameters.AddWithValue("@Renk", renk);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                return false;
            }
        }

        public List<string> AraclariGetir()
        {
            var liste = new List<string>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT Marka, Model, Yil, Renk FROM Araclar";
                using (var cmd = new SqliteCommand(sql, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add($"{reader["Marka"]} {reader["Model"]} - {reader["Yil"]} - {reader["Renk"]}");
                        }
                    }
                }
            }
            return liste;
        }
    }
}
