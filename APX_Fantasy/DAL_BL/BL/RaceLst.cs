using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class RaceLst : List<Race>
    {
        public RaceLst() { }
        public RaceLst(IEnumerable<Race> lst) : base(lst) { }
        public RaceLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<Race>().ToList()) { }
    }
}
