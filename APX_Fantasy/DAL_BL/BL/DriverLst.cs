using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class DriverLst : List<Driver>
    {
        public DriverLst() { }
        public DriverLst(IEnumerable<Driver> lst) : base(lst) { }
        public DriverLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<Driver>().ToList()) { }
    }
}
