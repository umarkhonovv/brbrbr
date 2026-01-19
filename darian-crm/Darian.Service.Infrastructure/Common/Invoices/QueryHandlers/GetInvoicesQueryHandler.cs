using AutoMapper;
using Darian.Service.Application.Common.Invoices.Queries;
using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Application.DTOs.Invoices;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Invoices.QueryHandlers;

public class GetInvoicesQueryHandler(IInvoicesService invoicesService, IMapper mapper) : IQueryHandler<GetInvoicesQuery, List<InvoiceGetDto>>
{
    public async Task<List<InvoiceGetDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var result = invoicesService.Get(/*entity => entity.IsCanceled == false*/);

        if (request.Filter.Id is not null)
            result = result.Where(entity => entity!.Id == request.Filter.Id);

        if (request.Filter.StatusId is not null)
            result = result.Where(entity => entity!.InvoiceStatusId == request.Filter.StatusId);

        if (request.Filter.IsCanceled is not null)
            result = result.Where(entity => entity!.IsCanceled == request.Filter.IsCanceled);

        if (request.Filter.DocStatus is not null)
            result = result.Where(entity => entity!.DocStatus == request.Filter.DocStatus);

        result = result.OrderByDescending(x => x!.Id).Skip(request.Filter.Skip).Take(request.Filter.PageSize);

        var data = await result.ToListAsync(cancellationToken) ?? [];

        return mapper.Map<List<InvoiceGetDto>>(data);
    }
}