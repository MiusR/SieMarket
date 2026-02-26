using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiemensTakeHome.repository.exceptions
{
    public class InvalidIndexException : Exception
    {
        public InvalidIndexException(string message) : base(message) { }
    }
}
