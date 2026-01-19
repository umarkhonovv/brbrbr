using Darian.Service.Application.Common.Assets;
using Darian.Service.Application.DTOs.Assets;
using Darian.Service.Domain.Entities.Assets;
using Darian.Service.Domain.Settings;
using Darian.Service.Infrastructure.Helpers;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using File = System.IO.File;

namespace Darian.Service.Infrastructure.Common.Assets.Services;

public class AssetService(IEntityRepositoryBase<Asset, ApplicationDbContext> assetRepository, IOptions<BotConfigurations> botConfigs) : IAssetService
{
    public async Task<Asset?> RemoveByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        // Retrieve the asset from the repository
        var asset = await assetRepository.Get(a => a.Key == key)
            .FirstOrDefaultAsync(cancellationToken);

        // Check if the asset exists
        if (asset is null)
            return null;

        // Determine the file path
        var filePath = Path.Combine(EnvironmentHelper.WebRootPath, asset.Path);

        // Delete the file if it exists
        if (File.Exists(filePath))
            File.Delete(filePath);

        // Remove the asset from the repository
        return await assetRepository.DeleteByIdAsync(asset.Id, cancellationToken: cancellationToken);
    }

    public async Task<List<Asset>> RetriveByIdsAsync(string keys, CancellationToken cancellationToken = default)
    {
        var keyList = keys.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var assets = await assetRepository.Get(a => keyList.Contains(a.Key))
            .ToListAsync(cancellationToken);

        if (assets == null || assets.Count == 0)
            throw new Exception("No assets found for the given keys");

        return assets!;
    }

    public Task<IAsyncEnumerable<Asset?>> RetrieveAllAsync(CancellationToken cancellationToken = default)
    {
        var assets = assetRepository.Get(asset => true);
        return Task.FromResult(assets.AsAsyncEnumerable());
    }

    public async Task<Asset?> RetriveByIdAsync(string key, CancellationToken cancellationToken)
    {
        var asset = await assetRepository.Get(a => a.Key == key)
            .FirstOrDefaultAsync(cancellationToken);
        
        return asset;
    }

    public async Task<Asset> UploadAsync(IFormFile file, AssetForCreationDto dto, CancellationToken cancellationToken)
    {
        // combining paths and create if not exists
        string rootPath = Path.Combine(EnvironmentHelper.WebRootPath, "Files");
        string assetsPath = Path.Combine(rootPath, "assets");

        // Ensure the directory exists
        if (!Directory.Exists(assetsPath))
            Directory.CreateDirectory(assetsPath);

        string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
        string filePath = Path.Combine(assetsPath, fileName);

        dto.Key = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var temp = assetRepository.Get(a => a.Key == dto.Key);
        var existingAsset = await temp.FirstOrDefaultAsync(cancellationToken);

        if (existingAsset != null)
        { 
            // If an asset with the same key exists, delete the old file
            string oldFilePath = Path.Combine(EnvironmentHelper.WebRootPath, existingAsset.Path);
            if (File.Exists(oldFilePath))
                File.Delete(oldFilePath);

            // Update the existing asset
            existingAsset.Path = Path.Combine("Files", "assets", fileName);
            existingAsset.Title = dto.Title;
            existingAsset.CreatedAt = DateTime.UtcNow;
            existingAsset.Extension = Path.GetExtension(file.FileName);
            
            await assetRepository.UpdateAsync(existingAsset, cancellationToken: cancellationToken);

            // Save the new file
            await using var fileStream =
                new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 8192, useAsync: true);
            await file.CopyToAsync(fileStream, cancellationToken);

            return existingAsset;
        }
        else
        {
            // If no asset with the same key exists, insert the new asset
            var newAsset = new Asset()
            {
                CreatedAt = DateTime.UtcNow,
                Path = Path.Combine("Files", "assets", fileName),
                Title = dto.Title,
                Key = dto.Key,
                Extension = Path.GetExtension(file.FileName)
            };

            var result = await assetRepository.CreateAsync(newAsset, cancellationToken: cancellationToken);

            // Save the new file
            await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 8192, useAsync: true);
            await file.CopyToAsync(fileStream, cancellationToken);
            return result!;
        }
    }

    public async Task<List<Asset>> UploadAsync(IFormFile[] files, AssetForCreationDto dto, CancellationToken cancellationToken = default)
    {
        var assets = new List<Asset>();

        // combining paths and create if not exists
        string rootPath = Path.Combine(EnvironmentHelper.WebRootPath, "Files");
        string assetsPath = Path.Combine(rootPath, "assets");

        // Ensure the directory exists
        if (!Directory.Exists(assetsPath))
            Directory.CreateDirectory(assetsPath);

        foreach (var file in files)
        {
            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(assetsPath, fileName);

            dto.Key = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            var newAsset = new Asset()
            {
                CreatedAt = DateTime.UtcNow,
                Path = Path.Combine("Files", "assets", fileName),
                Title = dto.Title,
                Key = dto.Key,
                Extension = Path.GetExtension(file.FileName)
            };

            var result = await assetRepository.CreateAsync(newAsset, cancellationToken: cancellationToken);

            // Save the new file
            await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 8192, useAsync: true);
            await file.CopyToAsync(fileStream, cancellationToken);

            assets.Add(result!);
        }

        return assets;
    }

    public async Task<Asset> UploadAsync(PhotoSize[] photoSizes,
        CancellationToken cancellationToken = default)
    {
        // Get the largest photo (last in the array is usually the highest resolution)
        var photo = photoSizes.LastOrDefault();

        var botClient = new TelegramBotClient(botConfigs.Value.BotToken);
        // Get the file info from Telegram using the photo's FileId
        var file = await botClient.GetFileAsync(photo!.FileId, cancellationToken: cancellationToken);
        var filePath = file.FilePath;
        var fileUrl = $"https://api.telegram.org/file/bot{botConfigs.Value.BotToken}/{filePath}";

        // Set up the directory paths
        var rootPath = Path.Combine(EnvironmentHelper.WebRootPath, "Files");
        var assetsPath = Path.Combine(rootPath, "assets");

        // Ensure the directory exists
        if (!Directory.Exists(assetsPath))
            Directory.CreateDirectory(assetsPath);

        // Generate a new file name
        var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(filePath);
        var fullFilePath = Path.Combine(assetsPath, fileName);


        // Download the file from Telegram
        using var httpClient = new HttpClient();
        var response = await httpClient.GetAsync(fileUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        // Save the file to disk
        await using (var fileStream = new FileStream(fullFilePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 8192, useAsync: true))
        {
            await response.Content.CopyToAsync(fileStream, cancellationToken);
        }

        // If no asset with the same key exists, insert a new asset
        var newAsset = new Asset
        {
            CreatedAt = DateTime.UtcNow,
            Path = Path.Combine("Files", "assets", fileName),
            Title = Guid.NewGuid().ToString("N"),
            Key = Guid.NewGuid().ToString("N"),
            Extension = Path.GetExtension(filePath)
        };

        var result = await assetRepository.CreateAsync(newAsset, cancellationToken: cancellationToken);
       
        
        return result!;
    }
}