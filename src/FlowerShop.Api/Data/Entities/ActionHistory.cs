namespace FlowerShop.Api.Data.Entities;

public class ActionHistory
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public int? RecordId { get; set; }
    public string? Details { get; set; }
    public DateTime ActionTime { get; set; }

    public Employee? Employee { get; set; }
}