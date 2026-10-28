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
        public int Insert(Circuit circuit)
        {
            string sql = $"INSERT INTO CircuitTBL (CircuitName, Location, Country, TotalLaps) " +
                         $"VALUES ('{circuit.CircuitName}', '{circuit.Location}', '{circuit.Country}', '{circuit.TotalLaps}')";
            int records = SaveChanges(sql);
            circuit.ID = lastId;
            return records;
        }

        public int Update(Circuit circuit)
        {
            string sql = $"UPDATE CircuitTBL SET " +
                         $"CircuitName = '{circuit.CircuitName}', " +
                         $"Location = '{circuit.Location}', " +
                         $"Country = '{circuit.Country}', " +
                         $"TotalLaps = '{circuit.TotalLaps}' " +
                         $"WHERE CircuitID = {circuit.ID}";
            return SaveChanges(sql);
        }

        public int Delete(Circuit circuit)
        {
            string sql = $"DELETE FROM CircuitTBL WHERE CircuitID = {circuit.ID}";
            return SaveChanges(sql);
        }
    }
}
