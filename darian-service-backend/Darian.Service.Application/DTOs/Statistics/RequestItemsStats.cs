namespace Darian.Service.Application.DTOs.Statistics;

public class RequestItemsStats
{
    public string? Brand { get; set; }
    
    public string? Group { get; set; }

    public string? Model { get; set; } = null!;

    public int RequestsQuantity { get; set; }
    
    public IEnumerable<RequestItemsStatLines> StatusLines { get; set; } = null!;
}

public class RequestItemsStatLines
{
    public string Status { get; set; } = null!;
    
    public int Quantity { get; set; }
}