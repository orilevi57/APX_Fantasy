using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALBL
{
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new User();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = entity as User;
            user.ID = int.Parse(DbDataReader["UserID"].ToString());
            user.UserName = DbDataReader["UserName"].ToString();
            user.PassWord = DbDataReader["PassWord"].ToString();
            user.Email = DbDataReader["Email"].ToString();
            user.FirstName = DbDataReader["FirstName"].ToString();
            user.LastName = DbDataReader["LastName"].ToString();
            user.ProfilePicture = DbDataReader["ProfilePicture"].ToString();
            user.Gender = DbDataReader["Gender"].ToString();

            return user;
        }

        public UserLst SelectAll()
        {
            DbCommand.CommandText = "SELECT * FROM UserTBL";
            UserLst lst = new UserLst(Select());
            return lst;
        }

        public User SelectById(int id)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM UserTBL WHERE UserID = @UserID";
            DbCommand.Parameters.Add(new OleDbParameter("@UserID", id));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as User;

            return null;
        }

        // פעולת אימות משתמש והתחברות לפי שם משתמש וסיסמה
        public User Login(string userName, string password)
        {
            DbCommand.Parameters.Clear();
            DbCommand.CommandText = "SELECT * FROM UserTBL WHERE UserName = @UserName AND PassWord = @PassWord";
            DbCommand.Parameters.Add(new OleDbParameter("@UserName", userName));
            DbCommand.Parameters.Add(new OleDbParameter("@PassWord", password));

            var lst = Select();
            if (lst.Count == 1)
                return lst[0] as User;

            return null;
        }

        public int Insert(User user)
        {
            string sql = $"INSERT INTO UserTBL (UserName, [PassWord], Email, FirstName, LastName, ProfilePicture, Gender) " +
                         $"VALUES ('{user.UserName}', '{user.PassWord}', '{user.Email}', '{user.FirstName}', '{user.LastName}', '{user.ProfilePicture}', '{user.Gender}')";
            int records = SaveChanges(sql);
            user.ID = lastId;
            return records;
        }

        public int Update(User user)
        {
            string sql = $"UPDATE UserTBL SET " +
                         $"UserName = '{user.UserName}', " +
                         $"[PassWord] = '{user.PassWord}', " +
                         $"Email = '{user.Email}', " +
                         $"FirstName = '{user.FirstName}', " +
                         $"LastName = '{user.LastName}', " +
                         $"ProfilePicture = '{user.ProfilePicture}', " +
                         $"Gender = '{user.Gender}' " +
                         $"WHERE UserID = {user.ID}";
            return SaveChanges(sql);
        }

        public int Delete(User user)
        {
            string sql = $"DELETE FROM UserTBL WHERE UserID = {user.ID}";
            return SaveChanges(sql);
        }
    }
}