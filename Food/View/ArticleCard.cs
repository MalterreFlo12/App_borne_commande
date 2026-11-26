using Food.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Text;

namespace Food.View
{
    internal class ArticleCard
    {
        private readonly Label _lblNom;
        private readonly Label _lblPrix;
        private readonly Label _lblTemps;

        public int ArticleId { get; private set; }

        public event EventHandler<int>? CarteCliquee;

        public ArticleCard()
        {
            Size = new Size(180, 140);
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = Color.White;
            Margin = new Padding(10);
            Cursor = Cursors.Hand;

            _lblNom = new Label
            {
                Dock = DockStyle.Top,
                Height = 50,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _lblPrix = new Label
            {
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _lblTemps = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Avec Dock, le dernier contrôle ajouté est positionné en premier
            Controls.Add(_lblTemps);
            Controls.Add(_lblPrix);
            Controls.Add(_lblNom);

            // Clic et survol sur la carte ET sur ses labels enfants
            foreach (Control c in new Control[] { this, _lblNom, _lblPrix, _lblTemps })
            {
                c.Click += (s, e) => CarteCliquee?.Invoke(this, ArticleId);
                c.MouseEnter += (s, e) => BackColor = Color.WhiteSmoke;
                c.MouseLeave += (s, e) => BackColor = Color.White;
            }
        }

        public void SetArticle(Class_Article a)
        {
            ArticleId = a.getId();
            _lblNom.Text = a.getnom();
            _lblPrix.Text = a.getprix_article().ToString("C2");   // ex : 8,50 €
            _lblTemps.Text = $"Préparation : {a.gettemp_prepa()} min";
        }
    }
}
