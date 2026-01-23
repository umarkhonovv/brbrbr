using AutoMapper;
using Darian.Service.Application.Common.Tools.Commands;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Darian.Service.Infrastructure.Common.Tools.CommandHandlers;

public partial class CreateToolCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateToolCommand, ToolGetDto>
{
    public async Task<ToolGetDto> Handle(CreateToolCommand request, CancellationToken cancellationToken)
    {
        var tool = mapper.Map<Tool>(request.Dto);

        if (tool.BrandId is not null)
        {
            var brand = await dbContext.Set<ToolBrand>().FirstOrDefaultAsync(entity => entity.Id == tool.BrandId)
                ?? throw new ArgumentException($"Brand with id {tool.BrandId} does not exist.");
            tool.Brand = brand;
        }

        tool.Code = await GenerateNextCodeAsync();
        await dbContext.AddAsync(tool, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<ToolGetDto>(tool);
    }

    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await dbContext.Set<Tool>()
            .OrderByDescending(c => c.Code)
            .Select(c => c.Code)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
            nextNumber = int.Parse(lastCard.Substring(2)) + 1;

        return $"T-{nextNumber:D5}"; // <-- pad to 5 digits
    }

    [GeneratedRegex(@"^T-\d{5}$")] // <-- match 5 digits
    private static partial Regex MyRegex();
}