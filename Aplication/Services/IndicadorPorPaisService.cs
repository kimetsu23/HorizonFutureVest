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
    public class IndicadorPorPaisService
    {
        private readonly IndicadorPorPaisRepository _repository;

        public IndicadorPorPaisService(HorizonFutureVestAppContext context)
        {
            _repository = new IndicadorPorPaisRepository(context);
        }

        public async Task<bool> AddAsync(IndicadorPorPaisDto dto)
        {
            bool existe = await _repository.GetAllQuery().AnyAsync(i =>
                i.PaisId == dto.PaisId &&
                i.MacroindicadorId == dto.MacroindicadorId &&
                i.Anio == dto.Anio
            );

            if (existe) return false;

            IndicadorPorPais entity = new()
            {
                PaisId = dto.PaisId,
                MacroindicadorId = dto.MacroindicadorId,
                ValorIndicador = dto.ValorIndicador,
                Anio = dto.Anio
            };

            return await _repository.AddAsync(entity) != null;
        }

        public async Task<bool> UpdateValorAsync(int id, decimal nuevoValor)
        {
            var entity = await _repository.GetById(id);
            if (entity == null) return false;

            entity.ValorIndicador = nuevoValor;
            return await _repository.UpdateAsync(id, entity) != null;
        }

        public async Task<List<IndicadorPorPaisDto>> GetAll()
        {
            var query = _repository.GetAllQuery()
                .Include(i => i.Pais)
                .Include(i => i.Macroindicador);

            var list = await query.ToListAsync();

            return list.Select(i => new IndicadorPorPaisDto
            {
                Id = i.Id,
                PaisId = i.PaisId,
                NombrePais = i.Pais.NombrePais,
                MacroindicadorId = i.MacroindicadorId,
                NombreMacroindicador = i.Macroindicador.NombreMacroindicador,
                Anio = i.Anio,
                ValorIndicador = i.ValorIndicador
            }).ToList();
        }

        public async Task<IndicadorPorPaisDto?> GetById(int id)
        {
            var entity = await _repository.GetAllQuery()
                .Include(i => i.Pais)
                .Include(i => i.Macroindicador)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (entity == null) return null;

            return new IndicadorPorPaisDto
            {
                Id = entity.Id,
                PaisId = entity.PaisId,
                NombrePais = entity.Pais.NombrePais,
                MacroindicadorId = entity.MacroindicadorId,
                NombreMacroindicador = entity.Macroindicador.NombreMacroindicador,
                Anio = entity.Anio,
                ValorIndicador = entity.ValorIndicador
            };
        }

        public async Task<List<IndicadorPorPaisDto>> GetByPaisYAnio(int paisId, int? anio)
        {
            var query = _repository.GetAllQuery()
                .Include(i => i.Pais)
                .Include(i => i.Macroindicador)
                .Where(i => i.PaisId == paisId);

            if (anio.HasValue)
                query = query.Where(i => i.Anio == anio.Value);

            var list = await query.ToListAsync();

            return list.Select(i => new IndicadorPorPaisDto
            {
                Id = i.Id,
                PaisId = i.PaisId,
                NombrePais = i.Pais.NombrePais,
                MacroindicadorId = i.MacroindicadorId,
                NombreMacroindicador = i.Macroindicador.NombreMacroindicador,
                Anio = i.Anio,
                ValorIndicador = i.ValorIndicador
            }).ToList();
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
