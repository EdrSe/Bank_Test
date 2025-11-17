using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.CustomExceptions
{
    internal class RevertFailedException:Exception
    {
        public RevertFailedException(string message = "Reverting failed"):base(message)
        {
            
        }
    }
}
