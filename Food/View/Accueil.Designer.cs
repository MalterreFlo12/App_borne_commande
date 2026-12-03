namespace Food
{
    partial class Accueil
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            SuspendLayout();
            // 
            // flowArticles
            // 
            flowArticles.AutoScroll = true;
            flowArticles.Dock = DockStyle.Fill;
            flowArticles.Location = new Point(0, 0);
            flowArticles.Name = "flowArticles";
            flowArticles.Size = new Size(1131, 674);
            flowArticles.TabIndex = 0;
            // 
            // Accueil
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 674);
            Controls.Add(flowArticles);
            Name = "Accueil";
            Text = "Accueil";
            Load += Accueil_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowArticles;

        
    }
}
