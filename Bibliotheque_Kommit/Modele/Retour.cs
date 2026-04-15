using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotheque_Kommit.Modele
{
    public class Retour
    {
        private int id_retour;
        private Emprunt emprunt;
        private DateTime date_retour_exact;
        public enum EtatLivre { BonEtat, Abime, Perdu };
        public int Id_retour
        {
            get { return id_retour; }
            set { id_retour = value; }
        }
        public Emprunt Emprunt
        {
            get { return emprunt; }
            set { emprunt = value; }
        }
        public DateTime Date_retour
        {
            get { return date_retour_exact; }
            set { date_retour_exact = value; }
        }
        public EtatLivre Etat { get; set; }
    }
}
