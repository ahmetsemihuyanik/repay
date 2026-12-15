namespace Common.DTOs.Wallet;

public record CreateWalletRequest(Guid UserId, string Name, string Currency = "TRY");

public record WalletDto(Guid Id, Guid UserId, string AccountNo, string Name, string Currency, decimal Balance, string Status);

public record BalanceOperationRequest(Guid WalletId, decimal Amount, Guid TransactionId);
