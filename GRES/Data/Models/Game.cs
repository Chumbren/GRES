using System;
using System.ComponentModel.DataAnnotations;

namespace GRES.Data.Models;

public class Game
{
    public int Id {get; set;}
    
    [MaxLength(256)]
    public string Name {get; set;} = "";
    
    [MaxLength(1024)]
    public string Description {get; set;} = "";

    [MaxLength(255)]
    public string Icon {get; set;} = "";
}
