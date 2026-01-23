using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

internal class RequestDraftStatusConfiguration : IEntityTypeConfiguration<RequestDraftStatus>
{
    public void Configure(EntityTypeBuilder<RequestDraftStatus> builder)
    {
        builder
            .HasData(
                [
                new () { Id = 1, Name = "Новый" },
                new () { Id = 2, Name  = "В процессе" },
                new () { Id = 3, Name = "Создана заявка" },
                new () { Id = 4, Name = "G1 Ожидает запчасть" },
                new () { Id = 5, Name = "G3 Ожидает запчасть" },
                new () { Id = 6, Name = "Закрыть" },
                new () { Id = 7, Name = "Спам" }
                ]
            );
    }
}
