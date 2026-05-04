using Aplication.Dtos;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Services
{
    public class RankingService
    {
        private readonly HorizonFutureVestAppContext _context;

        public RankingService(HorizonFutureVestAppContext context)
        {
            _context = context;
        }

        public async Task<(bool Exito, string Mensaje, List<RankingPaisDto> Ranking)> CalcularRanking(int anio)
        {
            var macroindicadores = await _context.Macroindicadors.ToListAsync();
            var sumaPesos = macroindicadores.Sum(m => m.Peso);

            if (sumaPesos != 1)
            {
                return (false, "Se deben ajustar los pesos de los macroindicadores registrado hasta que la suma de lo mismo sea igual a 1", null);
            }

            var macrosValidos = macroindicadores.Where(m => m.Peso > 0).ToList();
            var cantidadMacrosValidos = macrosValidos.Count;

            var indicadores = await _context.IndicadorPorPais
                .Include(i => i.Pais)
                .Include(i => i.Macroindicador)
                .Where(i => i.Anio == anio)
                .ToListAsync();

            if (!indicadores.Any())
            {
                return (false, $"No hay indicadores registrados para el año {anio}", null);
            }

            var todosLosPaises = await _context.Pais.ToListAsync();
            var paisesElegibles = new List<int>();

            foreach (var pais in todosLosPaises)
            {
                var indicadoresPais = indicadores
                    .Where(i => i.PaisId == pais.Id)
                    .ToList();

                var macrosConIndicador = indicadoresPais
                    .Select(i => i.MacroindicadorId)
                    .Distinct()
                    .ToList();

                var tieneTodasLosIndicadores = macrosValidos
                    .All(m => macrosConIndicador.Contains(m.Id));

                if (tieneTodasLosIndicadores)
                {
                    paisesElegibles.Add(pais.Id);
                }
            }

            if (paisesElegibles.Count == 0)
            {
                return (false, $"No hay países con todos los indicadores necesarios para el año {anio}", null);
            }

            if (paisesElegibles.Count == 1)
            {
                var paisUnico = todosLosPaises.First(p => p.Id == paisesElegibles[0]);
                return (false, $"No hay suficiente países para poder calcular el ranking y la tasa de retorno, el único país que cumple con los requisitos es {paisUnico.NombrePais}, debe agregar más indicadores a los demás países en el año seleccionado", null);
            }

            var indicadoresElegibles = indicadores
                .Where(i => paisesElegibles.Contains(i.PaisId))
                .ToList();

            var rangosPorMacro = indicadoresElegibles
                .GroupBy(i => i.MacroindicadorId)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Min = g.Min(x => x.ValorIndicador),
                        Max = g.Max(x => x.ValorIndicador)
                    }
                );

            var configuracion = await _context.ConfiguracionTasaRetorno.FirstOrDefaultAsync();
            decimal tasaMin = configuracion?.TasaMinimaRetorno ?? 2;
            decimal tasaMax = configuracion?.TasaMaximaRetorno ?? 15;

            var resultado = indicadoresElegibles
                .GroupBy(i => i.Pais)
                .Select(paisGroup =>
                {
                    decimal scoringTotal = 0;

                    foreach (var indicador in paisGroup)
                    {
                        if (indicador.Macroindicador.Peso == 0)
                            continue;

                        var rango = rangosPorMacro[indicador.MacroindicadorId];
                        decimal valorNormalizado;

                        if (rango.Max != rango.Min)
                        {
                            if (indicador.Macroindicador.EsMejorMasAlto)
                            {
                                valorNormalizado = (indicador.ValorIndicador - rango.Min) / (rango.Max - rango.Min);
                            }
                            else
                            {
                                valorNormalizado = (rango.Max - indicador.ValorIndicador) / (rango.Max - rango.Min);
                            }
                        }
                        else
                        {
                            valorNormalizado = 0.5m;
                        }

                        decimal subPuntaje = valorNormalizado * indicador.Macroindicador.Peso;
                        scoringTotal += subPuntaje;
                    }

                    decimal tasaRetornoEstimada = tasaMin + (scoringTotal * (tasaMax - tasaMin));

                    return new RankingPaisDto
                    {
                        PaisId = paisGroup.Key.Id,
                        NombrePais = paisGroup.Key.NombrePais,
                        CodigoISO = paisGroup.Key.CodigoIso,
                        Scoring = scoringTotal,
                        TasaRetornoEstimada = tasaRetornoEstimada
                    };
                })
                .OrderByDescending(r => r.Scoring)
                .ToList();

            int posicion = 1;
            resultado.ForEach(r => r.Posicion = posicion++);

            return (true, "Ranking calculado exitosamente", resultado);
        }

        public async Task<(bool Exito, string Mensaje, List<RankingPaisDto> Ranking)> CalcularRankingSimulado(int anio)
        {
            var macrosSimulacion = await _context.MacroindicadorSimulacions
                .Include(m => m.Macroindicador)
                .ToListAsync();

            if (!macrosSimulacion.Any())
            {
                return (false, "No hay macroindicadores agregados a la simulación", null);
            }

            var sumaPesos = macrosSimulacion.Sum(m => m.PesoSimulacion);

            if (sumaPesos != 1)
            {
                return (false, "Se deben ajustar los pesos de los macroindicadores agregado a la simulación hasta que la suma de lo mismo sea igual a 1", null);
            }

            var macrosValidos = macrosSimulacion.Where(m => m.PesoSimulacion > 0).ToList();
            var idsMatrosValidos = macrosValidos.Select(m => m.MacroindicadorId).ToList();

            var indicadores = await _context.IndicadorPorPais
                .Include(i => i.Pais)
                .Include(i => i.Macroindicador)
                .Where(i => i.Anio == anio && idsMatrosValidos.Contains(i.MacroindicadorId))
                .ToListAsync();

            if (!indicadores.Any())
            {
                return (false, $"No hay indicadores registrados para el año {anio} de los macroindicadores en simulación", null);
            }

            var todosLosPaises = await _context.Pais.ToListAsync();
            var paisesElegibles = new List<int>();

            foreach (var pais in todosLosPaises)
            {
                var indicadoresPais = indicadores
                    .Where(i => i.PaisId == pais.Id)
                    .ToList();

                var macrosConIndicador = indicadoresPais
                    .Select(i => i.MacroindicadorId)
                    .Distinct()
                    .ToList();

                var tieneTodasLosIndicadores = macrosValidos
                    .All(m => macrosConIndicador.Contains(m.MacroindicadorId));

                if (tieneTodasLosIndicadores)
                {
                    paisesElegibles.Add(pais.Id);
                }
            }

            if (paisesElegibles.Count == 0)
            {
                return (false, $"No hay países con todos los indicadores necesarios para el año {anio}", null);
            }

            if (paisesElegibles.Count == 1)
            {
                var paisUnico = todosLosPaises.First(p => p.Id == paisesElegibles[0]);
                return (false, $"No hay suficiente países para poder calcular la simulación del ranking y la tasa de retorno, el único país que cumple con los requisitos es {paisUnico.NombrePais}, debe agregar más indicadores a los demás países en el año seleccionado", null);
            }

            var indicadoresElegibles = indicadores
                .Where(i => paisesElegibles.Contains(i.PaisId))
                .ToList();

            var rangosPorMacro = indicadoresElegibles
                .GroupBy(i => i.MacroindicadorId)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Min = g.Min(x => x.ValorIndicador),
                        Max = g.Max(x => x.ValorIndicador)
                    }
                );

            var pesosSimulacion = macrosSimulacion.ToDictionary(m => m.MacroindicadorId, m => m.PesoSimulacion);

            var configuracion = await _context.ConfiguracionTasaRetorno.FirstOrDefaultAsync();
            decimal tasaMin = configuracion?.TasaMinimaRetorno ?? 2;
            decimal tasaMax = configuracion?.TasaMaximaRetorno ?? 15;

            var resultado = indicadoresElegibles
                .GroupBy(i => i.Pais)
                .Select(paisGroup =>
                {
                    decimal scoringTotal = 0;

                    foreach (var indicador in paisGroup)
                    {
                        if (!pesosSimulacion.TryGetValue(indicador.MacroindicadorId, out var pesoSimulacion))
                            continue;

                        if (pesoSimulacion == 0)
                            continue;

                        var rango = rangosPorMacro[indicador.MacroindicadorId];
                        decimal valorNormalizado;

                        if (rango.Max != rango.Min)
                        {
                            if (indicador.Macroindicador.EsMejorMasAlto)
                            {
                                valorNormalizado = (indicador.ValorIndicador - rango.Min) / (rango.Max - rango.Min);
                            }
                            else
                            {
                                valorNormalizado = (rango.Max - indicador.ValorIndicador) / (rango.Max - rango.Min);
                            }
                        }
                        else
                        {
                            valorNormalizado = 0.5m;
                        }

                        decimal subPuntaje = valorNormalizado * pesoSimulacion;
                        scoringTotal += subPuntaje;
                    }

                    decimal tasaRetornoEstimada = tasaMin + (scoringTotal * (tasaMax - tasaMin));

                    return new RankingPaisDto
                    {
                        PaisId = paisGroup.Key.Id,
                        NombrePais = paisGroup.Key.NombrePais,
                        CodigoISO = paisGroup.Key.CodigoIso,
                        Scoring = scoringTotal,
                        TasaRetornoEstimada = tasaRetornoEstimada
                    };
                })
                .OrderByDescending(r => r.Scoring)
                .ToList();

            int posicion = 1;
            resultado.ForEach(r => r.Posicion = posicion++);

            return (true, "Simulación calculada exitosamente", resultado);
        }
    }
}