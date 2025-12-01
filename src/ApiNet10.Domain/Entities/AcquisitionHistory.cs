namespace ApiNet10.Domain.Entities;

public class AcquisitionHistory
{
    public int Id { get; set; }
    
    public int AcquisitionId { get; set; }
    
    public decimal Budget { get; set; }
    
    public string Unit { get; set; } = string.Empty;
    
    public string ServiceType { get; set; } = string.Empty;
    
    public int Quantity { get; set; }
    
    public decimal UnitValue { get; set; }
    
    public decimal TotalValue { get; set; }
    
    public DateTime AcquisitionDate { get; set; }
    
    public string Provider { get; set; } = string.Empty;
    
    public string Documentation { get; set; } = string.Empty;
    
    public DateTime ChangeDate { get; set; }
    
    public string ChangeType { get; set; } = string.Empty; // Created, Updated, Deactivated
    
    // Navigation property
    public Acquisition Acquisition { get; set; } = null!;
}
