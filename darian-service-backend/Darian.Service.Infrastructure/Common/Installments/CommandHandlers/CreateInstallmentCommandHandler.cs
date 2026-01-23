using AutoMapper;
using Darian.Service.Application.Common.CashTransactions.Services;
using Darian.Service.Application.Common.Installments.Commands;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Installments;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Installments.CommandHandlers;

internal class CreateInstallmentCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper,
    ICashTransactionService cashTransactionService
    ) : ICommandHandler<CreateInstallmentCommand, Installment>
{
    public async Task<Installment> Handle(CreateInstallmentCommand request, CancellationToken cancellationToken)
    {
        var client = await dbContext.Clients
            .Include(client => client.District)
            .Include(client => client.Region)
            .Include(client => client.Village)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.ClientId, cancellationToken)
            ?? throw new ArgumentException($"Client is not exist with ID '{request.Dto.ClientId}'");

        var item = await dbContext.Items
            .Include(item => item.ItemModel)
            .Include(item => item.Brand)
            .Include(item => item.Group)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.ItemId, cancellationToken)
            ?? throw new ArgumentException($"Item is not exist with ID '{request.Dto.ItemId}'");

        var user = await dbContext.Users
            .Include(entity => entity.Role)
            .Include(entity => entity.CashAccount)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.UserId, cancellationToken)
            ?? throw new ArgumentException($"Client is not exist with ID '{request.Dto.UserId}'");

        if (user.CashAccount is null)
            throw new ArgumentNullException(
                $"User does not have cash account. " +
                $"Before create an installment you need to relate cash account to User with ID '{user.Id}', with user name '{user.UserName}'"
                );

        var installment = mapper.Map<Installment>(request.Dto);
        var createdInstallment = await dbContext.AddAsync(installment, cancellationToken);

        //user.CashAccount.Balance += item.InstallmentPrice;
        await dbContext.SaveChangesAsync(cancellationToken);

        var transactionLine = new CashAccountTransactionCreateDto()
        {
            Amount = item.InstallmentPrice,
            CashAccountId = user.CashAccount.Id,
            SourceTypeId = installment.Id,
            SourceType = ESourceType.Installment,
            TransactionType = ETransactionType.InFlow,
            UserId = user.Id,
        };
        await cashTransactionService.AddLineAsync(transactionLine, saveChanges: true, cancellationToken: cancellationToken);

        /*return new InstallmentGetDto
        {
            Id = installment.Id,
            ClientId = installment.ClientId,
            ClientAddress = installment.Client.Address,
            ClientCardCode = installment.Client.CardCode,
            ClientCardName = installment.Client.CardName,
            PhoneNumber = installment.Client.PhoneNumber,
            RegionId = installment.Client.RegionId,
            Region = installment.Client.Region.NameUz,
            DistrictId = installment.Client.DistrictId,
            District = installment.Client.District.NameUz,
            VillageId = installment.Client.VillageId,
            Village = installment.Client.Village!.NameUz,
            ItemId = installment.ItemId,
            ItemCode = installment.Item.Code,
            ItemBrandId = installment.Item.BrandId,
            ItemBrand = installment.Item.Brand!.Name,
            ItemGroupId = installment.Item.GroupId,
            ItemGroup = installment.Item.Group!.Name,
            ItemModelId = installment.Item.ItemModelId,
            ItemModel = installment.Item.ItemModel?.Name,
            UserId = installment.UserId,
            RoleId = installment.User.RoleId,
            RoleName = installment.User.Role.Name,
            FirstName = installment.User.FirstName,
            LastName = installment.User.LastName,
            SalesDate = installment.SalesDate,
            InstallationDate = installment.InstallationDate,
            WarrantyDate = installment.WarrantyDate,
            Assets = installment.Assets.Select(entity => new InstallmentAssetGetDto { Id = entity.Id, Key = entity.Key }),
        };*/

        return createdInstallment.Entity;
    }
}