using PokemonAPI.WPF.UI.Services;
using PokemonAPI.WPF.UI.Views.Game;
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

namespace PokemonAPI.WPF.UI.Views.Trainer
{
    /// <summary>
    /// Interaction logic for TrainerRegistrationView.xaml
    /// </summary>
    public partial class TrainerRegistrationView : Window
    {
        private readonly TrainerApiService _trainerApiService;

        public TrainerRegistrationView()
        {
            InitializeComponent();
            _trainerApiService = new TrainerApiService();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. İstifadəçi daxiletmələrini yoxla
            var trainerName = NameTextBox.Text;
            if (string.IsNullOrWhiteSpace(trainerName))
            {
                MessageBox.Show("Please enter your name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string starterType = "";
            if (FireRadioButton.IsChecked == true)
                starterType = "Fire";
            else if (WaterRadioButton.IsChecked == true)
                starterType = "Water";
            else if (GrassRadioButton.IsChecked == true)
                starterType = "Grass";

            if (string.IsNullOrEmpty(starterType))
            {
                MessageBox.Show("Please choose a starter Pokémon.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Düyməni deaktiv et
            RegisterButton.IsEnabled = false;

            try
            {
                // 2. API-yə sorğu göndər
                var newTrainer = await _trainerApiService.RegisterTrainerAsync(trainerName, starterType);

                // 3. Uğurlu qeydiyyatı idarə et
                MessageBox.Show($"Welcome, {newTrainer.Name}! You have successfully started your journey.", "Registration Successful!", MessageBoxButton.OK, MessageBoxImage.Information);

                // 4. Main Menu pəncərəsinə keçid et
                var mainMenuView = new MainMenuView();
                mainMenuView.Show();

                // Mövcud qeydiyyat pəncərəsini bağla
                this.Close();
            }
            catch (Exception ex)
            {
                // API sorğusu zamanı baş verən xətaları idarə et
                MessageBox.Show($"An error occurred: {ex.Message}\n\nPlease make sure your API is running.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Əməliyyat uğurlu və ya uğursuz olmasından asılı olmayaraq düyməni yenidən aktiv et
                RegisterButton.IsEnabled = true;
            }
        }
    }
}