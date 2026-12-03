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
        private readonly TicketRepository _ticketRepo;
        private readonly Class_Panier _panier;

        public Controller_Articles(IArticlesView view)
        {
            _view = view;
            _repo = new ArticleRepository();
            _ticketRepo = new TicketRepository();
            _panier = new Class_Panier();

            _view.ArticleSelectionne += OnArticleSelectionne;
            _view.RetirerDemande += OnRetirerDemande;
            _view.ViderDemande += OnViderDemande;
            _view.CommanderDemande += OnCommanderDemande;
        }

        public void Charger_Produit()
        {
            try
            {
                _view.AfficherArticles(_repo.GetAll());
                _view.AfficherPanier(_panier);   // panier vide au démarrage
            }
            catch (Exception ex)
            {
                _view.AfficherErreur("Impossible de charger les articles : " + ex.Message);
            }
        }

        private void OnArticleSelectionne(object? sender, int idArticle)
        {
            try
            {
                var article = _repo.GetById(idArticle);
                if (article == null) return;

                _panier.Ajouter(article);
                _view.AfficherPanier(_panier);
            }
            catch (Exception ex)
            {
                _view.AfficherErreur("Impossible d'ajouter l'article : " + ex.Message);
            }
        }

        private void OnRetirerDemande(object? sender, int idArticle)
        {
            _panier.RetirerUn(idArticle);
            _view.AfficherPanier(_panier);
        }

        private void OnViderDemande(object? sender, EventArgs e)
        {
            _panier.Vider();
            _view.AfficherPanier(_panier);
        }

        private void OnCommanderDemande(object? sender, EventArgs e)
        {
            if (_panier.EstVide)
            {
                _view.AfficherErreur("Le panier est vide.");
                return;
            }

            try
            {
                Class_Ticket ticket = _ticketRepo.Creer(_panier);

                _panier.Vider();
                _view.AfficherPanier(_panier);
                _view.AfficherTicket(ticket);
            }
            catch (Exception ex)
            {
                _view.AfficherErreur("La commande n'a pas pu être enregistrée : " + ex.Message);
            }
        }
    }
}
