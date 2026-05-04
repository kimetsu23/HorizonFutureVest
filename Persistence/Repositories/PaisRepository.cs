using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Persistence.Entities;

namespace Persistence.Repositories
{
    public class PaisRepository
    {
        private readonly HorizonFutureVestAppContext _context;

        public PaisRepository(HorizonFutureVestAppContext context)
        {
            _context = context;
        }

        public async Task<Pais?> AddAsync(Pais pais)
        {
            await _context.Set<Pais>().AddAsync(pais);
            await _context.SaveChangesAsync();
            return pais;
        }

        public async Task<Pais?> UpdateAsync(int id, Pais pais)
        {
            var entry = await _context.Set<Pais>().FindAsync(id);

            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(pais);
                await _context.SaveChangesAsync();
                return entry;
            }

            return null;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<Pais>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<Pais>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Pais>> GetAllList()
        {
            return await _context.Set<Pais>().ToListAsync();
        }

        public async Task<Pais?> GetById(int id)
        {
            return await _context.Set<Pais>().FindAsync(id);
        }

        public IQueryable<Pais> GetAllQuery()
        {
            return _context.Set<Pais>().AsQueryable();
        }

    }
}
