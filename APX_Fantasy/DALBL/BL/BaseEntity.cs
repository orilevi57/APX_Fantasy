using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL.BL
{
    public class BaseEntity
    {
        private int ID { get; set; }

        public BaseEntity() { }

        public BaseEntity(int ID)
        {
            this.ID = ID;
        }
    }
}
