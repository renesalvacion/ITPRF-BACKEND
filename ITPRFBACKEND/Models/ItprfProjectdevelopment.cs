using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.Models;

[Table("itprf_projectdevelopment")]
public partial class ItprfProjectdevelopment
{
    [Key]
    [Column("devId")]
    public int DevId { get; set; }

    [Column("devname")]
    [StringLength(255)]
    public string Devname { get; set; } = null!;

    [Column("itprfid")]
    public int Itprfid { get; set; }
}
