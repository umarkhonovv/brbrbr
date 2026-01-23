using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Cars.Commands;
using Darian.Service.Application.Common.Cars.Queries;
using Darian.Service.Application.DTOs.Cars;
using Darian.Service.Application.Filter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CarsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCars([FromQuery] CarsFilterModel filterModel, CancellationToken cancellationToken)
        {
            var query = new GetCarsQuery(filterModel);
            var result = await mediator.Send(query, cancellationToken);
            return Ok(new Response
            {
                Code = 200,
                Message = "Success",
                Data = result
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateCar([FromBody] CarCreateDto carCreateDto, CancellationToken cancellationToken)
        {
            var command = new CreateCarCommand(carCreateDto);
            var result = await mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetCars), new { id = result.Id }, new Response()
            {
                Code = 201,
                Message = "Success",
                Data = result
            });
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateCar([FromBody] CarUpdateDto carUpdateDto, CancellationToken cancellationToken)
        {
            var command = new UpdateCarCommand(carUpdateDto);
            var result = await mediator.Send(command, cancellationToken);
            return Ok(new Response
            {
                Code = 200,
                Message = "Success",
                Data = result
            });
        }

        //[HttpDelete("{id:long}")]
        //public async ValueTask<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        //{
        //    var command = new DeleteCarCommand(id);
        //    var data = await mediator.Send(command, cancellationToken);

        //    return Ok(new Response(data));
        //}
    }
}
