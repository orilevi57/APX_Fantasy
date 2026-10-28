using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class RaceDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Race();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Race race = entity as Race;
            race.ID = int.Parse(DbDataReader["RaceID"].ToString());
            race.RaceName = DbDataReader["RaceName"].ToString();
            race.RaceDate = DateTime.Parse(DbDataReader["RaceDate"].ToString());
            race.Weather = DbDataReader["Weather"].ToString();

            // טעינת עצם ה-Circuit המוכל לפי CircuitID
            CircuitDB circuitDb = new CircuitDB();
            race.CircuitID = circuitDb.SelectById(int.Parse(DbDataReader["CircuitID"].ToString()));

            return race;
        }

        public RaceLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM RaceTBL";
            RaceLst lst = new RaceLst(Select());
            return lst;
        }

        public Race SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM RaceTBL WHERE RaceID = @RaceID";
            DbCommand.Parameters.Add(new OleDbParameter("@RaceID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as Race;

            return null;
        }

        // שליפת כל המרוצים שהתקיימו במסלול מסוים (עבור הרשימה Races שבתוך Circuit)
        public RaceLst SelectByCircuit(int circuitId)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM RaceTBL WHERE CircuitID = @CircuitID";
            DbCommand.Parameters.Add(new OleDbParameter("@CircuitID", circuitId));

            RaceLst lst = new RaceLst(Select());
            return lst;
        }
        public int Insert(Race race)
        {
            string sql = $"INSERT INTO RaceTBL (CircuitID, RaceName, RaceDate, Weather) " +
                         $"VALUES ({race.CircuitID.ID}, '{race.RaceName}', #{race.RaceDate:yyyy-MM-dd HH:mm:ss}#, '{race.Weather}')";
            int records = SaveChanges(sql);
            race.ID = lastId;
            return records;
        }

        public int Update(Race race)
        {
            string sql = $"UPDATE RaceTBL SET " +
                         $"CircuitID = {race.CircuitID.ID}, " +
                         $"RaceName = '{race.RaceName}', " +
                         $"RaceDate = #{race.RaceDate:yyyy-MM-dd HH:mm:ss}#, " +
                         $"Weather = '{race.Weather}' " +
                         $"WHERE RaceID = {race.ID}";
            return SaveChanges(sql);
        }

        public int Delete(Race race)
        {
            string sql = $"DELETE FROM RaceTBL WHERE RaceID = {race.ID}";
            return SaveChanges(sql);
        }
    }
}