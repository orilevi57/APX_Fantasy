using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class ConstructorDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Constructor();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Constructor constructor = entity as Constructor;
            constructor.ID = int.Parse(DbDataReader["ConstructorID"].ToString());
            constructor.ConstructorName = DbDataReader["ConstractorName"].ToString();
            constructor.Country = DbDataReader["Country"].ToString();
            constructor.Price = int.Parse(DbDataReader["Price"].ToString());
            constructor.TotalPoints = int.Parse(DbDataReader["TotalPoints"].ToString());

            return constructor;
        }

        public ConstructorLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM ConstructorTBL";
            ConstructorLst lst = new ConstructorLst(Select());
            return lst;
        }

        public Constructor SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM ConstructorTBL WHERE ConstructorID = @ConstructorID";
            DbCommand.Parameters.Add(new OleDbParameter("@ConstructorID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as Constructor;

            return null;
        }
        public int Insert(Constructor constructor)
        {
            string sql = $"INSERT INTO ConstructorTBL (ConstractorName, Country, Price, TotalPoints) " +
                         $"VALUES ('{constructor.ConstructorName}', '{constructor.Country}', {constructor.Price}, {constructor.TotalPoints})";
            int records = SaveChanges(sql);
            constructor.ID = lastId;
            return records;
        }

        public int Update(Constructor constructor)
        {
            string sql = $"UPDATE ConstructorTBL SET " +
                         $"ConstractorName = '{constructor.ConstructorName}', " +
                         $"Country = '{constructor.Country}', " +
                         $"Price = {constructor.Price}, " +
                         $"TotalPoints = {constructor.TotalPoints} " +
                         $"WHERE ConstructorID = {constructor.ID}";
            return SaveChanges(sql);
        }

        public int Delete(Constructor constructor)
        {
            string sql = $"DELETE FROM ConstructorTBL WHERE ConstructorID = {constructor.ID}";
            return SaveChanges(sql);
        }
    }
}
