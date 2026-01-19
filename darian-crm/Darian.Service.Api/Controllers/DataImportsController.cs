using Darian.Service.Application.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataImportsController(IExcelFileService excelFileService) : ControllerBase
{
    

    [HttpPost("import")]
    public async Task<IActionResult> ImportDataFromExcel(IFormFile excelFile, CancellationToken cancellationToken)
    {
        if (excelFile.Length == 0)
            return BadRequest(new { Message = "No file provided." });
        

        var result = await excelFileService.ImportDataFromExcelAsync(excelFile, cancellationToken);
       
        return result ? Ok(new { Message = "Data imported successfully." }) : StatusCode(500, new { Message = "Failed to import data." });
    }
    
}