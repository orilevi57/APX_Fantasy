using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class FantasyTeamDriver : BaseEntity
    {
        public FantasyTeam TheFantasyTeam { get; set; }
        public Driver TheDriver { get; set; } 
        public int Bonus { get; set; }
        public int BuyingPrice { get; set; }
        public DriverLst Drivers { get; set; }
        public FantasyTeamDriver()
        {
            this.Drivers = new DriverLst();
        }

        public FantasyTeamDriver(FantasyTeamDriver other) : base(other.ID)
        {
            if (other != null)
            {
                this.TheFantasyTeam = other.TheFantasyTeam;
                this.TheDriver = other.TheDriver;
                this.Bonus = other.Bonus;
                this.BuyingPrice = other.BuyingPrice;
                this.Drivers = new DriverLst();
            }
        }

        public FantasyTeamDriver(int id, FantasyTeam theFantasyTeam, Driver theDriver, int bonus, int buyingPrice) : base(id)
        {
            this.TheFantasyTeam = theFantasyTeam;
            this.TheDriver = theDriver;
            this.Bonus = bonus;
            this.BuyingPrice = buyingPrice;
            this.Drivers = new DriverLst();
        }

        public FantasyTeamDriver(FantasyTeam theFantasyTeam, Driver theDriver, int bonus, int buyingPrice)
        {
            this.TheFantasyTeam = theFantasyTeam;
            this.TheDriver = theDriver;
            this.Bonus = bonus;
            this.BuyingPrice = buyingPrice;
            this.Drivers = new DriverLst();
        }
    }
}
