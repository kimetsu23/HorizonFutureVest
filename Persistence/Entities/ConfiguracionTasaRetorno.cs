using Persistence.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Entities
{
    public class ConfiguracionTasaRetorno : BaseEntity<int>
    {

        public decimal TasaMinimaRetorno { get; set; }

        public decimal TasaMaximaRetorno { get; set; }
    }
}
