using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotheque_Kommit.Modele
{
    public class Abonnes
    {
        public int id_abonnes;
        private string nom;
        private string prenom;
        private string telephone;
        private string adresse;
        private DateTime date_naissance;
        private DateTime date_creation;
        public enum StatutAbonne { actif, suspendu };
        private string email;


        public int Id_abonnes
        {
            get { return id_abonnes; }
            set { id_abonnes = value; }
        }
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }
        public string Tel
        {
            get { return telephone; }
            set { telephone = value; }
        }
        public string Adresse
        {
            get { return adresse; }
            set { adresse = value; }
        }
        public DateTime Date_Naissance
        {
            get { return date_naissance; }
            set { date_naissance = value; }
        }
        public DateTime Date_Creation
        {
            get { return date_creation; }
            set { date_creation = value; }
        }
        public StatutAbonne Etat { get; set; }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
    }
}
