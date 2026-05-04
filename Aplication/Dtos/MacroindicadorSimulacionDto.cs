using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Dtos
{
    public class MacroindicadorSimulacionDto
    {
        public int Id { get; set; }

        public int MacroindicadorId { get; set; }
        public MacroindicadorDto? Macroindicador { get; set; }

        public decimal PesoSimulacion { get; set; }
    }
}
