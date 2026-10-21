using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class CircuitDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Circuit();
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Circuit circuit = entity as Circuit;
            circuit.ID = int.Parse(DbDataReader["CircuitID"].ToString());
            circuit.CircuitName = DbDataReader["CircuitName"].ToString();
            circuit.Location = DbDataReader["Location"].ToString();
            circuit.Country = DbDataReader["Country"].ToString();
            circuit.TotalLaps = DbDataReader["TotalLaps"].ToString();

            return circuit;
        }
    }
}
