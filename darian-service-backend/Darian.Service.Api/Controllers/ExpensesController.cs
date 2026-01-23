using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Expenses.Commands;
using Darian.Service.Application.Common.Expenses.Queries;
using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ExpensesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetExpenses([FromQuery] ExpensesFilterModel filterModel, CancellationToken cancellationToken)
        {
            var query = new GetExpensesQuery(filterModel);
            var result = await mediator.Send(query, cancellationToken);

            return Ok(new Response
            {
                Code = 200,
                Message = "Success",
                Data = result
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] ExpenseCreateDto expenseCreateDto, CancellationToken cancellationToken)
        {
            var command = new CreateExpenseCommand(expenseCreateDto);
            var result = await mediator.Send(command, cancellationToken);

            return CreatedAtAction(nameof(GetExpenses), new { id = result.Id }, new Response
            {
                Code = 201,
                Message = "Success",
                Data = result
            });
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateExpense([FromBody] ExpenseUpdateDto expenseUpdateDto, CancellationToken cancellationToken)
        {
            var command = new UpdateExpenseCommand(expenseUpdateDto);
            var result = await mediator.Send(command, cancellationToken);

            return Ok(new Response
            {
                Code = 200,
                Message = "Success",
                Data = result
            });
        }

    }
}

