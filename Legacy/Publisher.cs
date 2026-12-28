using System;
using System.Collections.Generic;

namespace Library.API.Legacy;

public partial class Publisher
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public int? FoundedYear { get; set; }
}
