using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotheque_Kommit.Modele
{
    public class Emprunt
    {
        private int id_emprunt;
        private Abonnes abonnes;
        private Livre livre;
        private DateTime date_emprunt;
        private DateTime date_retour;
        public enum StatutEmprunt
        {
            EnCours,
            Terminé,
            EnRetard
        }

        public int Id_emprunt
        {
            get { return id_emprunt; }
            set { id_emprunt = value; }
        }
        public Abonnes Abonnes
        {
            get { return abonnes; }
            set { abonnes = value; }
        }
        public Livre Livre
        {
            get { return livre; }
            set { livre = value; }
        }
        public DateTime Date_emprunt
        {
            get { return date_emprunt; }
            set { date_emprunt = value; }
        }
        public DateTime Date_retour
        {
            get { return date_retour; }
            set { date_retour = value; }
        }
        public StatutEmprunt Statut
        {
            get
            {
                if (DateTime.Now < date_retour)
                {
                    return StatutEmprunt.EnCours;
                }
                else if (DateTime.Now > date_retour)
                {
                    return StatutEmprunt.EnRetard;
                }
                else
                {
                    return StatutEmprunt.Terminé;
                }
            }
        }

    }
}
