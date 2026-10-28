using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class FantasyTeamLst : List<FantasyTeam>
    {
        public FantasyTeamLst() { }
        public FantasyTeamLst(IEnumerable<FantasyTeam> lst) : base(lst) { }
        public FantasyTeamLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<FantasyTeam>().ToList()) { }
    }
}
