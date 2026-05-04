using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations
{
    public class IndicadorPorPaisEntityConfiguration : IEntityTypeConfiguration<IndicadorPorPais>
    {
        public void Configure(EntityTypeBuilder<IndicadorPorPais> builder)
        {
            #region Basic configuration
            builder.HasKey(ip => ip.Id);
            builder.ToTable("IndicadoresPorPais");
            #endregion

            #region Property configurations
            builder.Property(ip => ip.ValorIndicador)
                   .IsRequired()
                   .HasPrecision(18, 4);

            builder.Property(ip => ip.Anio)
                   .IsRequired();
            #endregion

            #region Unique constraints
            builder.HasIndex(ip => new { ip.PaisId, ip.MacroindicadorId, ip.Anio })
                   .IsUnique();
            #endregion

            #region Relationships
            builder.HasOne(ip => ip.Pais)
                   .WithMany(p => p.IndicadoresPorPais)
                   .HasForeignKey(ip => ip.PaisId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ip => ip.Macroindicador)
                   .WithMany(m => m.IndicadoresPorPais)
                   .HasForeignKey(ip => ip.MacroindicadorId)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
