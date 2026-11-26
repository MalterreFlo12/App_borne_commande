using System;
using System.Collections.Generic;
using System.Text;
using Food.Models;

namespace Food.View
{
    internal interface IArticlesView
    {
        event EventHandler<int>? ArticleSelectionne;

        void AfficherArticles(IEnumerable<Class_Article> articles);
        void AfficherErreur(string message);
    }
}
