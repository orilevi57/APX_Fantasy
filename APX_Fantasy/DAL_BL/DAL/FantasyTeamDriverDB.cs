using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class FantasyTeamDriverDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new FantasyTeamDriver();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            FantasyTeamDriver ftd = entity as FantasyTeamDriver;
            ftd.ID = int.Parse(DbDataReader["FantasyDriverID"].ToString());
            ftd.Bonus = int.Parse(DbDataReader["Bonus"].ToString());
            ftd.BuyingPrice = int.Parse(DbDataReader["BuyingPrice"].ToString());

            // טעינת עצם ה-FantasyTeam
            FantasyTeamDB teamDb = new FantasyTeamDB();
            ftd.TheFantasyTeam = teamDb.SelectById(int.Parse(DbDataReader["FantasyTeamID"].ToString()));

            // טעינת עצם ה-Driver (עמודת DriveID ב-DB לפי הדיאגרמה)
            DriverDB driverDb = new DriverDB();
            ftd.TheDriver = driverDb.SelectById(int.Parse(DbDataReader["DriveID"].ToString()));

            return ftd;
        }

        public FantasyTeamDriverLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM FantasyTeamDrivers";
            FantasyTeamDriverLst lst = new FantasyTeamDriverLst(Select());
            return lst;
        }

        public FantasyTeamDriver SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM FantasyTeamDrivers WHERE FantasyDriverID = @ID";
            DbCommand.Parameters.Add(new OleDbParameter("@ID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as FantasyTeamDriver;

            return null;
        }

        // שליפת הנהגים של קבוצת פנטזי מסוימת (עבור הרשימה Drivers שבתוך FantasyTeam)
        public FantasyTeamDriverLst SelectByTeam(int fantasyTeamId)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM FantasyTeamDrivers WHERE FantasyTeamID = @FantasyTeamID";
            DbCommand.Parameters.Add(new OleDbParameter("@FantasyTeamID", fantasyTeamId));

            FantasyTeamDriverLst lst = new FantasyTeamDriverLst(Select());
            return lst;
        }
        public int Insert(FantasyTeamDriver ftd)
        {
            string sql = $"INSERT INTO FantasyTeamDrivers (FantasyTeamID, DriveID, Bonus, BuyingPrice) " +
                         $"VALUES ({ftd.TheFantasyTeam.ID}, {ftd.TheDriver.ID}, {ftd.Bonus}, {ftd.BuyingPrice})";
            int records = SaveChanges(sql);
            ftd.ID = lastId;
            return records;
        }

        public int Update(FantasyTeamDriver ftd)
        {
            string sql = $"UPDATE FantasyTeamDrivers SET " +
                         $"FantasyTeamID = {ftd.TheFantasyTeam.ID}, " +
                         $"DriveID = {ftd.TheDriver.ID}, " +
                         $"Bonus = {ftd.Bonus}, " +
                         $"BuyingPrice = {ftd.BuyingPrice} " +
                         $"WHERE FantasyDriverID = {ftd.ID}";
            return SaveChanges(sql);
        }

        public int Delete(FantasyTeamDriver ftd)
        {
            string sql = $"DELETE FROM FantasyTeamDrivers WHERE FantasyDriverID = {ftd.ID}";
            return SaveChanges(sql);
        }
    }
}
