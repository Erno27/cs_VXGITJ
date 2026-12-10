using System;
using System.Collections.Generic;

namespace cs_VXGITJ.Models;

public partial class Eszkoz
{
    public int EszkozId { get; set; }

    public string Nev { get; set; } = null!;

    public int TipusId { get; set; }

    public string Leltarszam { get; set; } = null!;

    public int MaxNapok { get; set; }

    public virtual ICollection<Berles> Berles { get; set; } = new List<Berles>();

    public virtual EszkozTipus Tipus { get; set; } = null!;
}
