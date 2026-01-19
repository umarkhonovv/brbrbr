using Darian.Service.Application.DTOs.Assets;
using Darian.Service.Domain.Entities.Assets;
using Microsoft.AspNetCore.Http;
using Telegram.Bot.Types;

namespace Darian.Service.Application.Common.Assets;

public interface IAssetService
{
    public Task<Asset?> RetriveByIdAsync(string key,CancellationToken cancellationToken = default);

    public Task<List<Asset>> RetriveByIdsAsync(string key, CancellationToken cancellationToken = default);

    
    public Task<IAsyncEnumerable<Asset?>> RetrieveAllAsync(CancellationToken cancellationToken = default);
    
    public Task<Asset?> RemoveByKeyAsync(string key, CancellationToken cancellationToken = default);
    
    public Task<Asset> UploadAsync(IFormFile file, AssetForCreationDto dto, CancellationToken cancellationToken = default);

    public Task<List<Asset>> UploadAsync(IFormFile[] files, AssetForCreationDto dto, CancellationToken cancellationToken = default);

    public Task<Asset> UploadAsync(PhotoSize[] photoSizes, CancellationToken cancellationToken = default);

}
