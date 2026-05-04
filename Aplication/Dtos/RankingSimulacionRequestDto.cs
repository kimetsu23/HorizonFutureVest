using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Dtos
{
    public class RankingSimulacionRequestDto
    {
        public int Anio { get; set; }
        public List<MacroindicadorSimulacionDto>? PesosSimulados { get; set; }
    }
}
