using System;

namespace MaverickBank.Exceptions
{
    public class InvalidOperationAppException : Exception
    {
        public InvalidOperationAppException(string message) : base(message) { }
    }
}
