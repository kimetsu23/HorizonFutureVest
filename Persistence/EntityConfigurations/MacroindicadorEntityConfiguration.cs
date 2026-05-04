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
    public class MacroindicadorEntityConfiguration : IEntityTypeConfiguration<Macroindicador>
    {
        public void Configure(EntityTypeBuilder<Macroindicador> builder)
        {
            #region Basic configuration
            builder.HasKey(m => m.Id);
            builder.ToTable("Macroindicadores");
            #endregion

            #region Property configurations
            builder.Property(m => m.NombreMacroindicador)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(m => m.Peso)
                   .IsRequired()
                   .HasPrecision(5, 4);

            builder.Property(m => m.EsMejorMasAlto)
                   .IsRequired();
            #endregion

            #region Relationships
            builder.HasMany(m => m.IndicadoresPorPais)
                   .WithOne(ip => ip.Macroindicador)
                   .HasForeignKey(ip => ip.MacroindicadorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(m => m.MacroindicadoresSimulacion)
                   .WithOne(ms => ms.Macroindicador)
                   .HasForeignKey(ms => ms.MacroindicadorId)
                   .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}
