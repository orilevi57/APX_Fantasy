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
        public string FavoriteDriver { get; set; }
        public string FavoriteTeam { get; set; }
        public string Theme { get; set; }

        public User()
        {
            this.Theme = "Light";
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
            FavoriteDriver = user.FavoriteDriver;
            FavoriteTeam = user.FavoriteTeam;
            Theme = string.IsNullOrEmpty(user.Theme) ? "light" : user.Theme;
            this.teams = new FantasyTeamLst();
        }

        public User(int ID, string UserName, string PassWord, string Email, string FirstName, string LastName, string ProfilePicture, string Gender, string FavoriteDriver, string FavoriteTeam, string Theme = "light") : base(ID)
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.ProfilePicture = ProfilePicture;
            this.Gender = Gender;
            this.FavoriteDriver = FavoriteDriver;
            this.FavoriteTeam = FavoriteTeam;
            this.Theme = string.IsNullOrEmpty(Theme) ? "light" : Theme;
            this.teams = new FantasyTeamLst();
        }

        public User(string UserName, string PassWord, string Email, string FirstName, string LastName, string ProfilePicture, string Gender, string FavoriteDriver, string FavoriteTeam, string Theme = "light")
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.ProfilePicture = ProfilePicture;
            this.Gender = Gender;
            this.FavoriteDriver = FavoriteDriver;
            this.FavoriteTeam = FavoriteTeam;
            this.Theme = string.IsNullOrEmpty(Theme) ? "light" : Theme;
            this.teams = new FantasyTeamLst();
        }
    }
}