using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class FantasyTeamConstructorDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new FantasyTeamConstructor();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            FantasyTeamConstructor ftc = entity as FantasyTeamConstructor;
            ftc.ID = int.Parse(DbDataReader["FantasyConstructorID"].ToString());
            ftc.BuyingPrice = int.Parse(DbDataReader["BuyingPrice"].ToString());
            ftc.Bonus = int.Parse(DbDataReader["Bonus"].ToString());

            // טעינת עצם ה-FantasyTeam
            FantasyTeamDB teamDb = new FantasyTeamDB();
            ftc.TheFantasyTeam = teamDb.SelectById(int.Parse(DbDataReader["FantasyTeamID"].ToString()));

            // טעינת עצם ה-Constructor
            ConstructorDB constructorDb = new ConstructorDB();
            ftc.TheConstructor = constructorDb.SelectById(int.Parse(DbDataReader["ConstructorID"].ToString()));

            return ftc;
        }

        public FantasyTeamConstructorLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM FantasyTeamConstructors";
            FantasyTeamConstructorLst lst = new FantasyTeamConstructorLst(Select());
            return lst;
        }

        public FantasyTeamConstructor SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM FantasyTeamConstructors WHERE FantasyConstructorID = @ID";
            DbCommand.Parameters.Add(new OleDbParameter("@ID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as FantasyTeamConstructor;

            return null;
        }

        // שליפת ה-Constructors של קבוצת פנטזי מסוימת (עבור רשימת Constructors ב-FantasyTeam)
        public FantasyTeamConstructorLst SelectByTeam(int fantasyTeamId)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM FantasyTeamConstructors WHERE FantasyTeamID = @FantasyTeamID";
            DbCommand.Parameters.Add(new OleDbParameter("@FantasyTeamID", fantasyTeamId));

            FantasyTeamConstructorLst lst = new FantasyTeamConstructorLst(Select());
            return lst;
        }
        public int Insert(FantasyTeamConstructor ftc)
        {
            string sql = $"INSERT INTO FantasyTeamConstructors (FantasyTeamID, ConstructorID, BuyingPrice, Bonus) " +
                         $"VALUES ({ftc.TheFantasyTeam.ID}, {ftc.TheConstructor.ID}, {ftc.BuyingPrice}, {ftc.Bonus})";
            int records = SaveChanges(sql);
            ftc.ID = lastId;
            return records;
        }

        public int Update(FantasyTeamConstructor ftc)
        {
            string sql = $"UPDATE FantasyTeamConstructors SET " +
                         $"FantasyTeamID = {ftc.TheFantasyTeam.ID}, " +
                         $"ConstructorID = {ftc.TheConstructor.ID}, " +
                         $"BuyingPrice = {ftc.BuyingPrice}, " +
                         $"Bonus = {ftc.Bonus} " +
                         $"WHERE FantasyConstructorID = {ftc.ID}";
            return SaveChanges(sql);
        }

        public int Delete(FantasyTeamConstructor ftc)
        {
            string sql = $"DELETE FROM FantasyTeamConstructors WHERE FantasyConstructorID = {ftc.ID}";
            return SaveChanges(sql);
        }
    }
}
