using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class ConfiguracionTasaRetornoRepository
    {
        private readonly HorizonFutureVestAppContext _context;

        public ConfiguracionTasaRetornoRepository(HorizonFutureVestAppContext context)
        {
            _context = context;
        }

        public async Task< ConfiguracionTasaRetorno?> AddAsync(ConfiguracionTasaRetorno configuracion)
        {
            await _context.Set<ConfiguracionTasaRetorno>().AddAsync(configuracion);
            await _context.SaveChangesAsync();
            return configuracion;
        }

        public async Task<ConfiguracionTasaRetorno?> UpdateAsync(int id, ConfiguracionTasaRetorno configuracion)
        {
            var entry = await _context.Set<ConfiguracionTasaRetorno>().FindAsync(id);

            if (entry == null)
            {
                _context.Entry(entry).CurrentValues.SetValues(configuracion);
                await _context.SaveChangesAsync();
                return entry;
            }

            return null;
        }

        public async Task<ConfiguracionTasaRetorno?> GetFirstAsync()
        {
            return await _context.Set<ConfiguracionTasaRetorno>().FirstOrDefaultAsync();
        }

    }
}
