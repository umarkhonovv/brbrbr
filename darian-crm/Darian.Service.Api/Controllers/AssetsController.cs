using System.ComponentModel.DataAnnotations;
using Darian.Service.Application.Common.Assets;
using Darian.Service.Application.DTOs.Assets;
using Darian.Service.Infrastructure.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssetsController(IAssetService assetService) : ControllerBase
{
    [Authorize]
    [HttpPost("upload")]
    public async Task<IActionResult> PostAsync(
        [Required(ErrorMessage = "Please, select file ...")]
        IFormFile file,
        [FromForm] AssetForCreationDto dto)
    {
        var result = await assetService.UploadAsync(file, dto, HttpContext.RequestAborted);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("upload-mutiple")]
    public async Task<IActionResult> PostAsync(
        [Required(ErrorMessage = "Please, select file ...")]
        IFormFile[] file,
        [FromForm] AssetForCreationDto dto)
    {
        var result = await assetService.UploadAsync(file, dto, HttpContext.RequestAborted);
        return Ok(result);
    }

    [HttpPost("telegram/upload")]
    public async Task<IActionResult> PostPhotoAsync([FromBody] PhotoSize[] photoSizes, CancellationToken cancellationToken)
    {
        var result = await assetService.UploadAsync(photoSizes, cancellationToken);
        return Ok(result);
    }

    
    [Authorize]    
    [HttpGet("download/{key}")]
    public async Task<IActionResult> GetAsync([FromRoute] string key, CancellationToken cancellationToken)
    {
        var asset = await assetService.RetriveByIdAsync(key, cancellationToken);

        if (asset is null)
            return NotFound("Asset not found");
        
        var filePath = Path.Combine(EnvironmentHelper.WebRootPath, asset.Path.Replace('/', Path.DirectorySeparatorChar));

        if (!System.IO.File.Exists(filePath))
            return Ok("File not found");
        

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath, cancellationToken);
        var fileName = Path.GetFileName(filePath); 

        Response.Headers.ContentDisposition = $"attachment; filename=\"{fileName}\"";
        
        // Return file as an attachment to prompt download
        return File(fileBytes, "application/octet-stream", fileName);
    }
    
    [Authorize]
    [HttpGet("{key}")]
    public async Task<IActionResult> GetByKeyAsync(string key)
        => Ok(await assetService.RetriveByIdAsync(key));

    [Authorize, HttpGet("multiple/{keys}")]
    public async Task<IActionResult> GetByKeysAsync([FromRoute] string keys)
        => Ok(await assetService.RetriveByIdsAsync(keys));

    
    [Authorize] 
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
        => Ok(await assetService.RetrieveAllAsync());
    
    [Authorize]
    [HttpDelete("{key}")]
    public async Task<IActionResult> DeleteAsync(string key)
        => Ok(await assetService.RemoveByKeyAsync(key));
}