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
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfilePicture { get; set; }
        public string Gender { get; set; }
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
            FirstName = user.FirstName;
            LastName = user.LastName;
            ProfilePicture = user.ProfilePicture;
            Gender = user.Gender;
            this.teams = new FantasyTeamLst();
        }

        public User(int ID, string UserName, string PassWord, string Email, string FirstName, string LastName, string ProfilePicture, string Gender) : base(ID)
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.ProfilePicture = ProfilePicture;
            this.Gender = Gender;
            this.teams = new FantasyTeamLst();
        }

        public User(string UserName, string PassWord, string Email, string FirstName, string LastName, string ProfilePicture, string Gender)
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.ProfilePicture = ProfilePicture;
            this.Gender = Gender;
            this.teams = new FantasyTeamLst();
        }
    }
}