using PokemonAPI.Contract.Dtos.Gym;
using System.Windows;
// DÜZƏLİŞ: GymListView class-ını tapmaq üçün bu using direktivi əlavə edildi.
// Bu, GymListView pəncərəsinin PokemonAPI.WPF.UI.Views qovluğunda olduğunu fərz edir.
using PokemonAPI.WPF.UI.Views;
using PokemonAPI.WPF.UI.Views.MainMenu;

namespace PokemonAPI.WPF.UI.Views.Gym
{
    /// <summary>
    /// Interaction logic for GymInteriorView.xaml
    /// </summary>
    public partial class GymInteriorView : Window
    {   
        private readonly GymResponseDTO _currentGym;

        // Constructor seçilmiş Gym məlumatını qəbul edir
        public GymInteriorView(GymResponseDTO gym)
        {
            InitializeComponent();
            _currentGym = gym;

            // Pəncərənin məlumatlarını seçilmiş Gym-ə uyğun yeniləyirik
            GymNameTextBlock.Text = $"{_currentGym.Name} Gym";
            // Gələcəkdə LeaderId-yə görə liderin adını API-dən çəkə bilərsiniz
            // LeaderNameText   Block.Text = $"Leader: {leaderName}";
        }

        private void ChallengeButton_Click(object sender, RoutedEventArgs e)
        {
            // Növbəti addımda Battle səhifəsinə keçid burada olacaq
            MessageBox.Show($"You are challenging the leader of the {_currentGym.Name} Gym!", "Battle Start!");
            // var battleView = new BattleView(_currentGym);
            // battleView.Show();
            // this.Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Əsas Menyu pəncərəsinə geri qayıdırıq
            var mainMenuView = new MainMenuView();
            mainMenuView.Show();
            this.Close();
        }
    }
}
