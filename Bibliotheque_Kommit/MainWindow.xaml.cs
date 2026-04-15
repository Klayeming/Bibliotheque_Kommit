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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Bibliotheque_Kommit.View;

namespace Bibliotheque_Kommit
{

    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        AbonnesView abonnesview;
        EmpruntView empruntview;
        LivreView livreview;
        public MainWindow()
        {
            InitializeComponent();
            abonnesview = new AbonnesView();
            empruntview = new EmpruntView();
            livreview = new LivreView();
        }
        private void BtnLivres_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(livreview);
        }

        private void BtnAbonnes_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(abonnesview);
        }

        private void BtnEmprunts_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(empruntview);
        }

        private void BtnRetours_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Module Retours - En développement");
        }

        private void BtnQuitter_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
