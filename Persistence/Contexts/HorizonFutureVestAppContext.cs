using Microsoft.EntityFrameworkCore;
using Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Contexts
{
    public class HorizonFutureVestAppContext : DbContext
    {
        public HorizonFutureVestAppContext(DbContextOptions<HorizonFutureVestAppContext> options)  : base(options) { }

        public DbSet<Pais> Pais { get; set; }
        public DbSet<Macroindicador> Macroindicadors { get; set; }
        public DbSet<MacroindicadorSimulacion> MacroindicadorSimulacions { get; set; }
        public DbSet<IndicadorPorPais> IndicadorPorPais { get; set; }
        public DbSet<ConfiguracionTasaRetorno> ConfiguracionTasaRetorno { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
