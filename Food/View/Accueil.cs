using Food.Controllers;
using Food.Models;
using Food.View;

namespace Food
{
    internal partial class Accueil : Form, IArticlesView
    {
        public event EventHandler<int>? ArticleSelectionne;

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

        public void AfficherErreur(string message)
        {
            MessageBox.Show(message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
