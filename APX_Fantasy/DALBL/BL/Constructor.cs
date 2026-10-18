using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL.BL
{
    public class Constructor:BaseEntity
    {
        public string ConstructorName { get; set; }
        public string Country { get; set; }
        public int Price { get; set; }
        public int TotalPoints { get; set; }

        public Constructor()
        {
        }

        public Constructor(Constructor c) : base(c.ID)
        {

                this.ConstructorName = c.ConstructorName;
                this.Country = c.Country;
                this.Price = c.Price;
                this.TotalPoints = c.TotalPoints;
            
        }

        public Constructor(int id, string constructorName, string country, int price, int totalPoints) : base(id)
        {
            this.ConstructorName = constructorName;
            this.Country = country;
            this.Price = price;
            this.TotalPoints = totalPoints;
        }

        public Constructor(string constructorName, string country, int price, int totalPoints)
        {
            this.ConstructorName = constructorName;
            this.Country = country;
            this.Price = price;
            this.TotalPoints = totalPoints;
        }
    }
}
