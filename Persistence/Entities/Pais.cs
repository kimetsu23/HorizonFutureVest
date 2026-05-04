

using Persistence.Common;

namespace Persistence.Entities
{
    public class Pais : BaseEntity<int>
    {

        public string NombrePais { get; set; }

        public string CodigoIso { get; set; }

        public ICollection<IndicadorPorPais> IndicadoresPorPais { get; set; }
    }
}
