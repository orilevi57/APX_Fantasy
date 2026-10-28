using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class FantasyTeamDriverLst : List<FantasyTeamDriver>
    {
        public FantasyTeamDriverLst() { }
        public FantasyTeamDriverLst(IEnumerable<FantasyTeamDriver> lst) : base(lst) { }
        public FantasyTeamDriverLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<FantasyTeamDriver>().ToList()) { }
    }
}
