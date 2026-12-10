using System;
using System.Collections.Generic;

namespace cs_VXGITJ.Models;

public partial class Berles
{
    public int BerlesId { get; set; }

    public int LakoId { get; set; }

    public int EszkozId { get; set; }

    public DateOnly KiadasDatum { get; set; }

    public int Napok { get; set; }

    public byte? VisszahozasAllapot { get; set; }

    public virtual Eszkoz Eszkoz { get; set; } = null!;

    public virtual Lako Lako { get; set; } = null!;
}
