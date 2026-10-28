using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class DriverDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Driver();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Driver driver = entity as Driver;
            driver.ID = int.Parse(DbDataReader["DriverID"].ToString());
            driver.FirstName = DbDataReader["FirstName"].ToString();
            driver.LastName = DbDataReader["LastName"].ToString();
            driver.Country = DbDataReader["Country"].ToString();
            driver.DriverNumber = int.Parse(DbDataReader["DriverNumber"].ToString());

            // טעינת עצם ה-Constructor המוכל
            ConstructorDB constructorDb = new ConstructorDB();
            driver.TheConstructor = constructorDb.SelectById(int.Parse(DbDataReader["TeamID"].ToString()));

            return driver;
        }

        public DriverLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM DriverTBL";
            DriverLst lst = new DriverLst(Select());
            return lst;
        }

        public Driver SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM DriverTBL WHERE DriverID = @DriverID";
            DbCommand.Parameters.Add(new OleDbParameter("@DriverID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as Driver;

            return null;
        }

        // שליפת נהגים לפי קבוצה
        public DriverLst SelectByConstructor(int constructorId)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM DriverTBL WHERE TeamID = @TeamID";
            DbCommand.Parameters.Add(new OleDbParameter("@TeamID", constructorId));

            DriverLst lst = new DriverLst(Select());
            return lst;
        }
        public int Insert(Driver driver)
        {
            string sql = $"INSERT INTO DriverTBL (FirstName, LastName, Country, TeamID, DriverNumber) " +
                         $"VALUES ('{driver.FirstName}', '{driver.LastName}', '{driver.Country}', {driver.TheConstructor.ID}, {driver.DriverNumber})";
            int records = SaveChanges(sql);
            driver.ID = lastId;
            return records;
        }

        public int Update(Driver driver)
        {
            string sql = $"UPDATE DriverTBL SET " +
                         $"FirstName = '{driver.FirstName}', " +
                         $"LastName = '{driver.LastName}', " +
                         $"Country = '{driver.Country}', " +
                         $"TeamID = {driver.TheConstructor.ID}, " +
                         $"DriverNumber = {driver.DriverNumber} " +
                         $"WHERE DriverID = {driver.ID}";
            return SaveChanges(sql);
        }

        public int Delete(Driver driver)
        {
            string sql = $"DELETE FROM DriverTBL WHERE DriverID = {driver.ID}";
            return SaveChanges(sql);
        }
    }
}
