using Aplication.Dtos;
using Aplication.ViewModels.Simulacion;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Persistence.Entities;

namespace Aplication.Services
{
    public class MacroindicadorSimulacionService
    {
        private readonly HorizonFutureVestAppContext _context;

        public MacroindicadorSimulacionService(HorizonFutureVestAppContext context)
        {
            _context = context;
        }

        public async Task<List<MacroindicadorSimulacionDto>> GetAll()
        {
            var list = await _context.MacroindicadorSimulacions
                .Include(ms => ms.Macroindicador)
                .ToListAsync();

            return list.Select(ms => new MacroindicadorSimulacionDto
            {
                Id = ms.Id,
                MacroindicadorId = ms.MacroindicadorId,
                PesoSimulacion = ms.PesoSimulacion,
                Macroindicador = new MacroindicadorDto
                {
                    Id = ms.Macroindicador.Id,
                    Name = ms.Macroindicador.NombreMacroindicador,
                    Peso = ms.Macroindicador.Peso,
                    EsMejorMasAlto = ms.Macroindicador.EsMejorMasAlto
                }
            }).ToList();
        }

        public async Task<MacroindicadorSimulacionDto> GetById(int id)
        {
            var entity = await _context.MacroindicadorSimulacions
                .Include(ms => ms.Macroindicador)
                .FirstOrDefaultAsync(ms => ms.Id == id);

            if (entity == null) return null;

            return new MacroindicadorSimulacionDto
            {
                Id = entity.Id,
                MacroindicadorId = entity.MacroindicadorId,
                PesoSimulacion = entity.PesoSimulacion,
                Macroindicador = new MacroindicadorDto
                {
                    Id = entity.Macroindicador.Id,
                    Name = entity.Macroindicador.NombreMacroindicador,
                    Peso = entity.Macroindicador.Peso,
                    EsMejorMasAlto = entity.Macroindicador.EsMejorMasAlto
                }
            };
        }

        public async Task<(bool Exito, string Mensaje)> Add(SaveMacroindicadorSimulacionViewModel vm)
        {
            // Validar que el macroindicador no esté ya agregado
            var yaExiste = await _context.MacroindicadorSimulacions
                .AnyAsync(ms => ms.MacroindicadorId == vm.MacroindicadorId);

            if (yaExiste)
            {
                return (false, "Este macroindicador ya está agregado a la simulación");
            }

            // Validar que la suma de pesos no supere 1
            var pesoActual = await _context.MacroindicadorSimulacions
                .SumAsync(ms => ms.PesoSimulacion);

            if (pesoActual + vm.PesoSimulacion > 1)
            {
                return (false, "La suma de los pesos no puede superar 1");
            }

            var entity = new MacroindicadorSimulacion
            {
                MacroindicadorId = vm.MacroindicadorId,
                PesoSimulacion = vm.PesoSimulacion
            };

            _context.MacroindicadorSimulacions.Add(entity);
            await _context.SaveChangesAsync();

            return (true, "Macroindicador agregado a la simulación exitosamente");
        }

        public async Task<(bool Exito, string Mensaje)> Update(SaveMacroindicadorSimulacionViewModel vm)
        {
            var entity = await _context.MacroindicadorSimulacions.FindAsync(vm.Id);
            if (entity == null)
            {
                return (false, "Macroindicador de simulación no encontrado");
            }

            // Validar suma de pesos (excluyendo el actual)
            var pesoOtros = await _context.MacroindicadorSimulacions
                .Where(ms => ms.Id != vm.Id)
                .SumAsync(ms => ms.PesoSimulacion);

            if (pesoOtros + vm.PesoSimulacion > 1)
            {
                return (false, "La suma de los pesos no puede superar 1");
            }

            entity.PesoSimulacion = vm.PesoSimulacion;
            await _context.SaveChangesAsync();

            return (true, "Peso actualizado exitosamente");
        }

        public async Task<(bool Exito, string Mensaje)> Delete(int id)
        {
            var entity = await _context.MacroindicadorSimulacions.FindAsync(id);
            if (entity == null)
            {
                return (false, "Macroindicador de simulación no encontrado");
            }

            _context.MacroindicadorSimulacions.Remove(entity);
            await _context.SaveChangesAsync();

            return (true, "Macroindicador eliminado de la simulación");
        }

        public async Task<decimal> GetSumaPesos()
        {
            return await _context.MacroindicadorSimulacions.SumAsync(ms => ms.PesoSimulacion);
        }
    }
}