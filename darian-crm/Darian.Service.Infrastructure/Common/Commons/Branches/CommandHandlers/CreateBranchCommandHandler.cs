using System.Text.RegularExpressions;
using AutoMapper;
using Darian.Service.Application.Common.Commons.Branches.Commands;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.Common.Regions.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Branches.CommandHandlers;

public partial class CreateBranchCommandHandler(IBranchesService branchesService, IMapper mapper, IRegionsService regionsService)
    : ICommandHandler<CreateBranchCommand, Branch>
{
    public async Task<Branch> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        var branchCreateDto = request.BranchCreateDto;

        var region = await regionsService.GetByIdAsync(branchCreateDto.RegionId, cancellationToken);
        if (region == null)
            throw new ArgumentException($"Region with ID {branchCreateDto.RegionId} does not exist.");

        var branch = mapper.Map<Branch>(branchCreateDto);
        branch.CreatedTime = DateTime.UtcNow.AddHours(5);
        branch.Code = await GenerateNextCodeAsync();
        branch.Id = await branchesService.GetAsync(null).MaxAsync(entity => entity.Id) + 1;

        var createdBranch = await branchesService.CreateAsync(branch, cancellationToken);

        if (createdBranch == null)
            throw new InvalidOperationException("Failed to create branch.");

        return createdBranch;
    }

    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await branchesService.GetAsync(null)
            .OrderByDescending(c => c!.Code)
            .Select(c => c!.Code)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard)) nextNumber = int.Parse(lastCard.Substring(2)) + 1;

        return $"B-{nextNumber:D4}";
    }

    [GeneratedRegex(@"^B-\d{4}$")]
    private static partial Regex MyRegex();
}