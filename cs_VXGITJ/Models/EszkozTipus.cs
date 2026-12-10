using System;
using System.Collections.Generic;

namespace cs_VXGITJ.Models;

public partial class EszkozTipus
{
    public int TipusId { get; set; }

    public string Nev { get; set; } = null!;

    public virtual ICollection<Eszkoz> Eszkoz { get; set; } = new List<Eszkoz>();
}
