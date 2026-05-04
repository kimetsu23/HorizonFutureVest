
using Aplication.Services;
using Aplication.ViewModels.Simulacion;
using HorizonFutureVest.Models;
using Microsoft.AspNetCore.Mvc;
using Persistence.Contexts;
using System.Diagnostics;

namespace HorizonFutureVest.Controllers
{
    public class HomeController : Controller
    {
        private readonly RankingService _rankingService;

        public HomeController(HorizonFutureVestAppContext context)
        {
            _rankingService = new RankingService(context);
        }

        // GET: Home
        public async Task<IActionResult> Index(int? anio)
        {
            int year = anio ?? DateTime.Now.Year;

            var resultado = await _rankingService.CalcularRanking(year);

            HomeViewModel vm = new()
            {
                Anio = year,
                Exito = resultado.Exito,
                Mensaje = resultado.Mensaje,
                Ranking = resultado.Ranking
            };

            return View(vm);
        }
    }
}
