using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Speaking.Models;

[Table("conversation_sentence")]
public partial class conversation_sentence
{
    [Key]
    public int sentence_id { get; set; }

    public int topic_id { get; set; }

    public string sentence_text { get; set; } = null!;

    public string? sentence_vi { get; set; }

    public int order_index { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? created_at { get; set; }

    [ForeignKey("topic_id")]
    [InverseProperty("conversation_sentences")]
    public virtual conversation_topic topic { get; set; } = null!;
}
