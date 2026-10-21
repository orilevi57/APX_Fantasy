using System;
using System.Collections.Generic;
using System.Text;

namespace DALBL
{
    public class Race : BaseEntity
    {
        public Circuit CircuitID {  get; set; }
        public string RaceName {  get; set; }
        public DateTime RaceDate { get; set; }
        public string Weather {  get; set; }
        public RaceResultLst Results { get; set; }
        public Race()
        { 
            this.Results = new RaceResultLst();
        }

        public Race(Race r) : base(r.ID)
        {
            CircuitID = new Circuit(r.CircuitID);
            RaceName = r.RaceName;
            RaceDate = r.RaceDate;
            Weather = r.Weather;
            this.Results = new RaceResultLst();
        }

        public Race(int ID, Circuit CircuitID,  string RaceName, DateTime RaceDate, string  Weather):base(ID)
        {
            this.CircuitID = new Circuit(CircuitID);
            this.RaceName = RaceName;
            this.RaceDate = RaceDate;
            this.Weather = Weather;
            this.Results = new RaceResultLst();
        }

        public Race(Circuit CircuitID, string RaceName, DateTime RaceDate, string Weather)
        {
            this.CircuitID = new Circuit(CircuitID);
            this.RaceName = RaceName;
            this.RaceDate = RaceDate;
            this.Weather = Weather;
            this.Results = new RaceResultLst();
        }
    }
}
