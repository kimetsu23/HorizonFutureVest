using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Dtos
{
    public class IndicadorPorPaisDto
    {
        public int Id { get; set; }

        public int PaisId { get; set; }
        public PaisDto? Pais { get; set; }

        public int MacroindicadorId { get; set; }
        public MacroindicadorDto? Macroindicador { get; set; }

        public decimal ValorIndicador { get; set; }
        public int Anio { get; set; }
        public string NombreMacroindicador { get; set; }
        public string NombrePais { get; set; }
    }
}
