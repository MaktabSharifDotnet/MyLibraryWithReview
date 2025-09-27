using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibraryTest.Exceptions
{
    public class BorrowedBookNotFoundException : ValidationException
    {
        public BorrowedBookNotFoundException(string message) : base(message)
        {
        }
    }
}
