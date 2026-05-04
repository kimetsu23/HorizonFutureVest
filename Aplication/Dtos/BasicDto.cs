using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Dtos
{
    public class BasicDto<TKey>
    {
        public required TKey Id { get; set; }
        public required string Name { get; set; }
    }
}
