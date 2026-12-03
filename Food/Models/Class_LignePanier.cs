using System;
using System.Collections.Generic;
using System.Text;

namespace Food.Models
{
    internal class Class_LignePanier
    {
        public Class_Article Article { get; }
        public int Quantite { get; set; }

        public float SousTotal => Article.getprix_article() * Quantite;

        public Class_LignePanier(Class_Article article, int quantite)
        {
            Article = article;
            Quantite = quantite;
        }
    }
}
