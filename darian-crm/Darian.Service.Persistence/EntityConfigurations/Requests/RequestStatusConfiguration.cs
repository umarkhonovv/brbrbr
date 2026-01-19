using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

public class RequestStatusConfiguration: IEntityTypeConfiguration<RequestStatus>
{
    public void Configure(EntityTypeBuilder<RequestStatus> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(rs => rs.Name).IsRequired().HasMaxLength(100);
        
        builder.HasData(
            new RequestStatus { Id = 1, Name = "Создано" },
            new RequestStatus { Id = 2, Name = "Диагностика" },
            new RequestStatus { Id = 3, Name = "Ожидания запчастей" },
            new RequestStatus { Id = 4, Name = "В Ремонте" },
            new RequestStatus { Id = 5, Name = "Отремонтирован" },
            new RequestStatus { Id = 6, Name = "Готов" },
            new RequestStatus { Id = 7, Name = "Подтвержден" },
            new RequestStatus { Id = 8, Name = "Отменен" },
            new () { Id = 9, Name = "Оплачено" }
        );
    }
}