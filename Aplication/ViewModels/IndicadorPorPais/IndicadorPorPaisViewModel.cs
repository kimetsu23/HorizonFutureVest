using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.IndicadorPorPais
{
    public class IndicadorPorPaisViewModel
    {
        public int Id { get; set; }

        public string? NombrePais { get; set; }

        public string? NombreMacroindicador { get; set; }

        public decimal ValorIndicador { get; set; }

        public int Anio { get; set; }
        public int PaisId { get; set; }
        public int MacroindicadorId { get; set; }
    }
}
