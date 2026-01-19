using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Darian.Service.Application.Helpers;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Helpers;

public partial class ExcelFileService(ApplicationDbContext applicationDbContext) : IExcelFileService
{
    public async Task<bool> ImportDataFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default)
    {
        if (excelFile is not { Length: > 0 })
            return false;

        await using var stream = excelFile.OpenReadStream();
        var workbook = new XLWorkbook(stream);

        if (workbook.Worksheets.Count == 0)
            throw new Exception("No worksheets found in the Excel file.");


        if (workbook.Worksheets.Count == 0)
            throw new Exception("No worksheets found in the Excel file.");

        foreach (var sheet in workbook.Worksheets)
        {
            switch (sheet.Name.Trim())
            {
                /*
                case "Ziffler":
                    ImportItemWarehouses(sheet);
                    break;
                    */

                /*case "Clients":
                    ImportClients(sheet);
                    break;*/

                /*case "Workers":
                    ImportWorkers(sheet);
                    break;*/

                /*case "Items":
                    ImportItems(sheet);
                    break;*/

                /*case "Branches":
                    ImportBranches(sheet);
                    break;*/

                /*case "Services":
                    ImportServices(sheet);
                    break;*/

                /*case "Users":
                    ImportUsers(sheet);
                    break;*/
            }
        }

        return true;
    }

    private void ImportItemWarehouses(IXLWorksheet sheet)
    {
        var items = applicationDbContext.Items
            .Include(item => item.Group)
            .Include(item => item.ItemModel)
            .Include(item => item.Brand).ToList();

        var itemWarehouses = new List<ItemWarehouse>();
        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var itemBrandName = row.Cell("A").GetString();
            var itemGroup = row.Cell("B").GetString();
            var model = row.Cell("C").GetString();
            var onHand = row.Cell("E").GetString();
            var batchNumber = row.Cell("G").GetString();

            var item = items.FirstOrDefault(x =>
                (string.IsNullOrWhiteSpace(model) ? x.ItemModel == null : x.ItemModel != null && x.ItemModel.Name.Trim().ToLower() == model.Trim().ToLower()) &&
                (string.IsNullOrWhiteSpace(itemGroup) ? x.Group == null : x.Group != null && x.Group.Name.Trim().ToLower() == itemGroup.Trim().ToLower()) &&
                (string.IsNullOrWhiteSpace(itemBrandName) ? x.Brand == null : x.Brand != null && x.Brand.Name.Trim().ToLower() == itemBrandName.Trim().ToLower())

            );

            
            if (item == null)
                continue;
            
            var itemWarehouse = new ItemWarehouse
            {
                ItemId = item.Id,
                WarehouseId = 1,
                OnHand = !string.IsNullOrWhiteSpace(onHand) ? decimal.Parse(onHand) : 0,
                BatchNumber = batchNumber,
                MinimumStock = 1
            };
            
            itemWarehouses.Add(itemWarehouse);
        }
        

        if (itemWarehouses.Count > 0)
        {
            
            //if itemWarehouses has duplicate itemId, sum their OnHand and distinct
            
            itemWarehouses = itemWarehouses
                .GroupBy(iw => iw.ItemId)
                .Select(g =>
                {
                    var first = g.First();
                    first.OnHand = g.Sum(x => x.OnHand);
                    return first;
                })
                .ToList();
            
            applicationDbContext.ItemWarehouses.AddRange(itemWarehouses);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No items found in the Excel file.");
    }

    private void ImportItems(IXLWorksheet sheet)
    {
        var itemBrands = applicationDbContext.ItemBrands.ToList();
        var itemGroups = applicationDbContext.ItemGroups.ToList();

        var items = new List<Item>();
        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var itemBrandName = row.Cell("A").GetString();
            var itemGroup = row.Cell("B").GetString();
            var model = row.Cell("C").GetString();
            var price = row.Cell("F").GetString();
            var serialNumber = row.Cell("G").GetString();
            var typeOfGood = row.Cell("D").GetString();
            var freon = row.Cell("H").GetString();

            var item = new Item
            {
                Code = GenerateNextCodeAsync(),
                ItemType = EItemType.Detail,
                BrandId = !string.IsNullOrWhiteSpace(itemBrandName)
                    ? itemBrands.FirstOrDefault(x => x.Name.Trim().Equals(itemBrandName.Trim(), StringComparison.OrdinalIgnoreCase))?.Id
                    : null,
                Model = model,
                Price = !string.IsNullOrWhiteSpace(price) ? decimal.Parse(price) : 0,
                Currency = ECurrency.UZS,
                MinQuantity = 1,
                CreatedTime = DateTimeOffset.UtcNow.AddHours(5),
                GroupId = !string.IsNullOrWhiteSpace(itemGroup)
                    ? itemGroups.FirstOrDefault(x => x.Name.Trim().Equals(itemGroup.Trim(), StringComparison.OrdinalIgnoreCase))?.Id
                    : null,
                SerialNumber = serialNumber,
                TypeOfGood = typeOfGood.Trim(),
                Freon = freon
            };

            items.Add(item);
        }

        if (items.Count > 0)
        {
            applicationDbContext.Items.AddRange(items);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No items found in the Excel file.");
    }

    private void ImportClients(IXLWorksheet sheet)
    {
        var clients = new List<Client>();

        foreach (var row in sheet.RowsUsed().Skip(1)) // Assuming first row is header
        {
            var client = new Client
            {
                Id = int.Parse(row.Cell("A").GetString()),
                CardCode = row.Cell("B").GetString(),
                CardName = row.Cell("C").GetString(),
                PhoneNumber = row.Cell("D").GetString(),
                PhoneNumber1 = row.Cell("E").GetString().Trim() != "" ? row.Cell("E").GetString() : null,
                PhoneNumber2 = row.Cell("F").GetString().Trim() != "" ? row.Cell("F").GetString() : null,
                PhoneNumber3 = row.Cell("G").GetString().Trim() != "" ? row.Cell("G").GetString() : null,
                Address = row.Cell("H").GetString(),
                GroupId = int.Parse(row.Cell("I").GetString()),
                CreatedTime = DateTimeOffset.UtcNow.AddHours(5),
                DistrictId = int.Parse(row.Cell("O").GetString()),
                RegionId = int.Parse(row.Cell("P").GetString()),
                VillageId = row.Cell("Q").GetString() != "" ? int.Parse(row.Cell("Q").GetString()) : null
            };
            clients.Add(client);
        }

        if (clients.Count > 0)
        {
            applicationDbContext.Clients.AddRange(clients);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No clients found in the Excel file.");
    }


    private void ImportBranches(IXLWorksheet sheet)
    {
        var branches = new List<Branch>();
        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var branch = new Branch
            {
                Id = int.Parse(row.Cell("A").GetString()),
                Code = row.Cell("B").GetString(),
                Name = row.Cell("C").GetString(),
                Address = row.Cell("D").GetString(),
                RegionId = int.Parse(row.Cell("E").GetString()),
                Manager = row.Cell("F").GetString(),
            };
            branches.Add(branch);
        }

        if (branches.Count > 0)
        {
            applicationDbContext.Branches.AddRange(branches);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No branches found in the Excel file.");
    }

    private void ImportWorkers(IXLWorksheet sheet)
    {
        var workers = new List<Worker>();
        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var worker = new Worker()
            {
                Id = int.Parse(row.Cell("A").GetString()),
                Code = row.Cell("B").GetString(),
                Name = row.Cell("C").GetString(),
                PhoneNumber = row.Cell("D").GetString(),
                GroupId = int.Parse(row.Cell("E").GetString()),
                BranchId = int.Parse(row.Cell("F").GetString()),
                CreatedTime = DateTimeOffset.UtcNow.AddHours(5),
            };
            workers.Add(worker);
        }

        if (workers.Count > 0)
        {
            applicationDbContext.Workers.AddRange(workers);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No branches found in the Excel file.");
    }

    private void ImportServices(IXLWorksheet sheet)
    {
        var services = new List<ServiceEntity>();

        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var service = new ServiceEntity()
            {
                Id = int.Parse(row.Cell("A").GetString()),
                Code = row.Cell("B").GetString(),
                Name = row.Cell("C").GetString(),
                ServiceTypeId = int.Parse(row.Cell("D").GetString()),
                ServiceGroupId = int.Parse(row.Cell("E").GetString()),
                CreatedTime = DateTimeOffset.UtcNow.AddHours(5)
            };

            services.Add(service);
        }

        if (services.Count > 0)
        {
            applicationDbContext.Services.AddRange(services);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No services found in the Excel file.");
    }

    private void ImportUsers(IXLWorksheet sheet)
    {
        var users = new List<User>();
        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var user = new User
            {
                Id = int.Parse(row.Cell("A").GetString()),
                FirstName = row.Cell("B").GetString(),
                LastName = row.Cell("C").GetString(),
                Email = row.Cell("D").GetString(),
                PhoneNumber = row.Cell("E").GetString(),
                RoleId = int.Parse(row.Cell("F").GetString()),
                StatusId = int.Parse(row.Cell("G").GetString()),
                BranchId = row.Cell("H").GetString() != "" ? int.Parse(row.Cell("H").GetString()) : null,
                UserName = row.Cell("I").GetString(),
                Password = row.Cell("J").GetString(),
                CreatedTime = DateTimeOffset.UtcNow.AddHours(5),
            };
            users.Add(user);
        }

        if (users.Count > 0)
        {
            applicationDbContext.Users.AddRange(users);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No users found in the Excel file.");
    }

    private void ImportRequests(IXLWorksheet sheet)
    {
        var requests = new List<ClientRequest>();
        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var request = new ClientRequest
            {
                Id = int.Parse(row.Cell("A").GetString()),
                RequestTypeId = int.Parse(row.Cell("B").GetString()),
                RequestStatusId = int.Parse(row.Cell("C").GetString()),
                ClientId = int.Parse(row.Cell("D").GetString()),
                ServiceId = int.Parse(row.Cell("E").GetString()),
                BranchId = int.Parse(row.Cell("F").GetString()),
                Description = row.Cell("G").GetString(),
                Phone1 = row.Cell("H").GetString(),
                WorkerId = int.Parse(row.Cell("I").GetString()),
                DocDate = DateOnly.FromDateTime(DateTime.Parse(row.Cell("J").GetString())),
                DueDate = DateOnly.FromDateTime(DateTime.Parse(row.Cell("K").GetString())),
                IsDelivery = bool.Parse(row.Cell("L").GetString()),
                IsUrgent = bool.Parse(row.Cell("M").GetString()),
                SaleDate = DateOnly.FromDateTime(DateTime.Parse(row.Cell("N").GetString())),
                /*ItemName = row.Cell("O").GetString(),
                Brand = row.Cell("P").GetString(),
                Model = row.Cell("Q").GetString(),*/
                SerialNumber = row.Cell("R").GetString(),
                CreatedTime = DateTimeOffset.UtcNow.AddHours(5)
            };
            requests.Add(request);
        }

        if (requests.Count > 0)
        {
            applicationDbContext.ClientRequests.AddRange(requests);
            applicationDbContext.SaveChanges();
        }
        else
            throw new Exception("No requests found in the Excel file.");
    }

    private string GenerateNextCodeAsync()
    {
        var lastCard = applicationDbContext.Items.AsQueryable()
            .OrderByDescending(c => c.Code)
            .Select(c => c.Code)
            .FirstOrDefault();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
            nextNumber = int.Parse(lastCard.Substring(2)) + 1;

        return $"T-{nextNumber:D5}"; // <-- pad to 5 digits
    }

    [GeneratedRegex(@"^T-\d{5}$")] // <-- match 5 digits
    private static partial Regex MyRegex();

}