using PokemonAPI.Contract.Dtos.Gym;
using PokemonAPI.WPF.UI.Services;
using PokemonAPI.WPF.UI.Views.Gym;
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

namespace PokemonAPI.WPF.UI.Views.MainMenu
{
    /// <summary>
    /// Interaction logic for MainMenuView.xaml
    /// </summary>
    public partial class MainMenuView : Window
    {
        public MainMenuView()
        {
            InitializeComponent();
        }

        private async void GymTournamentButton_Click(object sender, RoutedEventArgs e)
        {
            var gymService = new GymApiService();
            var gym = await gymService.GetGymByIdAsync(1); // ID hardcoded misal üçün

            if (gym == null)
            {
                MessageBox.Show("Gym məlumatları yüklənə bilmədi.");
                return;
            }

            var gymInteriorView = new GymInteriorView(gym);
            gymInteriorView.Show();
        }


        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

      
    }
}
