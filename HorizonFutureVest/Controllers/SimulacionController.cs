using Aplication.Services;
using Aplication.ViewModels.Simulacion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace HorizonFutureVest.Controllers
{
    public class SimulacionController : Controller
    {
        private readonly RankingService _rankingService;
        private readonly MacroindicadorSimulacionService _simulacionService;
        private readonly MacroindicadorService _macroindicadorService;
        private readonly HorizonFutureVestAppContext _context;

        public SimulacionController(HorizonFutureVestAppContext context)
        {
            _context = context;
            _rankingService = new RankingService(context);
            _simulacionService = new MacroindicadorSimulacionService(context);
            _macroindicadorService = new MacroindicadorService(context);
        }

        // GET: Index - Listado de macros en simulación + formulario de ranking
        public async Task<IActionResult> Index()
        {
            var macrosSimulacion = await _simulacionService.GetAll();
            var sumaPesos = await _simulacionService.GetSumaPesos();

            // Obtener años disponibles
            var aniosDisponibles = await _context.IndicadorPorPais
                .Select(i => i.Anio)
                .Distinct()
                .OrderByDescending(a => a)
                .ToListAsync();

            var vm = new SimulacionViewModel
            {
                MacroindicadoresSimulacion = macrosSimulacion,
                SumaPesos = sumaPesos,
                PuedoAgregar = sumaPesos < 1,
                AniosDisponibles = aniosDisponibles,
                Anio = aniosDisponibles.FirstOrDefault() // Año más reciente por defecto
            };

            return View(vm);
        }

        // POST: Ejecutar simulación
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EjecutarSimulacion(int anio)
        {
            var resultado = await _rankingService.CalcularRankingSimulado(anio);

            var macrosSimulacion = await _simulacionService.GetAll();
            var sumaPesos = await _simulacionService.GetSumaPesos();

            var aniosDisponibles = await _context.IndicadorPorPais
                .Select(i => i.Anio)
                .Distinct()
                .OrderByDescending(a => a)
                .ToListAsync();

            var vm = new SimulacionViewModel
            {
                MacroindicadoresSimulacion = macrosSimulacion,
                SumaPesos = sumaPesos,
                PuedoAgregar = sumaPesos < 1,
                AniosDisponibles = aniosDisponibles,
                Anio = anio,
                Exito = resultado.Exito,
                Mensaje = resultado.Mensaje,
                Ranking = resultado.Ranking
            };

            return View("Index", vm);
        }

        // GET: Create - Mostrar formulario para agregar macro a simulación
        public async Task<IActionResult> Create()
        {
            // Verificar suma de pesos
            var sumaPesos = await _simulacionService.GetSumaPesos();

            if (sumaPesos >= 1)
            {
                TempData["Error"] = "No se pueden agregar más macroindicadores. La suma de pesos ya es 1.";
                return RedirectToAction(nameof(Index));
            }

            // Solo mostrar macros que NO estén ya en simulación
            var todosLosMacros = await _macroindicadorService.GetAll();
            var macrosEnSimulacion = await _simulacionService.GetAll();
            var idsEnSimulacion = macrosEnSimulacion.Select(ms => ms.MacroindicadorId).ToList();

            var macrosDisponibles = todosLosMacros
                .Where(m => !idsEnSimulacion.Contains(m.Id))
                .ToList();

            if (!macrosDisponibles.Any())
            {
                TempData["Error"] = "No hay macroindicadores disponibles para agregar.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new SaveMacroindicadorSimulacionViewModel
            {
                MacroindicadoresDisponibles = macrosDisponibles,
                PesoRestante = 1 - sumaPesos
            };

            return View(vm);
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaveMacroindicadorSimulacionViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var todosLosMacros = await _macroindicadorService.GetAll();
                var macrosEnSimulacion = await _simulacionService.GetAll();
                var idsEnSimulacion = macrosEnSimulacion.Select(ms => ms.MacroindicadorId).ToList();

                vm.MacroindicadoresDisponibles = todosLosMacros
                    .Where(m => !idsEnSimulacion.Contains(m.Id))
                    .ToList();

                var sumaPesos = await _simulacionService.GetSumaPesos();
                vm.PesoRestante = 1 - sumaPesos;

                return View(vm);
            }

            var resultado = await _simulacionService.Add(vm);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje);

                var todosLosMacros = await _macroindicadorService.GetAll();
                var macrosEnSimulacion = await _simulacionService.GetAll();
                var idsEnSimulacion = macrosEnSimulacion.Select(ms => ms.MacroindicadorId).ToList();

                vm.MacroindicadoresDisponibles = todosLosMacros
                    .Where(m => !idsEnSimulacion.Contains(m.Id))
                    .ToList();

                var sumaPesos = await _simulacionService.GetSumaPesos();
                vm.PesoRestante = 1 - sumaPesos;

                return View(vm);
            }

            TempData["Success"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _simulacionService.GetById(id);
            if (entity == null)
            {
                TempData["Error"] = "Macroindicador no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            var sumaPesos = await _simulacionService.GetSumaPesos();

            var vm = new SaveMacroindicadorSimulacionViewModel
            {
                Id = entity.Id,
                MacroindicadorId = entity.MacroindicadorId,
                NombreMacroindicador = entity.Macroindicador.Name,
                PesoSimulacion = entity.PesoSimulacion,
                PesoRestante = 1 - sumaPesos + entity.PesoSimulacion // Sumo el peso actual para saber cuánto más puede agregar
            };

            return View(vm);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaveMacroindicadorSimulacionViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var resultado = await _simulacionService.Update(vm);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje);
                return View(vm);
            }

            TempData["Success"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _simulacionService.GetById(id);
            if (entity == null)
            {
                TempData["Error"] = "Macroindicador no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new DeleteMacroindicadorSimulacionViewModel
            {
                Id = entity.Id,
                NombreMacroindicador = entity.Macroindicador.Name,
                PesoSimulacion = entity.PesoSimulacion
            };

            return View(vm);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resultado = await _simulacionService.Delete(id);

            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}