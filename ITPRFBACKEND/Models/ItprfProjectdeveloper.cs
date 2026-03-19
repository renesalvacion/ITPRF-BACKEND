using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.Models;

[Table("itprf_projectdeveloper")]
public partial class ItprfProjectdeveloper
{
    [Key]
    [Column("pdid")]
    public int Pdid { get; set; }

    [Column("pmid")]
    public int Pmid { get; set; }

    [Column("pdname")]
    [StringLength(150)]
    [Unicode(false)]
    public string Pdname { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string Status { get; set; } = null!;


    public int itprfid { get; set; }
    [Column("createdat", TypeName = "datetime")]
    public DateTime Createdat { get; set; }

    [Column("updatedat", TypeName = "datetime")]
    public DateTime? Updatedat { get; set; }
}
