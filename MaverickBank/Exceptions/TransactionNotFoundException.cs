using System;

namespace MaverickBank.Exceptions
{
    public class TransactionNotFoundException : ApplicationException
    {
        public TransactionNotFoundException(string message) : base(message)
        {
        }
    }
}