using System;

namespace MaverickBank.Model.DTOs
{
    public class TransactionResponseDto
    {
        internal int? ToAccountId;

        public int TransactionId { get; set; }

        public string FromAccountNumber { get; set; }

        public string ToAccountNumber { get; set; }

        public string TransactionType { get; set; }

        public decimal Amount { get; set; }

        public string Remarks { get; set; }

        public DateTime TransactionDate { get; set; }
        public int FromAccountId { get; internal set; }
        public int BalanceAfterTransaction { get; internal set; }
    }
}
