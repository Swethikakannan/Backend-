using System;


namespace MaverickBank.Exceptions
{
    public class InsufficientBalanceException : ApplicationException
    {
        public InsufficientBalanceException(string message) : base(message)
        {
        }
    }
}
//Tranaction