using Persistence.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Entities
{
    public class Macroindicador : BaseEntity<int>
    {

        public string NombreMacroindicador { get; set; }

        public decimal Peso { get; set; }

        public bool EsMejorMasAlto { get; set; }

        public ICollection<IndicadorPorPais> IndicadoresPorPais { get; set; }

        public ICollection<MacroindicadorSimulacion> MacroindicadoresSimulacion { get; set; }
    }
}
