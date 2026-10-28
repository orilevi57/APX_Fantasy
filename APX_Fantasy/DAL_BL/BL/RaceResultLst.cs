using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class RaceResultLst : List<RaceResult>
    {
        public RaceResultLst() { }
        public RaceResultLst(IEnumerable<RaceResult> lst) : base(lst) { }
        public RaceResultLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<RaceResult>().ToList()) { }
    }
}
