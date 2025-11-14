using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Speaking.Models;

[Table("conversation_topic")]
public partial class conversation_topic
{
    [Key]
    public int topic_id { get; set; }

    [StringLength(255)]
    public string title { get; set; } = null!;

    public string? description { get; set; }

    [StringLength(50)]
    public string? level { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? created_at { get; set; }

    [InverseProperty("topic")]
    public virtual ICollection<conversation_sentence> conversation_sentences { get; set; } = new List<conversation_sentence>();
}
