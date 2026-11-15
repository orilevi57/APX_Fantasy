using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Text;

namespace DALBL
{
    public abstract class BaseDB
    {
        protected string connString;
        protected OleDbConnection DbConnection;
        protected OleDbCommand DbCommand;
        protected OleDbDataReader DbDataReader;
        protected int lastId;

        public BaseDB()
        {
            //connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\Ori Levi\APX_Fantasy\DAL_BL\DAL\App_Data\ApxDB.accdb";
            connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ori\source\repos\APX_Fantasy\APX_Fantasy\DAL_BL\DAL\App_Data\ApxDB.accdb";
            DbConnection = new OleDbConnection(connString);
            DbCommand = new OleDbCommand();
            DbCommand.Connection = DbConnection;
        }

        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);
        protected List<BaseEntity> Select()
        {
            // בניית רשימה שתכיל את הנתונים שנשלפו מבסיס הנתונים
            List<BaseEntity> lst = new List<BaseEntity>();

            try
            {
                DbConnection.Open(); // פתיחת חיבור לבסיס הנתונים
                DbDataReader = DbCommand.ExecuteReader(); // אתחול Reader

                // ביצוע קריאה מבסיס הנתונים, רשומה אחר רשומה
                while (DbDataReader.Read())
                {
                    // יצירת אובייקט שיכיל את נתוני הרשומה שנקראה
                    BaseEntity entity = NewEntity();

                    // מילוי האובייקט בנתונים והוספה לרשימה
                    lst.Add(CreateModel(entity));
                }
            }
            catch (Exception e) // במקרה של חריגה - דיווח על הבעיה
            {
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + DbCommand.CommandText);
            }
            finally // יבוצע תמיד
            {
                if (DbDataReader != null) DbDataReader.Close(); // סגירת Reader
                if (DbConnection.State == ConnectionState.Open) DbConnection.Close(); // סגירת החיבור
            }

            return lst; // החזרת אוסף הנתונים
        }
        protected DataTable ExecuteDataTable(string sql)
        {
            DataTable dt = new DataTable();

            try
            {
                // SQL-עדכון פקודת ה
                DbCommand.CommandText = sql;

                // פטר והפעלתו יצירת הא
                OleDbDataAdapter adapter = new OleDbDataAdapter(DbCommand);

                DbConnection.Open();
                adapter.Fill(dt);
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + DbCommand.CommandText);
            }
            finally
            {
                // סגירת החיבור למסד הנתונים
                if (DbConnection.State == ConnectionState.Open)
                    DbConnection.Close();
            }

            return dt;
        }
        protected int SaveChanges(string sql)
        {
            // משתנה עבור מספר הרשומות שעודכנו
            int records = 0;

            try
            {
                DbCommand.CommandText = sql;
                DbConnection.Open(); // פתיחת חיבור לבסיס הנתונים
                records = DbCommand.ExecuteNonQuery(); // הפעלת השאילתא מול בסיס הנתונים

                // שליפה של המזהה האוטומטי שנוצר במקרה של הוספת רשומה ושמירתו בתכונה הרלוונטית
                DbCommand.CommandText = "SELECT @@Identity";
                var id = DbCommand.ExecuteScalar();
                if (id != null && id != DBNull.Value)
                {
                    lastId = int.Parse(id.ToString());
                }
            }
            catch (Exception e) // במקרה של חריגה - דיווח על הבעיה
            {
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + DbCommand.CommandText);
            }
            finally // יבוצע תמיד
            {
                // סגירת החיבור למסד הנתונים
                if (DbConnection.State == ConnectionState.Open)
                    DbConnection.Close();
            }

            return records; // החזרת כמות הרשומות שטופלו
        }
    }
}
