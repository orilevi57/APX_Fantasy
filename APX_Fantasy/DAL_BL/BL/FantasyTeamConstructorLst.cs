using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class FantasyTeamConstructorLst : List<FantasyTeamConstructor>
    {
        public FantasyTeamConstructorLst() { }
        public FantasyTeamConstructorLst(IEnumerable<FantasyTeamConstructor> lst) : base(lst) { }
        public FantasyTeamConstructorLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<FantasyTeamConstructor>().ToList()) { }
    }
}
