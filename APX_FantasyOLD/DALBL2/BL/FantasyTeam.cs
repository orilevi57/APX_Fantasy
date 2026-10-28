using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class FantasyTeam : BaseEntity
    {
        public User TheUser { get; set; } 
        public string TeamName { get; set; }
        public int TotalPoints { get; set; }
        public int Budget { get; set; }
        public FantasyTeamDriverLst Drivers { get; set; }
        public FantasyTeamConstructorLst Constructors { get; set; }

        public FantasyTeam()
        {
            this.Drivers = new FantasyTeamDriverLst();
            this.Constructors = new FantasyTeamConstructorLst();
        }

        public FantasyTeam(FantasyTeam other) : base(other.ID)
        {
            if (other != null)
            {
                this.TheUser = other.TheUser;
                this.TeamName = other.TeamName;
                this.TotalPoints = other.TotalPoints;
                this.Budget = other.Budget;
                this.Drivers = new FantasyTeamDriverLst();
                this.Constructors = new FantasyTeamConstructorLst();
            }
        }

        public FantasyTeam(int id, User theUser, string teamName, int totalPoints, int budget) : base(id)
        {
            this.TheUser = theUser;
            this.TeamName = teamName;
            this.TotalPoints = totalPoints;
            this.Budget = budget;
            this.Drivers = new FantasyTeamDriverLst();
            this.Constructors = new FantasyTeamConstructorLst();
        }

        public FantasyTeam(User theUser, string teamName, int totalPoints, int budget)
        {
            this.TheUser = theUser;
            this.TeamName = teamName;
            this.TotalPoints = totalPoints;
            this.Budget = budget;
            this.Drivers = new FantasyTeamDriverLst();
            this.Constructors = new FantasyTeamConstructorLst();
        }
    }
}
