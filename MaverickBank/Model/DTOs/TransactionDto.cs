public class TransactionDto
{
    public int AccountId { get; set; }
    public string TransactionType { get; set; } // "Deposit", "Withdraw", "Transfer"
    public decimal Amount { get; set; }
    public long? TargetAccountNumber { get; set; } // Only for transfers
    public string Remarks { get; set; }
}
