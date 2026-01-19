using AutoMapper;
using Darian.Service.Application.Common.Installments.Commands;
using Darian.Service.Application.DTOs.Installments;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Installments;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Installments.CommandHandlers;

internal class UpdateInstallmentCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<UpdateInstallmentCommand, InstallmentUpdateDto>
{
    public async Task<InstallmentUpdateDto> Handle(UpdateInstallmentCommand request, CancellationToken cancellationToken)
    {
        var installment = await dbContext.Set<Installment>()
            .Include(entity => entity.Assets)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id)
            ?? throw new ArgumentException($"Installment with id {request.Dto.Id} does not exist.");

        await dbContext.Database.BeginTransactionAsync(cancellationToken);

        installment.InstallationDate = request.Dto.InstallationDate;
        installment.WarrantyDate = request.Dto.WarrantyDate;
        installment.SalesDate = request.Dto.SalesDate;
        installment.SerialNumber = request.Dto.SerialNumber;
        installment.Comment = request.Dto.Comment;
        UpdateAssets(installment, request.Dto.Assets);

        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        request.Dto.Assets = mapper.Map<ICollection<InstallmentAssetUpdateDto>>(installment.Assets);

        return request.Dto;
    }

    private void UpdateAssets(Installment installment, ICollection<InstallmentAssetUpdateDto> assets)
    {
        var assetIds = assets.Where(entity => entity.Id > 0).Select(entity => entity.Id).ToHashSet();
        var newAssets = assets.Where(entity => entity.Id == 0)
            .Select(entity => new InstallmentAsset { Key = entity.Key, InstallmentId = installment.Id }).ToList();

        var assetsToRemove = installment.Assets.Where(a => !assetIds.Contains(a.Id)).ToList();
        foreach (var asset in assetsToRemove)
        {
            installment.Assets.Remove(asset);
        }

        var addedAssets = new List<InstallmentAsset>();
        foreach (var asset in assets.Where(entity => entity.Id > 0))
        {
            var exist = dbContext.Set<InstallmentAsset>().FirstOrDefault(entity => entity.Id == asset.Id);
            if (exist is not null)
                exist.Key = asset.Key;
            else
                dbContext.InstallmentAssets.Add(new InstallmentAsset() { Key = asset.Key, InstallmentId = installment.Id });
        }

        foreach (var asset in newAssets)
        {
            installment.Assets.Add(new InstallmentAsset { Key = asset.Key, InstallmentId = installment.Id });
        }
    }
}