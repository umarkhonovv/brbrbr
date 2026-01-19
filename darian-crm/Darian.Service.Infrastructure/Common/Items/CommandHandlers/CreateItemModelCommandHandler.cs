using AutoMapper;
using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Items.CommandHandlers;

internal class CreateItemModelCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<CreateItemModelCommand, CommonDto>
{
    public async Task<CommonDto> Handle(CreateItemModelCommand request, CancellationToken cancellationToken)
    {
        var brand = (ItemBrand?)default;
        if (request.Dto.BrandId is not null)
            brand = await dbContext.ItemBrands.FirstOrDefaultAsync(entity => entity.Id == request.Dto.BrandId)
                ?? throw new InvalidOperationException($"Item brand is not found with ID '{request.Dto.BrandId}'");

        var model = new ItemModel { Brand = brand, Name = request.Dto.Name };
        await dbContext.AddAsync(model, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<CommonDto>(model);
    }
}