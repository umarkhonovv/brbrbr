using Microsoft.AspNetCore.Http;

namespace Darian.Service.Application.Helpers;

public interface IExcelFileService
{
    Task<bool> ImportDataFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default);
    
    //Task<bool> ImportClientsFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default);
    
    /*Task<bool> ImportBranchesFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default);
    
    Task<bool> ImportItemsFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default);
    
    Task<bool> ImportUsersFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default);
    
    Task<bool> ImportRequestsFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default);*/
}