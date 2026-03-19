using System.Collections.Generic;

namespace ConsoleApp1
{
    public class Stage
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Speakers { get; set; }

        public virtual ICollection<Trek> Treks { get; set; }
    }
}
