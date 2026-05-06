using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCoreStuty;

[Table("T_Cats")]
public class Cat
{
    public long Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
}
