using Food.Models;
using Food.View;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food.Controllers
{
    internal class Controller_Articles
    {
        private readonly IArticlesView _view;
        private readonly ArticleRepository _repo;

        public Controller_Articles(IArticlesView view)
        {
            _view = view;
            _repo = new ArticleRepository();

            _view.ArticleSelectionne += OnArticleSelectionne;
        }

        public void Charger_Produit()
        {
            try
            {
                _view.AfficherArticles(_repo.GetAll());
            }
            catch (Exception ex)
            {
                _view.AfficherErreur("Impossible de charger les articles : " + ex.Message);
            }
        }

        private void OnArticleSelectionne(object? sender, int idArticle)
        {
            var a = _repo.GetById(idArticle);
            if (a == null) return;

            // À remplacer par ta vraie logique (ajout au panier, détail, etc.)
            MessageBox.Show(
                $"{a.getnom()}\nPrix : {a.getprix_article():C2}\nPréparation : {a.gettemp_prepa()} min",
                "Article");
        }
    }
}
