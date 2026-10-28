using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class FantasyTeamDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new FantasyTeam();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            FantasyTeam team = entity as FantasyTeam;
            team.ID = int.Parse(DbDataReader["TeamID"].ToString());
            team.TeamName = DbDataReader["TeamName"].ToString();
            team.TotalPoints = int.Parse(DbDataReader["TotalPoints"].ToString());
            team.Budget = int.Parse(DbDataReader["Budget"].ToString());

            // טעינת עצם ה-User המוכל
            UserDB userDb = new UserDB();
            team.TheUser = userDb.SelectById(int.Parse(DbDataReader["UserID"].ToString()));

            return team;
        }

        public FantasyTeamLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM FantasyTeamTBL";
            FantasyTeamLst lst = new FantasyTeamLst(Select());
            return lst;
        }

        public FantasyTeam SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM FantasyTeamTBL WHERE TeamID = @TeamID";
            DbCommand.Parameters.Add(new OleDbParameter("@TeamID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as FantasyTeam;

            return null;
        }

        // שליפת כל קבוצות הפנטזי של משתמש ספציפי
        public FantasyTeamLst SelectByUser(int userId)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM FantasyTeamTBL WHERE UserID = @UserID";
            DbCommand.Parameters.Add(new OleDbParameter("@UserID", userId));

            FantasyTeamLst lst = new FantasyTeamLst(Select());
            return lst;
        }
        public int Insert(FantasyTeam team)
        {
            string sql = $"INSERT INTO FantasyTeamTBL (UserID, TeamName, TotalPoints, Budget) " +
                         $"VALUES ({team.TheUser.ID}, '{team.TeamName}', {team.TotalPoints}, {team.Budget})";
            int records = SaveChanges(sql);
            team.ID = lastId;
            return records;
        }

        public int Update(FantasyTeam team)
        {
            string sql = $"UPDATE FantasyTeamTBL SET " +
                         $"UserID = {team.TheUser.ID}, " +
                         $"TeamName = '{team.TeamName}', " +
                         $"TotalPoints = {team.TotalPoints}, " +
                         $"Budget = {team.Budget} " +
                         $"WHERE TeamID = {team.ID}";
            return SaveChanges(sql);
        }

        public int Delete(FantasyTeam team)
        {
            string sql = $"DELETE FROM FantasyTeamTBL WHERE TeamID = {team.ID}";
            return SaveChanges(sql);
        }
    }
}
