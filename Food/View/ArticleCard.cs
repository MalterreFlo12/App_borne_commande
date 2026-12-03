using Food.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Text;

namespace Food.View
{
    internal class ArticleCard : UserControl
    {
        private readonly PictureBox _picture;
        private readonly Label _lblNom;
        private readonly Label _lblPrix;
        private readonly Label _lblTemps;

        public int ArticleId { get; private set; }

        public event EventHandler<int>? CarteCliquee;

        public ArticleCard()
        {
            Size = new Size(180, 230);
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = Color.White;
            Margin = new Padding(10);
            Cursor = Cursors.Hand;

            _picture = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 100,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            _lblNom = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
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

            // Avec Dock, le dernier contrôle ajouté est positionné en premier :
            // _picture sera donc tout en haut, puis le nom, le prix, le temps
            Controls.Add(_lblTemps);
            Controls.Add(_lblPrix);
            Controls.Add(_lblNom);
            Controls.Add(_picture);

            foreach (Control c in new Control[] { this, _picture, _lblNom, _lblPrix, _lblTemps })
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
            _lblPrix.Text = a.getprix_article().ToString("C2");
            _lblTemps.Text = $"Préparation : {a.gettemp_prepa()} min";

            ChargerImage(a.getimg());
        }

        private void ChargerImage(string cheminRelatif)
        {
            _picture.Image?.Dispose();
            _picture.Image = null;

            if (string.IsNullOrWhiteSpace(cheminRelatif)) return;

            // Chemin complet = dossier de l'exécutable + chemin stocké en base
            string cheminComplet = Path.Combine(AppContext.BaseDirectory, cheminRelatif);
            if (!File.Exists(cheminComplet)) return;

            // On copie en mémoire pour ne pas verrouiller le fichier sur le disque
            using (var fs = new FileStream(cheminComplet, FileMode.Open, FileAccess.Read))
            using (var img = Image.FromStream(fs))
            {
                _picture.Image = new Bitmap(img);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _picture.Image?.Dispose();
            base.Dispose(disposing);
        }
    }
}
