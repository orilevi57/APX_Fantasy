using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DALBL
{
    public class UserLst : List<User>
    {
        public UserLst() { }
        public UserLst(IEnumerable<User> lst) : base(lst) { }
        public UserLst(IEnumerable<BaseEntity> lst) : base(lst.Cast<User>().ToList()) { }
    }
}
