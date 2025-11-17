

namespace Domain.CustomExceptions
{
    public class InvalidTransactionException : Exception
    {
        public InvalidTransactionException(string message = "invalid transaction") : base(message)
        {
            
        }
    }
}
