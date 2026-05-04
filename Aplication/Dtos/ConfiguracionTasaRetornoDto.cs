using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Dtos
{
    public class ConfiguracionTasaRetornoDto
    {
        public int Id { get; set; }
        public decimal TasaMinimaRetorno { get; set; }
        public decimal TasaMaximaRetorno { get; set; }
    }
}
