using Aplication.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.Simulacion
{
    public class HomeViewModel
    {
        public int Anio { get; set; }
        public bool Exito { get; set; }
        public string? Mensaje { get; set; }
        public List<RankingPaisDto>? Ranking { get; set; }
    }
}
