using System;
using System.Collections.Generic;
using System.Text;

namespace Food.Models
{
    internal class Class_Article
    {
        private int id_article;
        private string nom_article;
        private float prix_article;
        private int temp_prepa;
        private string img;

        public Class_Article(int id_article, string nom_article, float prix_article, int temp_prepa, string img)
        {
            this.id_article = id_article;
            this.nom_article = nom_article;
            this.prix_article = prix_article;
            this.temp_prepa = temp_prepa;
            this.img = img;
        }

        public int getId() { return this.id_article; }
        public string getnom() { return this.nom_article; }
        public float getprix_article() { return this.prix_article; }
        public int gettemp_prepa() { return this.temp_prepa; }
        public string getimg() { return this.img; }

        public void setId(int id_article) { this.id_article = id_article; }
        public void setnom(string nom_article) { this.nom_article = nom_article; }
        public void setprix_article(float prix_article) { this.prix_article = prix_article; }
        public void settem_prepa(int temp_prepa) { this.temp_prepa = temp_prepa; }
        public void setimg(string img) { this.img = img; }
    }
}
