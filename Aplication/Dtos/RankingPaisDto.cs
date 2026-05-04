using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Dtos
{
    public class RankingPaisDto
    {
        public int PaisId { get; set; }
        public string NombrePais { get; set; }
        public int Posicion { get; set; }
        public string CodigoISO { get; set; }
        public decimal Scoring { get; set; } 
        public decimal TasaRetornoEstimada { get; set; }
    }
}
