using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.TasaRetorno
{
    public class SaveConfiguracionTasaRetornoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe ingresar la tasa mínima")]
        public decimal TasaMinimaRetorno { get; set; }

        [Required(ErrorMessage = "Debe ingresar la tasa máxima")]
        public decimal TasaMaximaRetorno { get; set; }
    }
}
