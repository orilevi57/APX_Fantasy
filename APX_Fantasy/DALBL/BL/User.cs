using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string PassWord { get; set; }
        public string Email { get; set; }
        public FantasyTeamLst teams { get; set; }

        public User() 
        {
            this.teams = new FantasyTeamLst();
        }

        public User(User user) : base(user.ID)
        {
            UserName = user.UserName;
            PassWord = user.PassWord;
            Email = user.Email;
            this.teams = new FantasyTeamLst();
        }

        public User (int ID, string UserName, string PassWord, string Email):base(ID)
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
            this.teams = new FantasyTeamLst();
        }

        public User(string UserName, string PassWord, string Email)
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
            this.teams = new FantasyTeamLst();
        }
    }
}
