using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class RaceResult : BaseEntity
    {
        public Race TheRace { get; set; } 
        public Driver TheDriver { get; set; } 
        public int Position { get; set; }
        public int PointsEarned { get; set; }
        public bool FastestLap { get; set; }


        public RaceResult()
        {
        }

        public RaceResult(RaceResult other) : base(other.ID)
        {
            if (other != null)
            {
                this.TheRace = other.TheRace;
                this.TheDriver = other.TheDriver;
                this.Position = other.Position;
                this.PointsEarned = other.PointsEarned;
                this.FastestLap = other.FastestLap;
            }
        }

        public RaceResult(int id, Race theRace, Driver theDriver, int position, int pointsEarned, bool fastestLap) : base(id)
        {
            this.TheRace = theRace;
            this.TheDriver = theDriver;
            this.Position = position;
            this.PointsEarned = pointsEarned;
            this.FastestLap = fastestLap;
        }

        public RaceResult(Race theRace, Driver theDriver, int position, int pointsEarned, bool fastestLap)
        {
            this.TheRace = theRace;
            this.TheDriver = theDriver;
            this.Position = position;
            this.PointsEarned = pointsEarned;
            this.FastestLap = fastestLap;
        }
    }
}
