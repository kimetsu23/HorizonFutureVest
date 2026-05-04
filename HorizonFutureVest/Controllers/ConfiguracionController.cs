using Aplication.Dtos;
using Aplication.Services;
using Aplication.ViewModels.TasaRetorno;
using Microsoft.AspNetCore.Mvc;
using Persistence.Contexts;

namespace HorizonFutureVest.Controllers
{
    public class ConfiguracionController : Controller
    {
        private readonly ConfiguracionTasaRetornoService _service;

        public ConfiguracionController(HorizonFutureVestAppContext context)
        {
            _service = new ConfiguracionTasaRetornoService(context);
        }

        public async Task<IActionResult> Index()
        {
            var dto = await _service.Get();

            SaveConfiguracionTasaRetornoViewModel vm = new();

            if (dto != null)
            {
                vm.TasaMinimaRetorno = dto.TasaMinimaRetorno;
                vm.TasaMaximaRetorno = dto.TasaMaximaRetorno;
            }

            ViewBag.Success = TempData["Success"];
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Index(SaveConfiguracionTasaRetornoViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            ConfiguracionTasaRetornoDto dto = new()
            {
                TasaMinimaRetorno = vm.TasaMinimaRetorno,
                TasaMaximaRetorno = vm.TasaMaximaRetorno
            };

            bool result = await _service.SaveAsync(dto);

            if (!result)
            {
                ModelState.AddModelError("", "La tasa mínima debe ser menor que la tasa máxima.");
                return View(vm);
            }

            TempData["Success"] = true;
            return RedirectToAction("Index");
        }
    }
}
