using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotheque_Kommit.Modele
{
    public class Livre
    {
        public int id_livre;
        private string titre;
        private string auteur;
        private string maison_edition;
        private DateTime date_d_edition;
        private string categorie;
        private bool disponible;
        private int quantite;

        public int Id_livre
        {
            get { return id_livre; }
            set { id_livre = value; }
        }
        public string Titre
        {
            get { return titre; }
            set { titre = value; }
        }
        public string Auteur
        {
            get { return auteur; }
            set { auteur = value; }
        }
        public string Maison_edition
        {
            get { return maison_edition; }
            set { maison_edition = value; }
        }
        public DateTime Date_d_edition
        {
            get { return date_d_edition; }
            set { date_d_edition = value; }
        }
        public string Categorie
        {
            get { return categorie; }
            set { categorie = value; }
        }
        public bool Disponible
        {
            get { return disponible; }
            set { disponible = value; }
        }
        public int Quantite
        {
            get { return quantite; }
            set { quantite = value; }
        }
    }
}
