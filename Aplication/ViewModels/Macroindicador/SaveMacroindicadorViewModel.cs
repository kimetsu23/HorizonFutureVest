using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.Macroindicador
{
    public class SaveMacroindicadorViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del macroindicador")]
        public required string NombreMacroindicador { get; set; }

        [Required(ErrorMessage = "Debe ingresar el peso del macroindicador")]
        [Range(0, 1, ErrorMessage = "El peso debe estar entre 0 y 1")]
        public decimal Peso { get; set; }

        [Required(ErrorMessage = "Debe indicar si es mejor más alto")]
        public bool EsMejorMasAlto { get; set; }
    }
}
