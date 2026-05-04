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
    public class PaisEntityConfiguration : IEntityTypeConfiguration<Pais>
    {
        public void Configure(EntityTypeBuilder<Pais> builder)
        {
            #region Basic configuration
            builder.HasKey(p => p.Id);
            builder.ToTable("Paises");
            #endregion

            #region Property configurations
            builder.Property(p => p.NombrePais)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(p => p.CodigoIso)
                   .IsRequired()
                   .HasMaxLength(5);
            #endregion

            #region Relationships
            builder.HasMany(p => p.IndicadoresPorPais)
                   .WithOne(ip => ip.Pais)
                   .HasForeignKey(ip => ip.PaisId)
                   .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}
