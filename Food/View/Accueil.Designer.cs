namespace Food
{
    partial class Accueil
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            flowArticles = new FlowLayoutPanel();
            panelPanier = new Panel();
            lvPanier = new ListView();
            colNom = new ColumnHeader();
            colQte = new ColumnHeader();
            colPrix = new ColumnHeader();
            lblTotal = new Label();
            panelBoutons = new Panel();
            btnCommander = new Button();
            btnRetirer = new Button();
            btnVider = new Button();
            lblTitre = new Label();
            panelPanier.SuspendLayout();
            panelBoutons.SuspendLayout();
            SuspendLayout();
            // 
            // flowArticles
            // 
            flowArticles.AutoScroll = true;
            flowArticles.Dock = DockStyle.Fill;
            flowArticles.Name = "flowArticles";
            flowArticles.TabIndex = 0;
            // 
            // panelPanier
            // 
            panelPanier.Controls.Add(lvPanier);
            panelPanier.Controls.Add(lblTotal);
            panelPanier.Controls.Add(panelBoutons);
            panelPanier.Controls.Add(lblTitre);
            panelPanier.Dock = DockStyle.Right;
            panelPanier.Name = "panelPanier";
            panelPanier.Size = new Size(340, 674);
            panelPanier.TabIndex = 1;
            // 
            // lblTitre
            // 
            lblTitre.Dock = DockStyle.Top;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Height = 45;
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "Mon panier";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lvPanier
            // 
            lvPanier.Columns.AddRange(new ColumnHeader[] { colNom, colQte, colPrix });
            lvPanier.Dock = DockStyle.Fill;
            lvPanier.FullRowSelect = true;
            lvPanier.HideSelection = false;
            lvPanier.MultiSelect = false;
            lvPanier.Name = "lvPanier";
            lvPanier.TabIndex = 0;
            //          lvPanier.View = View.Details;
            // 
            // colNom
            // 
            colNom.Text = "Article";
            colNom.Width = 150;
            // 
            // colQte
            // 
            colQte.Text = "Qté";
            colQte.Width = 50;
            // 
            // colPrix
            // 
            colPrix.Text = "Prix";
            colPrix.Width = 90;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Bottom;
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.Height = 50;
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Total : 0,00 €";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelBoutons
            // 
            panelBoutons.Controls.Add(btnVider);
            panelBoutons.Controls.Add(btnRetirer);
            panelBoutons.Controls.Add(btnCommander);
            panelBoutons.Dock = DockStyle.Bottom;
            panelBoutons.Name = "panelBoutons";
            panelBoutons.Size = new Size(340, 150);
            // 
            // btnCommander
            // 
            btnCommander.BackColor = Color.SeaGreen;
            btnCommander.Dock = DockStyle.Top;
            btnCommander.FlatStyle = FlatStyle.Flat;
            btnCommander.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnCommander.ForeColor = Color.White;
            btnCommander.Height = 60;
            btnCommander.Name = "btnCommander";
            btnCommander.Text = "Commander";
            btnCommander.UseVisualStyleBackColor = false;
            btnCommander.Click += btnCommander_Click;
            // 
            // btnRetirer
            // 
            btnRetirer.Dock = DockStyle.Top;
            btnRetirer.Height = 45;
            btnRetirer.Name = "btnRetirer";
            btnRetirer.Text = "Retirer un";
            btnRetirer.Click += btnRetirer_Click;
            // 
            // btnVider
            // 
            btnVider.Dock = DockStyle.Top;
            btnVider.Height = 45;
            btnVider.Name = "btnVider";
            btnVider.Text = "Vider le panier";
            btnVider.Click += btnVider_Click;
            // 
            // Accueil
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 674);
            Controls.Add(flowArticles);
            Controls.Add(panelPanier);
            Name = "Accueil";
            Text = "Accueil";
            Load += Accueil_Load;
            panelPanier.ResumeLayout(false);
            panelBoutons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowArticles;
        private Panel panelPanier;
        private ListView lvPanier;
        private ColumnHeader colNom;
        private ColumnHeader colQte;
        private ColumnHeader colPrix;
        private Label lblTotal;
        private Panel panelBoutons;
        private Button btnCommander;
        private Button btnRetirer;
        private Button btnVider;
        private Label lblTitre;
    }
}
