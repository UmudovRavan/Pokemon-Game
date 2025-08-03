using PokemonAPI.WPF.UI.Dtos.Category;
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

namespace PokemonAPI.WPF.UI.Views.Category
{
    public partial class CategoryView : Window
    {
        private readonly CategoryApiService _categoryApiService = new();
        public CategoryView()
        {
            InitializeComponent();
            _categoryApiService = new CategoryApiService();
        }
        private async void SubmitButton_Click(object sender,RoutedEventArgs e)
        {
            string name = NameTextBox.Text;
            string description = DescriptionTextBox.Text;
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            var categoryDto = new CategoryRequestDTO
            {
                Name = name,
                Description = description
            };
            var response = await _categoryApiService.CreateAsync(categoryDto);
            MessageBox.Show($"Category '{response.Name}' created successfully!", "Success");
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
        }
    }
}
