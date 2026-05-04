using Aplication.Dtos;
using Aplication.Services;
using Aplication.ViewModels.IndicadorPorPais;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Persistence.Contexts;

namespace HorizonFutureVest.Controllers
{
    public class IndicadorPorPaisController : Controller
    {
            private readonly IndicadorPorPaisService _indicadorService;
            private readonly PaisService _paisService;
            private readonly MacroindicadorService _macroindicadorService;

            public IndicadorPorPaisController(HorizonFutureVestAppContext context)
            {
                _indicadorService = new IndicadorPorPaisService(context);
                _paisService = new PaisService(context);
                _macroindicadorService = new MacroindicadorService(context);
            }

            public async Task<IActionResult> Index(int? paisId, int? anio)
            {
                ViewBag.Paises = await _paisService.GetAll();

                var dtos = paisId.HasValue
                    ? await _indicadorService.GetByPaisYAnio(paisId.Value, anio)
                    : await _indicadorService.GetAll();

                var vms = dtos.Select(i => new IndicadorPorPaisViewModel
                {
                    Id = i.Id,
                    PaisId = i.PaisId,
                    NombrePais = i.NombrePais,
                    MacroindicadorId = i.MacroindicadorId,
                    NombreMacroindicador = i.NombreMacroindicador,
                    Anio = i.Anio,
                    ValorIndicador = i.ValorIndicador
                }).ToList();

                return View(vms);
            }

            public async Task<IActionResult> Create()
            {
                ViewBag.Paises = (await _paisService.GetAll())
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.NombrePais
                    }).ToList();

                ViewBag.Macroindicadores = (await _macroindicadorService.GetAll())
                    .Select(m => new SelectListItem
                    {
                        Value = m.Id.ToString(),
                        Text = m.Name
                    }).ToList();

                return View("Save", new SaveIndicadorPorPaisViewModel());
            }

            [HttpPost]
            public async Task<IActionResult> Create(SaveIndicadorPorPaisViewModel vm)
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Paises = await _paisService.GetAll();
                    ViewBag.Macroindicadores = await _macroindicadorService.GetAll();
                    return View("Save", vm);
                }

                IndicadorPorPaisDto dto = new()
                {
                    PaisId = vm.PaisId,
                    MacroindicadorId = vm.MacroindicadorId,
                    Anio = vm.Anio,
                    ValorIndicador = vm.ValorIndicador
                };

                bool result = await _indicadorService.AddAsync(dto);

                if (!result)
                {
                    ModelState.AddModelError("", "Ya existe un indicador para ese país, macroindicador y año.");
                    ViewBag.Paises = await _paisService.GetAll();
                    ViewBag.Macroindicadores = await _macroindicadorService.GetAll();
                    return View("Save", vm);
                }

                return RedirectToRoute(new { controller = "IndicadorPorPais", action = "Index" });
            }

            public async Task<IActionResult> EditValor(int id)
            {
                var dto = await _indicadorService.GetById(id);

                if (dto == null)
                    return RedirectToRoute(new { controller = "IndicadorPorPais", action = "Index" });

                SaveIndicadorPorPaisViewModel vm = new()
                {
                    Id = dto.Id,
                    ValorIndicador = dto.ValorIndicador
                };

                return View(vm);
            }

        [HttpPost]
            public async Task<IActionResult> EditValor(SaveIndicadorPorPaisViewModel vm)
            {
                if (!ModelState.IsValid)
                    return View(vm);

                await _indicadorService.UpdateValorAsync(vm.Id, vm.ValorIndicador);
                return RedirectToRoute(new { controller = "IndicadorPorPais", action = "Index" });
            }

            public async Task<IActionResult> Delete(int id)
            {
                var dto = await _indicadorService.GetById(id);

                if (dto == null)
                    return RedirectToRoute(new { controller = "IndicadorPorPais", action = "Index" });

                DeleteIndicadorPorPaisViewModel vm = new()
                {
                    Id = dto.Id,
                    NombrePais = dto.NombrePais,
                    NombreMacroindicador = dto.NombreMacroindicador,
                    Anio = dto.Anio
                };

                return View(vm);
            }

            [HttpPost]
            public async Task<IActionResult> Delete(DeleteIndicadorPorPaisViewModel vm)
            {
                if (!ModelState.IsValid)
                    return View(vm);

                await _indicadorService.DeleteAsync(vm.Id);
                return RedirectToRoute(new { controller = "IndicadorPorPais", action = "Index" });
            }
        }
    }
