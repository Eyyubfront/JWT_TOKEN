using ConfigarutionPorject.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConfigarutionPorject.DAL.Configration
{
    public class OrderItemConfigration: IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(oi => oi.Id);
            builder.Property(oi => oi.Quantity)
                   .IsRequired();
            builder.Property(oi => oi.UnitPrice)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");
         

        }
    }
}
