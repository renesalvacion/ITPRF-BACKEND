using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.NewModels;

[Table("itprf_request")]
public partial class ItprfRequest
{
    [Key]
    [Column("itprfid")]
    public int Itprfid { get; set; }

    [Column("projecttype")]
    [StringLength(50)]
    [Unicode(false)]
    public string Projecttype { get; set; } = null!;

    [Column("branch")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Branch { get; set; }

    [Column("requestedby")]
    [StringLength(150)]
    [Unicode(false)]
    public string Requestedby { get; set; } = null!;

    [Column("requestid")]

    public int Requestid { get; set; }

    [Column("systemname")]
    [StringLength(150)]
    [Unicode(false)]
    public string Systemname { get; set; } = null!;

    [Column("department")]
    [StringLength(100)]
    [Unicode(false)]
    public string Department { get; set; } = null!;

    [Column("expecteddate")]
    public DateOnly Expecteddate { get; set; }

    [Column("purpose")]
    [StringLength(255)]
    [Unicode(false)]
    public string Purpose { get; set; } = null!;

    [Column("detaileddescription")]
    public string? Detaileddescription { get; set; }

    [Column("createdat", TypeName = "datetime")]
    public DateTime Createdat { get; set; }

    [Column("updatedat", TypeName = "datetime")]
    public DateTime? Updatedat { get; set; }

    [Column("isdeleted")]
    public bool Isdeleted { get; set; }

    [Column("pmid")]
    public int? Pmid { get; set; }

    [InverseProperty("Itprf")]
    public virtual ICollection<ItprfAttachment> ItprfAttachments { get; set; } = new List<ItprfAttachment>();

    [InverseProperty("Itprf")]
    public virtual ICollection<ItprfProjectapproval> ItprfProjectapprovals { get; set; } = new List<ItprfProjectapproval>();
}
