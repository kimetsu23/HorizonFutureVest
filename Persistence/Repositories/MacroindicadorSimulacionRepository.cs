using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Persistence.Entities;

namespace Persistence.Repositories
{
    public class MacroindicadorSimulacionRepository
    {
        private readonly HorizonFutureVestAppContext _context;

        public MacroindicadorSimulacionRepository(HorizonFutureVestAppContext context)
        {
            _context = context;
        }

        public async Task<MacroindicadorSimulacion?> AddAsync(MacroindicadorSimulacion simulacion)
        {
            await _context.Set<MacroindicadorSimulacion>().AddAsync(simulacion);
            await _context.SaveChangesAsync();
            return simulacion;
        }

        public async Task<MacroindicadorSimulacion?> UpdateAsync(int id, MacroindicadorSimulacion simulacion)
        {
            var entry = await _context.Set<MacroindicadorSimulacion>().FindAsync(id);

            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(simulacion);
                await _context.SaveChangesAsync();
                return entry;
            }

            return null;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<MacroindicadorSimulacion>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<MacroindicadorSimulacion>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<MacroindicadorSimulacion>> GetAllList()
        {
            return await _context.Set<MacroindicadorSimulacion>()
                                 .Include(x => x.Macroindicador)
                                 .ToListAsync();
        }

        public async Task<MacroindicadorSimulacion?> GetById(int id)
        {
            return await _context.Set<MacroindicadorSimulacion>()
                                 .Include(x => x.Macroindicador)
                                 .FirstOrDefaultAsync(x => x.Id == id);
        }

        public IQueryable<MacroindicadorSimulacion> GetAllQuery()
        {
            return _context.Set<MacroindicadorSimulacion>()
                           .Include(x => x.Macroindicador)
                           .AsQueryable();
        }
    }
}
