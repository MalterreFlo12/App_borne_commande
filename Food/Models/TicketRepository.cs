using Food.Data;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food.Models
{
    internal class TicketRepository
    {
        public Class_Ticket Creer(Class_Panier panier)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                DateTime date = DateTime.Now;
                decimal total = Math.Round((decimal)panier.Total, 2);

                // 1) Le ticket : MySQL génère l'id (AUTO_INCREMENT)
                int idTicket;
                using (var cmd = new MySqlCommand(
                    "INSERT INTO ticket (date_commande, total) VALUES (@date, @total)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.ExecuteNonQuery();
                    idTicket = (int)cmd.LastInsertedId;
                }

                // 2) Une ligne par article commandé
                foreach (var l in panier.Lignes)
                {
                    using var cmdLigne = new MySqlCommand(
                        "INSERT INTO ticket_ligne (id_ticket, id_article, quantite, prix_unitaire) " +
                        "VALUES (@ticket, @article, @qte, @prix)", conn, tx);

                    cmdLigne.Parameters.AddWithValue("@ticket", idTicket);
                    cmdLigne.Parameters.AddWithValue("@article", l.Article.getId());
                    cmdLigne.Parameters.AddWithValue("@qte", l.Quantite);
                    cmdLigne.Parameters.AddWithValue("@prix", Math.Round((decimal)l.Article.getprix_article(), 2));
                    cmdLigne.ExecuteNonQuery();
                }

                tx.Commit();

                // Copie des lignes : le panier sera vidé juste après,
                // le ticket doit garder sa propre liste
                var lignesCopie = panier.Lignes
                    .Select(l => new Class_LignePanier(l.Article, l.Quantite))
                    .ToList();

                return new Class_Ticket(idTicket, date, lignesCopie, panier.Total);
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
