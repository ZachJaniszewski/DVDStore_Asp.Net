using System;
using System.Collections.Generic;

namespace ZJJ.DVDCentral.PL.Entities;

public partial class tblRating
{
    public Guid Id { get; set; }

    public string Description { get; set; } = null!;
}
