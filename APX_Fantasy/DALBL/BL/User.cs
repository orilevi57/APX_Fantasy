using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL.BL
{
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string PassWord { get; set; }
        public string Email { get; set; }

        public User() { }

        public User(User user) : base(user.ID)
        {
            UserName = user.UserName;
            PassWord = user.PassWord;
            Email = user.Email;
        }

        public User (int ID, string UserName, string PassWord, string Email):base(ID)
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
        }

        public User(string UserName, string PassWord, string Email)
        {
            this.UserName = UserName;
            this.PassWord = PassWord;
            this.Email = Email;
        }
    }
}
