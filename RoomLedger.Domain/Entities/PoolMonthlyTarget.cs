namespace RoomLedger.Domain.Entities;

public class PoolMonthlyTarget : BaseEntity
{
    public int GroupId { get; set; }
    public string PeriodMonth { get; set; } = default!; // Format: yyyy-MM
    public decimal BaseTarget { get; set; }
    public decimal AdditionalTarget { get; set; }
    public int? UpdatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
