using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class Circuit : BaseEntity
    {
        public string CircuitName { get; set; }
        public string Location { get; set; }
        public string Country { get; set; }
        public string TotalLaps { get; set; }
        public RaceLst Races { get; set; }

        public Circuit() 
        { 
            this.Races = new RaceLst();
        }

        public Circuit(Circuit c) : base(c.ID)
        {
            CircuitName = c.CircuitName;
            Location = c.Location;
            Country = c.Country;
            TotalLaps = c.TotalLaps;
            this.Races = new RaceLst();
        }

        public Circuit(int ID, string CircuitName, string Location, string Country, string TotalLaps):base(ID)
        {
            this.CircuitName = CircuitName;
            this.Location = Location;
            this.Country = Country;
            this.TotalLaps = TotalLaps;
            this.Races = new RaceLst();
        }

        public Circuit(string CircuitName, string Location, string Country, string TotalLaps)
        {
            this.CircuitName = CircuitName;
            this.Location = Location;
            this.Country = Country;
            this.TotalLaps = TotalLaps;
            this.Races = new RaceLst();
        }
    }
}
