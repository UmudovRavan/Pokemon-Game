using PokemonAPI.WPF.UI.Views.Category;
using PokemonAPI.WPF.UI.Views.Trainer;
using System.Windows;

namespace PokemonAPI.WPF.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Yeni metod: Start düyməsi üçün
        private void OnStartGameClicked(object sender, RoutedEventArgs e)
        {
            // Yeni Trainer qeydiyyat pəncərəsini yaradırıq
            var trainerRegistrationView = new TrainerRegistrationView();

            // Yeni pəncərəni göstəririk
            trainerRegistrationView.Show();

            // Mövcud MainWindow pəncərəsini bağlayırıq
            this.Close();
        }

        /// <summary>
        /// "Quit Game" düyməsinə klik olunduqda proqramı bağlayır.
        /// </summary>
        private void OnQuitGameClicked(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
