using Bibliotheque_Kommit.DAO;
using Bibliotheque_Kommit.Modele;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bibliotheque_Kommit.View
{
    public partial class AbonnesView : UserControl
    {

        // On utilise ObservableCollection pour que la ListView se mette à jour 
        // automatiquement lors de l'ajout ou de la suppression
        public ObservableCollection<Abonnes> ListeAbonnes { get; set; }
        public AbonnesView()
        {
            InitializeComponent();
            // 1. Initialisation de la liste
            ListeAbonnes = new ObservableCollection<Abonnes>();

            // 2. Liaison de la source de données à la ListView
            listViewAbonnes.ItemsSource = ListeAbonnes;

            // On s'abonne à l'événement Loaded : le code s'exécutera 
            // dès que l'interface est prête et affichée.
            //this.Loaded += AbonnesView_Loaded;

        }

        /*private async void AbonnesView_Loaded(object sender, RoutedEventArgs e)
        {
            await ChargerDonneesDepuisBase();
        }*/

        /*private async Task ChargerDonneesDepuisBase()
        {
            try
            {
                // 1. On récupère les données sur un fil d'exécution séparé (Background Thread)
                // pour ne pas figer l'écran de ton application KOMA
                var donnees = await Task.Run(() =>
                {
                    using (var connexion = Connexion.GetConnection())
                    {
                        var abonnesDao = new AbonnesDao(connexion);
                        return abonnesDao.GetAll();
                    }
                });

                // 2. On vide la liste actuelle
                ListeAbonnes.Clear();

                // 3. On remplit la liste avec les nouvelles données
                foreach (var item in donnees)
                {
                    ListeAbonnes.Add(item);
                }
            }
            catch (Exception ex)
            {
                // Si la base de données est éteinte ou le mot de passe faux,
                // l'application ne plantera pas, elle affichera ce message.
                MessageBox.Show("Erreur de connexion à la base de données : " + ex.Message,
                                "Erreur Système", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }*/


        // --- GESTION DES ÉVÉNEMENTS ---
        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            // Ici, vous ouvrirez votre formulaire d'ajout
            // 1. Créer l'instance de la petite fenêtre
            AjoutAbonnes fenetreAjout = new AjoutAbonnes();
            // 2. L'afficher en mode "Dialogue" (bloque la fenêtre derrière)
            if (fenetreAjout.ShowDialog() == true)
            {
                // 3. Si l'utilisateur a cliqué sur Enregistrer, on récupère l'objet
                int a = fenetreAjout.feed;

                if (a == 1)
                {
                    var b = fenetreAjout.NouvelAbonne;
                    ListeAbonnes.Add(b);
                    MessageBox.Show("Abonné enregistré avec succès");
                }
                else
                {
                    MessageBox.Show("Enregistrement Echoué");
                }
            }
        }
        private void btnRechercher_Click(object sender, RoutedEventArgs e)
        {
            if (listViewAbonnes.SelectedItem is Abonnes abonneSelectionne)
            {
                MessageBox.Show($"Détails de l'abonné : {abonneSelectionne.Nom}");
                // Ici, vous ouvrirez votre formulaire de détails
            }
            else
            {
                MessageBox.Show("Veuillez séléctionner un abonné dans la liste.");
            }
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            // 1. Vérifier si un abonné est sélectionné dans la ListView
            if (listViewAbonnes.SelectedItem is Abonnes selection)
            {
                // On crée un NOUVEL objet avec les mêmes valeurs (clonage manuel)
                // Pour éviter de modifier l'original avant d'avoir cliqué sur "Enregistrer"
                Abonnes copieAbonne = new Abonnes
                {
                    Id_abonnes = selection.Id_abonnes,
                    Nom = selection.Nom,
                    Prenom = selection.Prenom,
                    Tel = selection.Tel,
                    Email = selection.Email,
                    Adresse = selection.Adresse,
                    Date_Naissance = selection.Date_Naissance,
                    Etat = selection.Etat
                };
                // 2. Ouvrir la fenêtre en lui passant l'abonné choisi
                ModifierAbonnes win = new ModifierAbonnes(copieAbonne);

                if (win.ShowDialog() == true)
                {
                    if (win.feed > 0)
                    {
                        selection.Nom = copieAbonne.Nom;
                        selection.Prenom = copieAbonne.Prenom;
                        selection.Tel = copieAbonne.Tel;
                        selection.Email = copieAbonne.Email;
                        selection.Adresse = copieAbonne.Adresse;
                        selection.Date_Naissance = copieAbonne.Date_Naissance;
                        selection.Etat = copieAbonne.Etat;
                        // On rafraîchit l'affichage de la liste
                        listViewAbonnes.Items.Refresh();
                        listViewAbonnes.SelectedItem = null; // Vide la sélection pour éviter les mélanges
                        MessageBox.Show("Abonné modifié avec succès !");

                    }
                    else
                    {
                        MessageBox.Show($"Modification Echouée ");
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez séléctionner un abonné dans la liste pour le modifier.");
            }
        }

        private void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (listViewAbonnes.SelectedItem is Abonnes abonneSelectionne)
            {
                var resultat = MessageBox.Show($"Voulez-vous vraiment supprimer {abonneSelectionne.Nom} ?",
                                             "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (resultat == MessageBoxResult.Yes)
                {
                        var connexion = Connexion.GetConnection();
                        var abonnesDao = new AbonnesDao(connexion);
                        int feed = abonnesDao.Delete(abonneSelectionne);
                    if (feed > 0)
                    {
                        MessageBox.Show("Abonné supprimé avec succès !");
                        listViewAbonnes.Items.Refresh();
                    }
                    else
                    {
                        MessageBox.Show("Suppression Echouée");
                    }
                }
            }
            else
            {
                MessageBox.Show("Sélectionnez d'abord un abonné.");
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            // Vide la sélection ou ferme la vue
            listViewAbonnes.SelectedItem = null;

            // 2. On vide le champ de recherche
            txtRecherche.Text = "";

            // 3. Optionnel : On recharge la liste initiale pour être sûr de repartir à zéro
            //await ChargerDonneesDepuisBase();
        }
    }
}
