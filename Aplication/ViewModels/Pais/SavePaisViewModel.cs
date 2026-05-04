using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.Pais
{
    public class SavePaisViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del país")]
        public required string NombrePais { get; set; }

        [Required(ErrorMessage = "Debe ingresar el código ISO del país")]
        [MaxLength(5)]
        public required string CodigoIso { get; set; }
    }
}
