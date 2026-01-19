namespace Darian.Service.Domain.Entities.Statistics;

public class WorkerStat
{
    public int Requests { get; set; }
    
    public int InventoryTransfers { get; set; }
    
    public int WriteOffs { get; set; }
}