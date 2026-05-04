using Persistence.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Entities
{
    public class IndicadorPorPais : BaseEntity<int>
    {

        public int PaisId { get; set; }
        public Pais Pais { get; set; }

        public int MacroindicadorId { get; set; }
        public Macroindicador Macroindicador { get; set; }

        public decimal ValorIndicador { get; set; }

        public int Anio { get; set; }
    }
}
