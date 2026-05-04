using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.ViewModels.Macroindicador
{
    public class MacroindicadorViewModel : BasicViewModel<int>
    {
        public decimal Peso { get; set; }
        public bool EsMejorMasAlto { get; set; }
    }
}
