using AutoMapper;
using Darian.Service.Application.Common.Clients.Queries;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Clients.QueryHandlers;

public class GetClientsQueryHandler(IClientsService clientsService, IMapper mapper) : IQueryHandler<GetClientsQuery, ClientGetDto>
{
    public async Task<ClientGetDto> Handle(GetClientsQuery request, CancellationToken cancellationToken)
    {
        //var clientsCount = clientsService.Get(x => true, new ClientsFilterModel { PageSize = int.MaxValue }).Count();

        //var clients = await clientsService.Get(null, request.FilterModel).ToListAsync(cancellationToken);
        //var lines = mapper.Map<List<ClientGetLines>>(clients);

        var query = clientsService
            .Get()
            .Include(entity => entity.Region)
            .Include(entity => entity.Village)
            .Include(entity => entity.District)
            .AsQueryable();

        if (request.FilterModel.GroupId is not null)
            query = query.Where(entity => entity.GroupId == request.FilterModel.GroupId);

        if (request.FilterModel.CardType is not null)
            query = query.Where(entity => entity.CardType == request.FilterModel.CardType);

        if (request.FilterModel.CardName is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.CardName, $"%{request.FilterModel.CardName}%"));

        if (request.FilterModel.PhoneNumber is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.PhoneNumber, $"%{request.FilterModel.PhoneNumber}%")
                || EF.Functions.ILike(entity.PhoneNumber1, $"%{request.FilterModel.PhoneNumber}%")
                || EF.Functions.ILike(entity.PhoneNumber2, $"%{request.FilterModel.PhoneNumber}%")
                || EF.Functions.ILike(entity.PhoneNumber3, $"%{request.FilterModel.PhoneNumber}%"));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Keyword))
        {
            var keyword = request.FilterModel.Keyword;
            query = query.Where(c =>
                c.CardName.ToLower().Contains(keyword.ToLower()) ||
                c.CardCode.ToLower().Contains(keyword.ToLower()) ||
                c.PhoneNumber.ToLower().Contains(keyword.ToLower()));
        }

        var lines = await query
            .OrderByDescending(entity => entity.CardCode)
            .Skip(request.FilterModel.Skip * request.FilterModel.PageSize)
            .Take(request.FilterModel.PageSize)
            .ToListAsync();

        return new ClientGetDto
        {
            Count = await query.CountAsync(),
            Clients = mapper.Map<List<ClientGetLines>>(lines),
        };
    }
}