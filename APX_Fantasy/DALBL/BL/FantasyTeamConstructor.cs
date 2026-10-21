using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class FantasyTeamConstructor : BaseEntity
    {
        public FantasyTeam TheFantasyTeam { get; set; } 
        public Constructor TheConstructor { get; set; } 
        public int BuyingPrice { get; set; }
        public int Bonus { get; set; }
        public ConstructorLst Constructors { get; set; }

        public FantasyTeamConstructor()
        {
            this.Constructors = new ConstructorLst();
        }

        public FantasyTeamConstructor(FantasyTeamConstructor other) : base(other.ID)
        {
            if (other != null)
            {
                this.TheFantasyTeam = other.TheFantasyTeam;
                this.TheConstructor = other.TheConstructor;
                this.BuyingPrice = other.BuyingPrice;
                this.Bonus = other.Bonus;
                this.Constructors = new ConstructorLst();
            }
        }

        public FantasyTeamConstructor(int id, FantasyTeam theFantasyTeam, Constructor theConstructor, int buyingPrice, int bonus) : base(id)
        {
            this.TheFantasyTeam = theFantasyTeam;
            this.TheConstructor = theConstructor;
            this.BuyingPrice = buyingPrice;
            this.Bonus = bonus;
            this.Constructors = new ConstructorLst();
        }

        public FantasyTeamConstructor(FantasyTeam theFantasyTeam, Constructor theConstructor, int buyingPrice, int bonus)
        {
            this.TheFantasyTeam = theFantasyTeam;
            this.TheConstructor = theConstructor;
            this.BuyingPrice = buyingPrice;
            this.Bonus = bonus;
            this.Constructors = new ConstructorLst();
        }
    }
}
