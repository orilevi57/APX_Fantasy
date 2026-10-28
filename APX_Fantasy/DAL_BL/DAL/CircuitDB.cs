using System;
using System.Collections.Generic;
using System.Data.OleDb;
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
        public CircuitLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM CircuitTBL";
            CircuitLst lst = new CircuitLst(Select());
            return lst;
        }

        public Circuit SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM CircuitTBL WHERE CircuitID = @CircuitID";
            DbCommand.Parameters.Add(new OleDbParameter("@CircuitID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as Circuit;

            return null;
        }
    }
}
