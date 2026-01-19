using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

public class RequestTypesConfiguration : IEntityTypeConfiguration<RequestType>
{
    public void Configure(EntityTypeBuilder<RequestType> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(rs => rs.Name).IsRequired().HasMaxLength(100);
        
        builder.HasData(
            new RequestType { Id = 1, Name = "Гарантийный" },   // Warranty
            new RequestType { Id = 2, Name = "Негарантийный" }, // Non-warranty
            new RequestType { Id = 3, Name = "Услуга" }, // Service
            new RequestType { Id = 4, Name = "Предпродажный" } 
        );
    }
}