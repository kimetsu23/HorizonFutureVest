using Aplication.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.Simulacion
{
    public class SimulacionViewModel
    {
        public List<MacroindicadorSimulacionDto> MacroindicadoresSimulacion { get; set; } = new();

        public decimal SumaPesos { get; set; }
        public bool PuedoAgregar { get; set; }
        public List<int> AniosDisponibles { get; set; }
        public int Anio { get; set; }
        public bool Exito { get; set; }
        public string? Mensaje { get; set; }
        public List<RankingPaisDto>? Ranking { get; set; }
    }
}
