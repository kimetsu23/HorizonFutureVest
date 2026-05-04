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
    public class MacroindicadorSimulacionEntityConfiguration
        : IEntityTypeConfiguration<MacroindicadorSimulacion>
    {
        public void Configure(EntityTypeBuilder<MacroindicadorSimulacion> builder)
        {
            #region Basic configuration
            builder.HasKey(ms => ms.Id);
            builder.ToTable("MacroindicadoresSimulacion");
            #endregion

            #region Property configurations
            builder.Property(ms => ms.PesoSimulacion)
                   .IsRequired()
                   .HasPrecision(5, 4);
            #endregion

            #region Unique constraints
            builder.HasIndex(ms => ms.MacroindicadorId)
                   .IsUnique();
            #endregion

            #region Relationships
            builder.HasOne(ms => ms.Macroindicador)
                   .WithMany(m => m.MacroindicadoresSimulacion)
                   .HasForeignKey(ms => ms.MacroindicadorId)
                   .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}
