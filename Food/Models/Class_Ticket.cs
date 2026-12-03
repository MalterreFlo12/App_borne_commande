using System;
using System.Collections.Generic;
using System.Text;

namespace Food.Models
{
    internal class Class_Ticket
    {
        public int Id { get; }
        public DateTime DateCommande { get; }
        public IReadOnlyList<Class_LignePanier> Lignes { get; }
        public float Total { get; }

        public Class_Ticket(int id, DateTime dateCommande,
                            IReadOnlyList<Class_LignePanier> lignes, float total)
        {
            Id = id;
            DateCommande = dateCommande;
            Lignes = lignes;
            Total = total;
        }
    }
}
