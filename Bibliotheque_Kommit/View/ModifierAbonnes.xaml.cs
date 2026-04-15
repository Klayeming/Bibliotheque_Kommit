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
    /// Logique d'interaction pour ModifierAbonnes.xaml
    /// </summary>
    public partial class ModifierAbonnes : Window
    {
        // Cette propriété contiendra l'abonné créé
        public Abonnes AbonneAModifier { get; private set; }
        public int feed { get; private set; } = 0;
        public ModifierAbonnes(Abonnes abonne)
        {
            InitializeComponent();
            this.AbonneAModifier = abonne;

            // Pré-remplissage des champs avec les données actuelles
            txtNom.Text = abonne.Nom;
            txtPrenom.Text = abonne.Prenom;
            dpDateNaissance.SelectedDate = abonne.Date_Naissance;
            txtTel.Text = abonne.Tel;
            txtEmail.Text = abonne.Email;
            txtAdresse.Text = abonne.Adresse;

        }
        private void btnMettreAJour_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // On met à jour l'objet avec les nouvelles saisies
                var connexion = Connexion.GetConnection();
                var abonnesDao = new AbonnesDao(connexion);
                // Création de l'objet basé sur ton modèle
                // 2. DateTime (via DatePicker)
                if (dpDateNaissance.SelectedDate.HasValue)
                {
                    AbonneAModifier.Date_Naissance = dpDateNaissance.SelectedDate.Value;
                }
                else
                {
                    AbonneAModifier.Date_Naissance = new DateTime(2000, 1, 1); // Valeur par défaut
                }
                string selectedContent = ((ComboBoxItem)cmbStatut.SelectedItem).Content.ToString();
                AbonneAModifier.Etat = (Abonnes.StatutAbonne)Enum.Parse(typeof(Abonnes.StatutAbonne), selectedContent);
                // 2. Mise à jour des textes (Ne pas oublier sinon rien ne change !)
                AbonneAModifier.Nom = txtNom.Text.Trim();
                AbonneAModifier.Prenom = txtPrenom.Text.Trim();
                AbonneAModifier.Tel = txtTel.Text.Trim();
                AbonneAModifier.Email = txtEmail.Text.Trim();
                AbonneAModifier.Adresse = txtAdresse.Text.Trim();
                try
                {
                    feed = abonnesDao.Update(AbonneAModifier);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la mise à jour : " + ex.Message);
                }
                if (feed > 0)
                {
                    this.DialogResult = true; // Ferme et valide
                }
                else
                {
                    MessageBox.Show("La base de données n'a pas enregistré la modification. Vérifiez l'ID.");
                }
            }
        
            catch (Exception ex)
            {
                MessageBox.Show("Erreur dans le formulaire : " + ex.Message);
            }
        }
        private void btnAnnuler_Click(object sender, RoutedEventArgs e) => this.DialogResult = false;
    }
}
