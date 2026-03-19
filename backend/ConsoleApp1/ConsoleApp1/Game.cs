using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    public class Game
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
        public bool Status { get; set; }

        public virtual ICollection<StageInTrek> StageInTreks { get; set; }
    }
}
