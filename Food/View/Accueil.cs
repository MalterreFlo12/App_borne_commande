using Food.Controllers;
using Food.Models;
using Food.View;

namespace Food
{
    public partial class Accueil : Form, IArticlesView
    {
        public event EventHandler<int>? ArticleSelectionne;

        private readonly Controller_Articles _controller;

        public Accueil()
        {
            InitializeComponent();
            _controller = new Controller_Articles(this);
        }
    {
        public Accueil()
        {
            InitializeComponent();
        }

        private void Accueil_Load(object sender, EventArgs e)
        {
            _controller.Charger_Produit();
        }
    }
}
