namespace RoomLedger.Domain.Entities;

public class PoolMonthlyMember : BaseEntity
{
    public int GroupId { get; set; }
    public string PeriodMonth { get; set; } = default!; // Format: yyyy-MM
    public int GroupMemberId { get; set; }
    public int UserId { get; set; }
    public bool IsActiveForMonth { get; set; } = true;
    public decimal BaseShare { get; set; }
    public decimal AdditionalShare { get; set; }
    public int? UpdatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
