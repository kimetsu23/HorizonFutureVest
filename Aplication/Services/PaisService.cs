using Aplication.Dtos;
using Persistence.Contexts;
using Persistence.Entities;
using Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Services
{
    public class PaisService
    {
        private readonly PaisRepository _paisRepository;

        public PaisService(HorizonFutureVestAppContext context)
        {
            _paisRepository = new PaisRepository(context);
        }

        public async Task<bool> AddAsync(PaisDto dto)
        {
            try
            {
                Pais entity = new()
                {
                    Id = 0,
                    NombrePais = dto.NombrePais,
                    CodigoIso = dto.CodigoIso
                };

                return await _paisRepository.AddAsync(entity) != null;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(PaisDto dto)
        {
            try
            {
                Pais entity = new()
                {
                    Id = dto.Id,
                    NombrePais = dto.NombrePais,
                    CodigoIso = dto.CodigoIso
                };

                return await _paisRepository.UpdateAsync(entity.Id, entity) != null;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await _paisRepository.DeleteAsync(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<PaisDto>> GetAll()
        {
            var list = await _paisRepository.GetAllList();

            return list.Select(p => new PaisDto
            {
                Id = p.Id,
                NombrePais = p.NombrePais,
                CodigoIso = p.CodigoIso
            }).ToList();
        }

        public async Task<PaisDto?> GetById(int id)
        {
            var entity = await _paisRepository.GetById(id);
            if (entity == null) return null;

            return new PaisDto
            {
                Id = entity.Id,
                NombrePais = entity.NombrePais,
                CodigoIso = entity.CodigoIso
            };
        }
    }
}
