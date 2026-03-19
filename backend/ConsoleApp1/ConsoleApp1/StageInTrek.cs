using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Remoting.Contexts;

namespace ConsoleApp1
{
    public class StageInTrek
    {
        public int Id { get; set; }
        [ForeignKey("Game")]
        public int GameId { get; set; }
        [ForeignKey("Team")]
        public int TeamId { get; set; }
        public int Score { get; set; }

        public virtual Game Game { get; set; }
        public virtual Team Team { get; set; }
        public virtual ICollection<Trek> Treks { get; set; }
    }
}//services.AddDbContextPool<Context>(opt => opt.UseNpgsql(connString).UseSnakeCaseNamingConvention());