using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.NewModels;

[Table("itprf_attachments")]
public partial class ItprfAttachment
{
    [Key]
    [Column("attachmentid")]
    public int Attachmentid { get; set; }

    [Column("itprfid")]
    public int Itprfid { get; set; }

    [Column("filename")]
    [StringLength(255)]
    [Unicode(false)]
    public string Filename { get; set; } = null!;

    [Column("filepath")]
    [StringLength(500)]
    [Unicode(false)]
    public string Filepath { get; set; } = null!;

    [Column("filetype")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Filetype { get; set; }

    [Column("filesize")]
    public long? Filesize { get; set; }

    [Column("uploadedat", TypeName = "datetime")]
    public DateTime Uploadedat { get; set; }

    [ForeignKey("Itprfid")]
    [InverseProperty("ItprfAttachments")]
    public virtual ItprfRequest Itprf { get; set; } = null!;
}
