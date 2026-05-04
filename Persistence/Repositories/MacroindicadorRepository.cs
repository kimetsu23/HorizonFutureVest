using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Persistence.Entities;

namespace Persistence.Repositories
{
    public class MacroindicadorRepository
    {
        private readonly HorizonFutureVestAppContext _context;

        public MacroindicadorRepository(HorizonFutureVestAppContext context)
        {
            _context = context;
        }

        public async Task<Macroindicador?> AddAsync(Macroindicador macroindicador)
        {
            await _context.Set<Macroindicador>().AddAsync(macroindicador);
            await _context.SaveChangesAsync();
            return macroindicador;
        }

        public async Task<Macroindicador?> UpdateAsync(int id, Macroindicador macroindicador)
        {
            var entry = await _context.Set<Macroindicador>().FindAsync(id);

            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(macroindicador);
                await _context.SaveChangesAsync();
                return entry;
            }

            return null;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<Macroindicador>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<Macroindicador>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Macroindicador>> GetAllList()
        {
            return await _context.Set<Macroindicador>().ToListAsync();
        }

        public async Task<Macroindicador?> GetById(int id)
        {
            return await _context.Set<Macroindicador>().FindAsync(id);
        }

        public IQueryable<Macroindicador> GetAllQuery()
        {
            return _context.Set<Macroindicador>().AsQueryable();
        }
    }
}
