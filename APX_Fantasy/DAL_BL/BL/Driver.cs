using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class Driver : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Country { get; set; }
        public Constructor TheConstructor { get; set; } 
        public int DriverNumber { get; set; }
        public RaceResultLst Results { get; set; }

        public Driver()
        {
            this.Results = new RaceResultLst();
        }

        public Driver(Driver other) : base(other.ID)
        {
            if (other != null)
            {
                this.FirstName = other.FirstName;
                this.LastName = other.LastName;
                this.Country = other.Country;
                this.TheConstructor = other.TheConstructor;
                this.DriverNumber = other.DriverNumber;
                this.Results = new RaceResultLst();
            }
        }

        public Driver(int id, string firstName, string lastName, string country, Constructor theConstructor, int driverNumber) : base(id)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Country = country;
            this.TheConstructor = theConstructor;
            this.DriverNumber = driverNumber;
            this.Results = new RaceResultLst();
        }

        public Driver(string firstName, string lastName, string country, Constructor theConstructor, int driverNumber)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Country = country;
            this.TheConstructor = theConstructor;
            this.DriverNumber = driverNumber;
            this.Results = new RaceResultLst();
        }
    }
}
