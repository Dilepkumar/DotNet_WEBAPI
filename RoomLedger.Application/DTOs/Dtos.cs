using System.ComponentModel.DataAnnotations;

namespace RoomLedger.Application.DTOs;
public record RegisterDto(
    [Required, MinLength(2)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, RegularExpression(@"^(\+91[\s-]?)?[6-9]\d{9}$", ErrorMessage = "Invalid Indian mobile number")]
    string Phone,
    [Required, MinLength(8)] string Password,
    string? RoomInviteCode = null);

public record VerifyOtpDto(string Email, string Code);
public record RequestOtpDto(string Email, string? Purpose = null);
public record LoginDto(
    [Required] string Identifier,
    [Required] string Password);
public record CreateGroupDto(string GroupName, decimal MonthlyPoolTarget, string? Address = null);
public record JoinGroupDto(string Code);
public record BillDto(string BillName, decimal Amount, DateOnly BillingMonth, int DueDayOfMonth, bool PayFromPool = false);
public record ContributeDto(
    decimal Amount,
    string? TransactionRef = null,
    string? Message = null,
    List<int>? MemberUserIds = null,
    string? Mode = null,
    bool AutoApprove = false,
    string? PeriodMonth = null);
public record PoolItemDto(int? CategoryId, string ItemName, decimal Amount, decimal? Quantity = 1);
public record PoolExpenseDto(
    string Description, 
    string ExpenseDate, 
    List<PoolItemDto> Items,
    string?Category = null,
    string? ReceiptUrl = null,
    int? PaidByUserId = null,
    string? PayerType = null,
    List<string>? SharedMemberIds = null,
    bool RecordInBills = false);
public record SettleUpDto(int PayeeId, decimal Amount, string? TransactionRef);
public record FlexibleSettleDto(int? PayeeId, int? ToUserId, decimal Amount, string? TransactionRef, string? Note, int? PayerId = null, int? FromUserId = null);
public record TransferDto(int FromUserId, int ToUserId, decimal Amount);
public record DebtPairDto(int DebtorId, int CreditorId, decimal Amount);
public record GenerateSplitsDto(string BillingMonth);
public record VoidDto(string Reason);
public record EditIouDto(string Description, decimal Amount, string? Reason);
public record EditPoolExpenseDto(
    string Description,
    decimal? Amount = null,
    string? ExpenseDate = null,
    string? Category = null,
    List<PoolItemDto>? Items = null,
    string? ReceiptUrl = null,
    string? Reason = null,
    int? PaidByUserId = null,
    string? PayerType = null);
public record IouParticipantDto(int UserId, decimal? ShareAmount);   // null = equal share
public record IouExpenseDto(string Description, decimal Amount, List<IouParticipantDto> Participants, string? ExpenseDate);
public record FlexibleIouExpenseDto(string Description, decimal Amount, List<IouParticipantDto>? Participants, List<string>? SharedWith, string? ExpenseDate);
public record IouItemInputDto(string ItemName, decimal Amount, List<int> EaterUserIds);
public record IouItemizedDto(string Description, decimal Amount, string? ExpenseDate, List<IouItemInputDto> Items);

public record DashboardCategoryDto(
    int? CategoryId,
    string CategoryName,
    string Icon,
    decimal TotalAmount,
    int ItemCount,
    double Percentage);

public record DashboardExpenseItemDto(
    string ItemName,
    decimal Amount,
    decimal Quantity = 1);

public record DashboardExpenseDto(
    int Id,
    string Description,
    decimal TotalAmount,
    string ExpenseDate,
    string? PaidByName,
    string? PayerType,
    string? ReceiptUrl,
    List<DashboardExpenseItemDto> Items,
    string? RecordedByName = null,
    bool IsReimbursed = true);

public record MonthlyTrendDto(string Month, decimal TotalAmount, double Percentage);

public record DashboardItemBreakdownDto(
    string ItemName,
    string CategoryName,
    decimal TotalAmount,
    int Count,
    double Percentage);

public record DashboardIouDebtDto(
    int DebtorId,
    string DebtorName,
    int CreditorId,
    string CreditorName,
    decimal Amount,
    string? CreditorUpiId);

public record DashboardCategorySliceDto(
    string CategoryName,
    string Icon,
    decimal TotalAmount,
    double Percentage,
    int ItemCount = 0);

public record DashboardMonthlyCategoryDto(
    string Month,
    string MonthKey,
    decimal TotalAmount,
    List<DashboardCategorySliceDto> Categories);

public record DashboardItemSliceDto(
    string ItemName,
    string CategoryName,
    decimal TotalAmount,
    decimal Quantity,
    int Count,
    double Percentage);

public record DashboardMonthlyItemDto(
    string Month,
    string MonthKey,
    decimal TotalAmount,
    List<DashboardItemSliceDto> Items);

public record DashboardDto(
    string GroupName,
    string? GroupAddress,
    int MemberCount,
    decimal MonthlyPoolTarget,
    decimal PoolBalance,
    decimal PoolSpentThisMonth,
    double PoolRemainingPercentage,
    int PendingBillsCount,
    decimal UnpaidBillTotal,
    decimal OutstandingIouDebt,
    decimal OutstandingIouCredit,
    int UnreadNotifications,
    List<UpcomingBillDto> UpcomingBills,
    List<DashboardCategoryDto> CategoryBreakdown,
    List<DashboardItemBreakdownDto> ItemBreakdown,
    List<MonthlyTrendDto> MonthlyTrends,
    List<DashboardExpenseDto> RecentExpenses,
    List<DashboardIouDebtDto> IouDebts,
    List<DashboardMonthlyCategoryDto>? MonthlyCategories = null,
    List<DashboardMonthlyItemDto>? MonthlyItems = null,
    List<DashboardCategoryDto>? AllTimeCategories = null,
    List<DashboardItemBreakdownDto>? AllTimeItems = null,
    decimal AllTimePoolSpent = 0m,
    List<string>? AvailableMonths = null);

