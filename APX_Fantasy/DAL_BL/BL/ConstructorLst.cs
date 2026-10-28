using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class ConstructorLst:List<Constructor>
    {
        public ConstructorLst() { }
        public ConstructorLst(IEnumerable<Constructor> lst) : base(lst) { }
        public ConstructorLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<Constructor>().ToList()) { }
    }
}
