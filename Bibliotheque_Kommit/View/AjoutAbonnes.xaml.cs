using Bibliotheque_Kommit.DAO;
using Bibliotheque_Kommit.Modele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Bibliotheque_Kommit.View
{
    /// <summary>
    /// Logique d'interaction pour AjoutAbonnes.xaml
    /// </summary>
    public partial class AjoutAbonnes : Window
    {
        // Cette propriété contiendra l'abonné créé
        public Abonnes NouvelAbonne { get; private set; }
        public int feed { get; private set; } = 0;
        public AjoutAbonnes()
        {
            InitializeComponent();
        }
        private void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            // Vérification minimale
            if (string.IsNullOrEmpty(txtNom.Text) || string.IsNullOrEmpty(txtPrenom.Text))
            {
                MessageBox.Show("Veuillez remplir au moins le nom et le prénom.");
                return;
            }
            else
            {
                var connexion = Connexion.GetConnection();
                var abonnesDao = new AbonnesDao(connexion);
                // Création de l'objet basé sur ton modèle
                NouvelAbonne = new Abonnes();
                // 2. DateTime (via DatePicker)
                if (dpDateNaissance.SelectedDate.HasValue)
                {
                    NouvelAbonne.Date_Naissance = dpDateNaissance.SelectedDate.Value;
                }
                else
                {
                    NouvelAbonne.Date_Naissance = new DateTime(2000, 1, 1); // Valeur par défaut
                }
                // 3. Enum (via ComboBox)
                string selectedContent = ((ComboBoxItem)cmbStatut.SelectedItem).Content.ToString();
                NouvelAbonne.Etat = (Abonnes.StatutAbonne)Enum.Parse(typeof(Abonnes.StatutAbonne), selectedContent);
                NouvelAbonne.Nom = txtNom.Text;
                NouvelAbonne.Prenom = txtPrenom.Text;
                NouvelAbonne.Tel = txtTel.Text;
                NouvelAbonne.Email = txtEmail.Text;
                NouvelAbonne.Adresse = txtAdresse.Text;

                feed = abonnesDao.Add(NouvelAbonne);
                this.DialogResult = true; // Ferme la fenêtre et confirme l'action
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
