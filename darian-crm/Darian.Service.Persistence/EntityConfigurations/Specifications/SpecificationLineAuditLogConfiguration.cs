//using Darian.Service.Domain.Common.Entities;
//using Darian.Service.Domain.Entities.Specifications;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Darian.Service.Persistence.EntityConfigurations.Specifications;

//public class SpecificationLineAuditLogConfiguration : IEntityTypeConfiguration<AuditLog<SpecificationLine>>
//{
//    public void Configure(EntityTypeBuilder<AuditLog<SpecificationLine>> builder)
//    {
//        builder
//            .HasOne(entity => entity.ModifiedBy)
//            .WithMany()
//            .HasForeignKey(entity => entity.ModifiedById)
//            .OnDelete(DeleteBehavior.Restrict);

//        builder
//            .HasOne(entity => entity.Entity)
//            .WithMany()
//            .HasForeignKey(entity => entity.EntityId)
//            .OnDelete(DeleteBehavior.Restrict);
//    }
//}

