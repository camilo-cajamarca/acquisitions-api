namespace ApiNet10.Domain.Common;

public class AcquisitionFilterParams
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? Unit { get; set; }
    public string? ServiceType { get; set; }
    public string? Provider { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
