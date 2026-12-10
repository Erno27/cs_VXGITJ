using System;
using System.Collections.Generic;

namespace cs_VXGITJ.Models;

public partial class Lako
{
    public int LakoId { get; set; }

    public string Nev { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefon { get; set; }

    public string Szobaszam { get; set; } = null!;

    public DateOnly BekoltozesDatum { get; set; }

    public virtual ICollection<Berles> Berles { get; set; } = new List<Berles>();
}
