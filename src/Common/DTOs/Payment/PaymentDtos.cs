namespace Common.DTOs.Payment;

public record TopUpRequest(Guid WalletId, decimal Amount, string? ProcessId = null);

public record WithdrawRequest(Guid WalletId, decimal Amount, string? ProcessId = null);

public record TransferRequest(Guid SourceWalletId, Guid TargetWalletId, decimal Amount, string? ProcessId = null);

public record TransactionDto(
    Guid Id,
    string? ProcessId,
    string Type,
    Guid? SourceWalletId,
    Guid? TargetWalletId,
    decimal Amount,
    string Status,
    string? FailReason,
    DateTime CreatedAt,
    DateTime? CompletedAt);

public record WorkflowPayload(
    Guid TransactionId,
    string ProcessId,
    string Type,
    Guid? SourceWalletId,
    Guid? TargetWalletId,
    decimal Amount,
    string Status,
    string? FailReason);
