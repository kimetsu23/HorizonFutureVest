using Aplication.Dtos;
using Microsoft.EntityFrameworkCore;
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
    public class MacroindicadorService
    {
        private readonly MacroindicadorRepository _repository;

        public MacroindicadorService(HorizonFutureVestAppContext context)
        {
            _repository = new MacroindicadorRepository(context);
        }

        private async Task<decimal> ObtenerSumaPesosAsync(int? excludeId = null)
        {
            var query = _repository.GetAllQuery();

            if (excludeId.HasValue)
                query = query.Where(m => m.Id != excludeId);

            return await query.SumAsync(m => m.Peso);
        }

        public async Task<bool> AddAsync(MacroindicadorDto dto)
        {
            decimal sumaActual = await ObtenerSumaPesosAsync();

            if (sumaActual + dto.Peso > 1)
                return false;

            Macroindicador entity = new()
            {
                Id = 0,
                NombreMacroindicador = dto.Name,
                Peso = dto.Peso,
                EsMejorMasAlto = dto.EsMejorMasAlto
            };

            return await _repository.AddAsync(entity) != null;
        }

        public async Task<bool> UpdateAsync(MacroindicadorDto dto)
        {
            decimal sumaActual = await ObtenerSumaPesosAsync(dto.Id);

            if (sumaActual + dto.Peso > 1)
                return false;

            Macroindicador entity = new()
            {
                Id = dto.Id,
                NombreMacroindicador = dto.Name,
                Peso = dto.Peso,
                EsMejorMasAlto = dto.EsMejorMasAlto
            };

            return await _repository.UpdateAsync(entity.Id, entity) != null;
        }

        public async Task<List<MacroindicadorDto>> GetAll()
        {
            var list = await _repository.GetAllList();

            return list.Select(m => new MacroindicadorDto
            {
                Id = m.Id,
                Name = m.NombreMacroindicador,
                Peso = m.Peso,
                EsMejorMasAlto = m.EsMejorMasAlto
            }).ToList();
        }

        public async Task<MacroindicadorDto?> GetById(int id)
        {
            var entity = await _repository.GetById(id);

            if (entity == null)
                return null;

            return new MacroindicadorDto
            {
                Id = entity.Id,
                Name = entity.NombreMacroindicador,
                Peso = entity.Peso,
                EsMejorMasAlto = entity.EsMejorMasAlto
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
