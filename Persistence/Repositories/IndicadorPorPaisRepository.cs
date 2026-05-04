using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Persistence.Entities;

namespace Persistence.Repositories
{
    public class IndicadorPorPaisRepository
    {
        private readonly HorizonFutureVestAppContext _context;

        public IndicadorPorPaisRepository(HorizonFutureVestAppContext context)
        {
            _context = context;
        }

        public async Task<IndicadorPorPais?> AddAsync(IndicadorPorPais indicador)
        {
            await _context.Set<IndicadorPorPais>().AddAsync(indicador);
            await _context.SaveChangesAsync();
            return indicador;
        }

        public async Task<IndicadorPorPais?> UpdateAsync(int id, IndicadorPorPais indicador)
        {
            var entry = await _context.Set<IndicadorPorPais>().FindAsync(id);

            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(indicador);
                await _context.SaveChangesAsync();
                return entry;
            }

            return null;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<IndicadorPorPais>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<IndicadorPorPais>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<IndicadorPorPais>> GetAllList()
        {
            return await _context.Set<IndicadorPorPais>()
                                 .Include(x => x.Pais)
                                 .Include(x => x.Macroindicador)
                                 .ToListAsync();
        }

        public async Task<IndicadorPorPais?> GetById(int id)
        {
            return await _context.Set<IndicadorPorPais>()
                                 .Include(x => x.Pais)
                                 .Include(x => x.Macroindicador)
                                 .FirstOrDefaultAsync(x => x.Id == id);
        }

        public IQueryable<IndicadorPorPais> GetAllQuery()
        {
            return _context.Set<IndicadorPorPais>()
                           .Include(x => x.Pais)
                           .Include(x => x.Macroindicador)
                           .AsQueryable();
        }
    }
}
