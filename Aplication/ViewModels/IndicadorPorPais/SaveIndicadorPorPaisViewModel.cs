using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.IndicadorPorPais
{
    public class SaveIndicadorPorPaisViewModel
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un país")]
        public int PaisId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un macroindicador")]
        public int MacroindicadorId { get; set; }

        [Required(ErrorMessage = "Debe ingresar el valor del indicador")]
        public decimal ValorIndicador { get; set; }

        [Required(ErrorMessage = "Debe ingresar el año")]
        public int Anio { get; set; }

        public List<SelectListItem>? Paises { get; set; }
        public List<SelectListItem>? Macroindicadores { get; set; }
    }
}
