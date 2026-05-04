using Aplication.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.Simulacion
{
    public class SaveMacroindicadorSimulacionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un macroindicador")]
        [Display(Name = "Macroindicador")]
        public int MacroindicadorId { get; set; }

        public string? NombreMacroindicador { get; set; }

        [Required(ErrorMessage = "El peso es requerido")]
        [Range(0.01, 1, ErrorMessage = "El peso debe estar entre 0.01 y 1")]
        [Display(Name = "Peso para Simulación")]
        public decimal PesoSimulacion { get; set; }

        public List<MacroindicadorDto> MacroindicadoresDisponibles { get; set; } = new();
        public decimal PesoRestante { get; set; }
    }
}
