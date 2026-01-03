using ConfigarutionPorject.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConfigarutionPorject.DAL.Configration
{
    public class OrderConfigration : IEntityTypeConfiguration<Order>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.CustomerName)
                   .IsRequired()
                   .HasMaxLength(400);
            builder.Property(o => o.CustomerEmail)
                   .IsRequired()
                   .HasMaxLength(300);
        

        }
    }
}