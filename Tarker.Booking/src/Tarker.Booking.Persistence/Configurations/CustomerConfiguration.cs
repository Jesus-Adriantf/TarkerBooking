using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Domain.Entities.Customer;

namespace Tarker.Booking.Persistence.Configurations
{
    public class CustomerConfiguration
    {
        public CustomerConfiguration(EntityTypeBuilder<CustomerEntity> entityBulder)
        {
            entityBulder.HasKey(x => x.CustomerId);
            entityBulder.Property(x => x.FullName).IsRequired();
            entityBulder.Property(x => x.DocumentNumber).IsRequired();

            // Las relaciones
            // Un Cliente tiene muchas reservas
            entityBulder.HasMany(x => x.Bookings)
                .WithOne(x => x.Customer)
                .HasForeignKey(x => x.CustomerId);

        }
    }
}
