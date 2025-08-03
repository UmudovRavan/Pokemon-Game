using PokemonAPI.Contract.Dtos.Gym;
using PokemonAPI.WPF.UI.Services;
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

namespace PokemonAPI.WPF.UI.Views.Battle
{
    /// <summary>
    /// Interaction logic for BattleView.xaml
    /// </summary>
    public partial class BattleView : Window
    {
        private readonly BattleApiService _battleApiService;
        private readonly GymResponseDTO _gym;

        // Bu ID-lər test üçündür, realda oyunçunun seçdiyi Pokémon-dan gəlməlidir
        private readonly int _trainerId = 1;
        private readonly int _trainerPokemonId = 1;

        public BattleView(GymResponseDTO gym)
        {
            InitializeComponent();
            _battleApiService = new BattleApiService();
            _gym = gym;
        }

        private async void FightButton_Click(object sender, RoutedEventArgs e)
        {
            FightButton.IsEnabled = false; // Təkrar basılmasın
            await AnimateBattle();
        }

        private async Task AnimateBattle()
        {
            try
            {
                // 1. API-yə döyüş sorğusunu göndər
                await ShowMessage($"Your Pokémon is challenging the Gym Leader!");
                var result = await _battleApiService.ExecuteGymBattleAsync(_trainerId, _trainerPokemonId, _gym.Id);

                // 2. Nəticəni animasiya ilə göstər
                await ShowMessage("The battle begins!");
                await Task.Delay(1000);

                // HP zolaqlarını animativ şəkildə azaltmaq (sadə simulyasiya)
                AnimateHpDrop(PlayerHpBar, 20);
                await ShowMessage("The opponent attacks!");
                await Task.Delay(1500);

                AnimateHpDrop(OpponentHpBar, 80);
                await ShowMessage("Your Pokémon attacks back!");
                await Task.Delay(1500);

                // 3. Son nəticəni göstər
                await ShowMessage(result.Message);
                await Task.Delay(2000);

                if (result.IsWinner)
                {
                    MessageBox.Show($"Congratulations! You have earned the {_gym.Name} Badge!", "Victory!");
                }
                else
                {
                    MessageBox.Show("You have been defeated. Train harder and try again!", "Defeat");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"A critical battle error occurred: {ex.Message}", "Error");
            }
            finally
            {
                //// Döyüşdən sonra Gym siyahısına qayıt
                //var gymListView = new Gym.GymListView();
                //gymListView.Show();
                this.Close();
            }
        }

        private async Task ShowMessage(string message)
        {
            BattleLogText.Text = string.Empty;
            foreach (char c in message)
            {
                BattleLogText.Text += c;
                await Task.Delay(50); // Hərflər arası gecikmə
            }
            await Task.Delay(1000); // Mesajdan sonrakı pauza
        }

        private void AnimateHpDrop(System.Windows.Controls.ProgressBar hpBar, double endValue)
        {
            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                To = endValue,
                Duration = TimeSpan.FromSeconds(1)
            };
            hpBar.BeginAnimation(System.Windows.Controls.ProgressBar.ValueProperty, animation);
        }
    }
}
