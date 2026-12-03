using System;
using System.Collections.Generic;
using System.Text;
using Food.Data;
using MySqlConnector;

namespace Food.Models
{
    internal class ArticleRepository
    {
        public List<Class_Article> GetAll()
        {
            var articles = new List<Class_Article>();

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                const string sql =
                    "SELECT id_article, nom_article, prix_article, temp_prepa, img " +
                    "FROM articles ORDER BY nom_article";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        articles.Add(Mapper(reader));
                    }
                }
            }
            return articles;
        }

        public Class_Article? GetById(int id)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                const string sql =
                    "SELECT id_article, nom_article, prix_article, temp_prepa, img " +
                    "FROM articles WHERE id_article = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        return reader.Read() ? Mapper(reader) : null;
                    }
                }
            }
        }
        private static Class_Article Mapper(MySqlDataReader reader)
        {
            return new Class_Article(
                Convert.ToInt32(reader["id_article"]),
                reader["nom_article"].ToString() ?? "",
                Convert.ToSingle(reader["prix_article"]),
                Convert.ToInt32(reader["temp_prepa"]),
                reader["img"] == DBNull.Value ? "" : reader["img"].ToString() ?? ""
            );
        }
    }
}
