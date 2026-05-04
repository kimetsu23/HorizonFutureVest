using Aplication.Dtos;
using Aplication.Services;
using Aplication.ViewModels.Macroindicador;
using Microsoft.AspNetCore.Mvc;
using Persistence.Contexts;

namespace HorizonFutureVest.Controllers
{
    public class MacroindicadorController : Controller
    {
        private readonly MacroindicadorService _macroindicadorService;

        public MacroindicadorController(HorizonFutureVestAppContext context)
        {
            _macroindicadorService = new MacroindicadorService(context);
        }

        public async Task<IActionResult> Index()
        {
            var dtos = await _macroindicadorService.GetAll();

            var listVms = dtos.Select(m => new MacroindicadorViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Peso = m.Peso,
                EsMejorMasAlto = m.EsMejorMasAlto
            }).ToList();

            return View(listVms);
        }

        public IActionResult Create()
        {
            return View("Save", new SaveMacroindicadorViewModel
            {
                NombreMacroindicador = "",
                Peso = 0,
                EsMejorMasAlto = true
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(SaveMacroindicadorViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("Save", vm);
            }

            MacroindicadorDto dto = new()
            {
                Id = 0,
                Name = vm.NombreMacroindicador,
                Peso = vm.Peso,
                EsMejorMasAlto = vm.EsMejorMasAlto
            };

            await _macroindicadorService.AddAsync(dto);

            return RedirectToRoute(new { controller = "Macroindicador", action = "Index" });
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.EditMode = true;

            var dto = await _macroindicadorService.GetById(id);
            if (dto == null)
            {
                return RedirectToRoute(new { controller = "Macroindicador", action = "Index" });
            }

            SaveMacroindicadorViewModel vm = new()
            {
                Id = dto.Id,
                NombreMacroindicador = dto.Name,
                Peso = dto.Peso,
                EsMejorMasAlto = dto.EsMejorMasAlto
            };

            return View("Save", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SaveMacroindicadorViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EditMode = true;
                return View("Save", vm);
            }

            MacroindicadorDto dto = new()
            {
                Id = vm.Id,
                Name = vm.NombreMacroindicador,
                Peso = vm.Peso,
                EsMejorMasAlto = vm.EsMejorMasAlto
            };

            await _macroindicadorService.UpdateAsync(dto);

            return RedirectToRoute(new { controller = "Macroindicador", action = "Index" });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var dto = await _macroindicadorService.GetById(id);
            if (dto == null)
            {
                return RedirectToRoute(new { controller = "Macroindicador", action = "Index" });
            }

            DeleteMacroindicadorViewModel vm = new()
            {
                Id = dto.Id,
                NombreMacroindicador = dto.Name
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(DeleteMacroindicadorViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            await _macroindicadorService.DeleteAsync(vm.Id);

            return RedirectToRoute(new { controller = "Macroindicador", action = "Index" });
        }
    }
}
