using System;
using System.Collections.Generic;

namespace ZJJ.DVDCentral.PL.Entities;

public partial class tblDirector
{
    public Guid Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
}
