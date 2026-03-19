using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp1
{
    public class Trek
    {
        public int Id { get; set; }
        [ForeignKey("Stage")]
        public int StageId { get; set; }
        [ForeignKey("StageInTrek")]
        public int StageInTrekId { get; set; }
        public int OrderNumber { get; set; }

        public virtual Stage Stage { get; set; }
        public virtual StageInTrek StageInTrek { get; set; }
    }
}
