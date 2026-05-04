using Persistence.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Entities
{
    public class MacroindicadorSimulacion : BaseEntity<int>
    {

        public int MacroindicadorId { get; set; }
        public Macroindicador Macroindicador { get; set; }

        public decimal PesoSimulacion { get; set; }
    }
}