public record UpcomingBillDto(string BillName, decimal ShareAmount, int DueDay, bool IsPaid);
public record NotificationDto(int Id, string Title, string Message, string Type, bool IsRead, DateTime CreatedAt);
public record ApproveContributionDto(string? Note);
public record RejectContributionDto(string Reason);
public record EditPoolContributionDto(
    decimal Amount,
    string? ContributedOn = null,
    string? Message = null,
    string? Reason = null);
public record SetSharesDto(List<MemberShareDto> Shares);
public record MemberShareDto(int? UserId, string? AliasName, decimal MonthlyShare);
public record SetTargetDto(
    decimal MonthlyPoolTarget,
    string? PeriodMonth = null,
    List<int>? ActiveGroupMemberIds = null);
public record SetMonthlyMemberStatusDto(
    string PeriodMonth,
    bool IsActive);
public record AdditionalPoolPaymentDto(
    string PeriodMonth,
    decimal Amount,
    string? Message = null);
public record ReimburseOutOfPocketDto(int? TargetUserId = null, int? ExpenseId = null, string? Mode = "cash");
public record ForgotPasswordDto([Required, EmailAddress] string Email);
public record ResetPasswordDto(
    [Required, EmailAddress] string Email,
    [Required] string Code,
    [Required, MinLength(8)] string NewPassword);
public record UpdateProfileDto(
    [Required, MinLength(2)] string FullName,
    DateTime? DateOfBirth,
    string? Gender,
    string? Phone = null,
    string? UpiId = null);
public record ChangePasswordDto(
    [Required] string CurrentPassword,
    [Required, MinLength(8)] string NewPassword);
public record PushSubscriptionDto(string Endpoint, PushKeysDto Keys);
public record PushKeysDto(string P256dh, string Auth);

// ───────────────────── ELECTRICITY MONITORING DTOs ─────────────────────
public record CreateElectricityAccountDto(
    [Required] int GroupId,
    [Required] string BillerId,
    string? ConsumerNumber,
    [Required] Dictionary<string, string> CustomerParameters,
    int? ExpectedBillDayOfMonth = null);

public record UpdateElectricityAccountDto(
    int? ExpectedBillDayOfMonth = null,
    bool? IsActive = null);

public record ElectricityAccountDto(
    int Id,
    int ElectricityAccountId,
    int GroupId,
    string BillerId,
    string BillerName,
    string ConsumerNumber,
    Dictionary<string, string> CustomerParameters,
    string? CustomerName,
    int CreatedByUserId,
    bool IsActive,
    int? ExpectedBillDayOfMonth,
    DateTime? EstimatedNextBillDate,
    string MonitoringStatus,
    DateTime? LastCheckedAt,
    DateTime? NextCheckAt,
    string? LastCheckStatus,
    string? LastCheckMessage,
    int ManualChecksTodayCount,
    int RemainingManualChecksToday,
    DateTime CreatedAt,
    ElectricityBillDto? LatestBill);

public record ElectricityBillDto(
    int Id,
    int ElectricityBillId,
    int ElectricityAccountId,
    int GroupId,
    string BillerId,
    string BillerName,
    string ConsumerNumber,
    string? CustomerName,
    string? BillNumber,
    DateTime? BillDate,
    string? BillPeriod,
    DateTime? DueDate,
    decimal BillAmount,
    decimal ACDAmount,
    decimal Arrears,
    decimal LateFee,
    decimal TotalAmount,
    string? ProviderReference,
    string FetchSource,
    bool IsSplitCreated,
    DateTime CreatedAt,
    bool IsPaidAtProvider = false,
    DateTime? PaidAtProviderDate = null);

public record ElectricityMonitoringStatusDto(
    int AccountId,
    int ElectricityAccountId,
    string BillerName,
    string ConsumerNumber,
    string MonitoringStatus,
    DateTime? LastCheckedAt,
    DateTime? NextCheckAt,
    string? LastCheckStatus,
    string? LastCheckMessage,
    int ManualChecksTodayCount,
    int RemainingManualChecksToday,
    bool CanManualCheck,
    List<ElectricityCheckLogDto> RecentLogs);

public record ElectricityCheckLogDto(
    int Id,
    int ElectricityCheckLogId,
    string CheckType,
    string Status,
    string? Message,
    DateTime CheckedAt);

public record ElectricitySplitItemDto(
    int UserId,
    string UserName,
    decimal ShareAmount,
    bool IsPaid,
    DateTime? PaidAt,
    int? SplitId = null);

public record NotifyPaymentDto(
    int? AdminUserId = null,
    string? UpiId = null,
    string? Note = null);

public record ElectricityBillSplitsDto(
    int BillId,
    string? BillNumber,
    string? BillPeriod,
    decimal TotalAmount,
    DateTime? DueDate,
    List<ElectricitySplitItemDto> Splits);

public record ElectricityBillerInfo(string Id, string Name, string State, string Coverage);

public record ElectricityCustomerParam(
    string ParamId,
    string ParamName,
    string DataType,
    bool IsOptional,
    int? MinLength,
    int? MaxLength,
    string? Regex,
    string? Hint);

public record ElectricityBillerDetailDto(
    string BillerId,
    string BillerName,
    string Category,
    string State,
    List<ElectricityCustomerParam> CustomerParams);
