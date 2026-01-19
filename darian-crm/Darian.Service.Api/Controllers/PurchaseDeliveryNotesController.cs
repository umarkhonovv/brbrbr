using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.PurchaseDocuments;
using Darian.Service.Application.DTOs.PurchaseDocuments;
using Darian.Service.Application.Filter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PurchaseDeliveryNotesController(IPurchaseDeliveryNotesService purchaseOrdersService) : ControllerBase
{
    
    [HttpGet]
    public async Task<IActionResult> GetPurchaseOrders([FromQuery] PurchasesFilterModel filterModel, CancellationToken cancellationToken)
    {
        var purchaseOrders = await purchaseOrdersService.Get(filterModel, cancellationToken);
        return Ok(new Response
        {
            Data = purchaseOrders,
            Message = "Success",
            Code = 200
        });
    }
    
    [HttpPost]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] PurchaseDocumentCreateDto purchaseDocumentCreateDto, CancellationToken cancellationToken)
    {
        var createdPurchaseOrder = await purchaseOrdersService.CreateAsync(purchaseDocumentCreateDto, cancellationToken);
        if (createdPurchaseOrder == null)
        {
            return BadRequest(new Response
            {
                Message = "Failed to create purchase order",
                Code = 400
            });
        }
        
        return CreatedAtAction(nameof(GetPurchaseOrders), new { id = createdPurchaseOrder.Id }, new Response
        {
            Data = createdPurchaseOrder,
            Message = "Purchase order created successfully",
            Code = 201
        });
    }
    
    [HttpPatch]
    public async Task<IActionResult> UpdatePurchaseOrder([FromBody] PurchaseDocumentUpdateDto purchaseDocumentUpdateDto, CancellationToken cancellationToken)
    {
        var updatedPurchaseOrder = await purchaseOrdersService.UpdateAsync(purchaseDocumentUpdateDto, cancellationToken);
        if (updatedPurchaseOrder == null)
        {
            return NotFound(new Response
            {
                Message = "Purchase order not found",
                Code = 404
            });
        }
        
        return Ok(new Response
        {
            Data = updatedPurchaseOrder,
            Message = "Purchase order updated successfully",
            Code = 200
        });
    }
}