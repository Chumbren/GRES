using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GRES.Data.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Nickname { get; set; } = "";

    [Required]
    [MaxLength(256)]
    public string MasterKeyHash { get; set; } = null!;
}
