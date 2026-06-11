namespace FixIt.Api.DTOs.Reports;

public class ReportFilterDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Days { get; set; } = 30;
}
