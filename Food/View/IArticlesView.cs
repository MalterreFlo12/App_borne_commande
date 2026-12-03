using System;
using System.Collections.Generic;
using System.Text;
using Food.Models;

namespace Food.View
{
    internal interface IArticlesView
    {
        // Actions de l'utilisateur
        event EventHandler<int>? ArticleSelectionne;   // clic sur une carte
        event EventHandler<int>? RetirerDemande;       // id de l'article à retirer une fois
        event EventHandler? ViderDemande;
        event EventHandler? CommanderDemande;

        // Affichage
        void AfficherArticles(IEnumerable<Class_Article> articles);
        void AfficherPanier(Class_Panier panier);
        void AfficherTicket(Class_Ticket ticket);
        void AfficherErreur(string message);
    }
}
