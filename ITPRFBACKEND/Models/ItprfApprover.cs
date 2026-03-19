using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITPRFBACKEND.Models
{
    [Table("itprf_approver")]
    public class ItprfApprover
    {
        [Key]
        public int Iaid { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("approvername")]
        public string Approvername { get; set; } = null!;

        [Required]
        public int Approverid { get; set; }

        [Required]
        [Column("approverrole")]
        public int Approverrole { get; set; }
    }
}
