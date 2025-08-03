using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Dtos.Trainer
{
    public  class TrainerResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        // Əlavə xüsusiyyətlər əlavə edə bilərsiniz, məsələn:
        public int BadgeCount { get; set; } // Rozet sayı
        public List<string> PokemonNames { get; set; } = new List<string>(); // Pokémon adları
    }
}
