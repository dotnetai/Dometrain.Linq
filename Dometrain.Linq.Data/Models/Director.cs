using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dometrain.Linq.Data.Models
{
    public record Director(string FirstName, string LastName, string FullName)
    {
        public override string ToString()
        {
            return FullName;
        }
    }
}
