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
    public class ConfiguracionTasaRetornoEntityConfiguration
        : IEntityTypeConfiguration<ConfiguracionTasaRetorno>
    {
        public void Configure(EntityTypeBuilder<ConfiguracionTasaRetorno> builder)
        {
            #region Basic configuration
            builder.HasKey(t => t.Id);
            builder.ToTable("ConfiguracionTasaRetorno");
            #endregion

            #region Property configurations
            builder.Property(t => t.TasaMinimaRetorno)
                   .IsRequired()
                   .HasPrecision(5, 2);

            builder.Property(t => t.TasaMaximaRetorno)
                   .IsRequired()
                   .HasPrecision(5, 2);
            #endregion
        }
    }
}
