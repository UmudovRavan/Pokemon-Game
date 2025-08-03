using PokemonAPI.Contract.Dtos.Tournament;
using PokemonAPI.WPF.UI.Views.MainMenu;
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

namespace PokemonAPI.WPF.UI.Views.Tournaments
{
    /// <summary>
    /// Interaction logic for TournamentListView.xaml
    /// </summary>
    public partial class TournamentListView : Window
    {
        // Pəncərəyə ötürülən turnir məlumatını saxlamaq üçün
        private readonly TournamentResponseDTO _currentTournament;

        // Constructor, seçilmiş Tournament məlumatını qəbul edir
        public TournamentListView(TournamentResponseDTO tournament)
        {
            InitializeComponent();
            _currentTournament = tournament;

            // Pəncərənin məlumatlarını seçilmiş turnirə uyğun yeniləyirik
            TournamentNameTextBlock.Text = _currentTournament.Name;
            LocationTextBlock.Text = _currentTournament.Location;
            DateTextBlock.Text = _currentTournament.StartDate.ToString("dd MMMM yyyy");

            // Qaydalar siyahısını XAML-dakı ItemsControl-a bağlayırıq
            RulesItemsControl.ItemsSource = _currentTournament.Rules;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Gələcəkdə API-yə qeydiyyat sorğusu burada göndəriləcək
            MessageBox.Show($"You have successfully registered for the {_currentTournament.Name}!", "Registration Complete");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainMenuView = new MainMenuView();
            mainMenuView.Show();
            this.Close();
        }
    }
}
