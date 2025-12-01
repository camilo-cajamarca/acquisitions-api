namespace ApiNet10.Domain.Entities;

public class Acquisition
{
    public int Id { get; set; }
    
    public decimal Budget { get; set; }
    
    public string Unit { get; set; } = string.Empty;
    
    public string ServiceType { get; set; } = string.Empty;
    
    public int Quantity { get; set; }
    
    public decimal UnitValue { get; set; }
    
    public decimal TotalValue { get; set; }
    
    public DateTime AcquisitionDate { get; set; }
    
    public string Provider { get; set; } = string.Empty;
    
    public string Documentation { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    // Navigation property
    public ICollection<AcquisitionHistory> History { get; set; } = new List<AcquisitionHistory>();
}
