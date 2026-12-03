using Food.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food.View
{
    internal class Form_Ticket : Form
    {
        private const int Largeur = 36;   // largeur du ticket en caractères

        public Form_Ticket(Class_Ticket ticket)
        {
            Text = $"Ticket n°{ticket.Id}";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 520);

            var lblNumero = new Label
            {
                Dock = DockStyle.Top,
                Height = 55,
                Text = $"TICKET N° {ticket.Id}",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblDate = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Text = ticket.DateCommande.ToString("dd/MM/yyyy HH:mm"),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var txtContenu = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Consolas", 10),
                Text = ConstruireTexte(ticket)
            };

            var btnFermer = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                Text = "Fermer",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };

            // Fill en premier : les contrôles Dock sont placés du dernier ajouté au premier
            Controls.Add(txtContenu);
            Controls.Add(btnFermer);
            Controls.Add(lblDate);
            Controls.Add(lblNumero);

            AcceptButton = btnFermer;
        }

        private static string ConstruireTexte(Class_Ticket ticket)
        {
            var sb = new StringBuilder();
            string trait = new string('-', Largeur);

            sb.AppendLine(trait);
            foreach (var l in ticket.Lignes)
            {
                string libelle = $"{l.Quantite} x {l.Article.getnom()}";
                if (libelle.Length > 24) libelle = libelle.Substring(0, 24);

                sb.AppendLine(libelle.PadRight(24) + l.SousTotal.ToString("C2").PadLeft(Largeur - 24));
            }
            sb.AppendLine(trait);
            sb.AppendLine("TOTAL".PadRight(24) + ticket.Total.ToString("C2").PadLeft(Largeur - 24));
            sb.AppendLine(trait);
            sb.AppendLine();
            sb.AppendLine("Merci de votre commande !");

            return sb.ToString();
        }
    }
}
