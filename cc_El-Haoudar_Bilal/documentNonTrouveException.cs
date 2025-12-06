using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cc_El_Haoudar_Bilal
{
    public class documentNonTrouveException : Exception
    {
        public documentNonTrouveException(string message) : base(message) { }
    }
}
