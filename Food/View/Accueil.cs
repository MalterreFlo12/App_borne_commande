using Food.Controllers;
using Food.Models;
using Food.View;
using Food.Views;

namespace Food
{
    internal partial class Accueil : Form, IArticlesView
    {
        public event EventHandler<int>? ArticleSelectionne;
        public event EventHandler<int>? RetirerDemande;
        public event EventHandler? ViderDemande;
        public event EventHandler? CommanderDemande;

        private readonly Controller_Articles _controller;

        public Accueil()
        {
            InitializeComponent();
            _controller = new Controller_Articles(this);
        }

        private void Accueil_Load(object sender, EventArgs e)
        {
            _controller.Charger_Produit();
        }

        // ---------- Boutons du panier ----------

        private void btnCommander_Click(object sender, EventArgs e)
        {
            CommanderDemande?.Invoke(this, EventArgs.Empty);
        }

        private void btnVider_Click(object sender, EventArgs e)
        {
            ViderDemande?.Invoke(this, EventArgs.Empty);
        }

        private void btnRetirer_Click(object sender, EventArgs e)
        {
            if (lvPanier.SelectedItems.Count == 0) return;

            int idArticle = (int)lvPanier.SelectedItems[0].Tag!;
            RetirerDemande?.Invoke(this, idArticle);
        }

        // ---------- IArticlesView ----------

        public void AfficherArticles(IEnumerable<Class_Article> articles)
        {
            flowArticles.SuspendLayout();

            // Clear() ne libère pas les contrôles : on les dispose un par un
            for (int i = flowArticles.Controls.Count - 1; i >= 0; i--)
            {
                var ctrl = flowArticles.Controls[i];
                flowArticles.Controls.RemoveAt(i);
                ctrl.Dispose();
            }

            foreach (var a in articles)
            {
                var carte = new ArticleCard();
                carte.SetArticle(a);
                carte.CarteCliquee += (s, id) => ArticleSelectionne?.Invoke(this, id);
                flowArticles.Controls.Add(carte);
            }

            flowArticles.ResumeLayout();
        }

        public void AfficherPanier(Class_Panier panier)
        {
            // On mémorise la ligne sélectionnée pour la resélectionner après le rafraîchissement
            int? idSelectionne = lvPanier.SelectedItems.Count > 0
                ? (int)lvPanier.SelectedItems[0].Tag!
                : null;

            lvPanier.BeginUpdate();
            lvPanier.Items.Clear();

            foreach (var l in panier.Lignes)
            {
                var item = new ListViewItem(l.Article.getnom());
                item.SubItems.Add(l.Quantite.ToString());
                item.SubItems.Add(l.SousTotal.ToString("C2"));
                item.Tag = l.Article.getId();
                item.Selected = (idSelectionne == l.Article.getId());
                lvPanier.Items.Add(item);
            }

            lvPanier.EndUpdate();

            lblTotal.Text = $"Total : {panier.Total:C2}";
            btnCommander.Enabled = !panier.EstVide;
            btnVider.Enabled = !panier.EstVide;
            btnRetirer.Enabled = !panier.EstVide;
        }

        public void AfficherTicket(Class_Ticket ticket)
        {
            using var f = new Form_Ticket(ticket);
            f.ShowDialog(this);
        }

        public void AfficherErreur(string message)
        {
            MessageBox.Show(message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
