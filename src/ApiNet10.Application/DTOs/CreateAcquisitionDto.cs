namespace ApiNet10.Application.DTOs;

public class CreateAcquisitionDto
{
    public decimal Budget { get; set; }
    
    public string Unit { get; set; } = string.Empty;
    
    public string ServiceType { get; set; } = string.Empty;
    
    public int Quantity { get; set; }
    
    public decimal UnitValue { get; set; }
    
    public DateTime AcquisitionDate { get; set; }
    
    public string Provider { get; set; } = string.Empty;
    
    public string Documentation { get; set; } = string.Empty;
}
