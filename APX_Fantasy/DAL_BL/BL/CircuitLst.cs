using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class CircuitLst:List<Circuit>
    {
        public CircuitLst() { }
        public CircuitLst(IEnumerable<Circuit> lst) : base(lst) { }
        public CircuitLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<Circuit>().ToList()) { }
    }
}
