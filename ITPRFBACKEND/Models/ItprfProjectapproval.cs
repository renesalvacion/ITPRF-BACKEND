using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.NewModels;

[Table("itprf_projectapproval")]
public partial class ItprfProjectapproval
{
    [Key]
    [Column("pmid")]
    public int Pmid { get; set; }

    [Column("pmname")]
    [StringLength(255)]
    [Unicode(false)]
    public string Pmname { get; set; } = null!;

    [Column("itprfid")]
    public int Itprfid { get; set; }

    [Column("projectstatus")]
    [StringLength(20)]
    [Unicode(false)]
    public string Projectstatus { get; set; } = null!;

    public int stages { get; set; }
    [Column("approveat", TypeName = "datetime")]
    public DateTime? Approveat { get; set; }

    public string remarks { get; set; } = null!;

    [ForeignKey("Itprfid")]
    [InverseProperty("ItprfProjectapprovals")]
    public virtual ItprfRequest Itprf { get; set; } = null!;
}
