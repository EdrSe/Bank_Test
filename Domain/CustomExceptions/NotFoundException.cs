

namespace Domain.CustomExceptions
{
    public class NotFoundException:Exception
    {
        public NotFoundException(string message="resource not found"):base(message)
        {
            
        }
    }
}
