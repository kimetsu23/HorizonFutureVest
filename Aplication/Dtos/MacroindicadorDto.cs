using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Dtos
{
    public class MacroindicadorDto : BasicDto<int>
    {
        public decimal Peso { get; set; }
        public bool EsMejorMasAlto { get; set; }
    }
}
