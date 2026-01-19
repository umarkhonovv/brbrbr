namespace Darian.Service.Persistence.Repositories.Interface;

public interface IRepositoryBase
{
    Task<TEntity?> GetAsync<TEntity>(string endpoint, CancellationToken cancellationToken);

    Task<List<TEntity>> GetAllAsync<TEntity>(string endpoint, CancellationToken cancellationToken);

    Task<TEntity> PostAsync<TEntity>(TEntity entity, string endpoint, CancellationToken cancellationToken);

    Task<bool> PostAsync(string payload, string endpoint, CancellationToken cancellationToken);

    Task<string?> GetCurrencyRateAsync(string endpoint, string payload, CancellationToken cancellationToken);
    
    Task<List<TEntity>> GetFromHanaAsync<TEntity>(string path, CancellationToken cancellationToken = default);

    Task<List<TEntity>> GetFromHanaWithoutPaginationAsync<TEntity>(string path, CancellationToken cancellationToken = default);
    
    Task<TEntity> PatchAsync<TEntity>(TEntity entity, string endpoint, CancellationToken cancellationToken);

    Task<bool> PatchAsync(string payload, string endpoint, CancellationToken cancellationToken);
    
    Task<bool> DeleteAsync(string endpoint, CancellationToken cancellationToken);
    
    Task<bool> SendBatchRequestAsync(string payload, CancellationToken cancellationToken = default);
}