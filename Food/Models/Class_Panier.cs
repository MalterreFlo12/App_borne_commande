using System;
using System.Collections.Generic;
using System.Text;

namespace Food.Models
{
    internal class Class_Panier
    {
        private readonly List<Class_LignePanier> _lignes = new();

        public IReadOnlyList<Class_LignePanier> Lignes => _lignes;
        public bool EstVide => _lignes.Count == 0;
        public float Total => _lignes.Sum(l => l.SousTotal);

        // Ajoute une unité : crée la ligne si l'article n'y est pas encore
        public void Ajouter(Class_Article article)
        {
            var ligne = _lignes.FirstOrDefault(l => l.Article.getId() == article.getId());
            if (ligne == null)
                _lignes.Add(new Class_LignePanier(article, 1));
            else
                ligne.Quantite++;
        }

        // Retire une unité : supprime la ligne quand la quantité tombe à 0
        public void RetirerUn(int idArticle)
        {
            var ligne = _lignes.FirstOrDefault(l => l.Article.getId() == idArticle);
            if (ligne == null) return;

            if (ligne.Quantite > 1)
                ligne.Quantite--;
            else
                _lignes.Remove(ligne);
        }

        public void Vider()
        {
            _lignes.Clear();
        }
    }
}
