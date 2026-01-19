using Darian.Service.Domain.Entities.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Clients;

public class ClientGroupsConfigurations : IEntityTypeConfiguration<ClientGroup>
{
    public void Configure(EntityTypeBuilder<ClientGroup> builder)
    {
        builder.HasKey(x => x.Id);

        
        
        builder.Property(g => g.Name).IsRequired().HasMaxLength(100);

        
        
        builder.HasData(new List<ClientGroup>
        {
            new() { Id = 1, Name = "Vip" },
            new() { Id = 2, Name = "Обычный" }
        });
    }
}