using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class RaceResultDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new RaceResult();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            RaceResult result = entity as RaceResult;
            result.ID = int.Parse(DbDataReader["ResultID"].ToString());
            result.Position = int.Parse(DbDataReader["Position"].ToString());
            result.PointsEarned = int.Parse(DbDataReader["PointsEarned"].ToString());
            result.FastestLap = bool.Parse(DbDataReader["FastestLap"].ToString());

            // טעינת עצם ה-Race המוכל
            RaceDB raceDb = new RaceDB();
            result.TheRace = raceDb.SelectById(int.Parse(DbDataReader["RaceID"].ToString()));

            // טעינת עצם ה-Driver המוכל
            DriverDB driverDb = new DriverDB();
            result.TheDriver = driverDb.SelectById(int.Parse(DbDataReader["DriverID"].ToString()));

            return result;
        }

        public RaceResultLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM RaceResultTBL";
            RaceResultLst lst = new RaceResultLst(Select());
            return lst;
        }

        public RaceResult SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM RaceResultTBL WHERE ResultID = @ResultID";
            DbCommand.Parameters.Add(new OleDbParameter("@ResultID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as RaceResult;

            return null;
        }

        // שליפת תוצאות לפי מרוץ ספציפי (עבור הרשימה Results שבתוך Race)
        public RaceResultLst SelectByRace(int raceId)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM RaceResultTBL WHERE RaceID = @RaceID";
            DbCommand.Parameters.Add(new OleDbParameter("@RaceID", raceId));

            RaceResultLst lst = new RaceResultLst(Select());
            return lst;
        }

        // שליפת תוצאות לפי נהג ספציפי (עבור הרשימה Results שבתוך Driver)
        public RaceResultLst SelectByDriver(int driverId)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM RaceResultTBL WHERE DriverID = @DriverID";
            DbCommand.Parameters.Add(new OleDbParameter("@DriverID", driverId));

            RaceResultLst lst = new RaceResultLst(Select());
            return lst;
        }
        public int Insert(RaceResult result)
        {
            string sql = $"INSERT INTO RaceResultTBL (RaceID, DriverID, [Position], PointsEarned, FastestLap) " +
                         $"VALUES ({result.TheRace.ID}, {result.TheDriver.ID}, {result.Position}, {result.PointsEarned}, {result.FastestLap})";
            int records = SaveChanges(sql);
            result.ID = lastId;
            return records;
        }

        public int Update(RaceResult result)
        {
            string sql = $"UPDATE RaceResultTBL SET " +
                         $"RaceID = {result.TheRace.ID}, " +
                         $"DriverID = {result.TheDriver.ID}, " +
                         $"[Position] = {result.Position}, " +
                         $"PointsEarned = {result.PointsEarned}, " +
                         $"FastestLap = {result.FastestLap} " +
                         $"WHERE ResultID = {result.ID}";
            return SaveChanges(sql);
        }

        public int Delete(RaceResult result)
        {
            string sql = $"DELETE FROM RaceResultTBL WHERE ResultID = {result.ID}";
            return SaveChanges(sql);
        }
    }
}
