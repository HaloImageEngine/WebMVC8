using System;
using System.Collections.Generic;

namespace WebMVC8.Models;

public partial class Categories
{
    public int Id { get; set; }

    public string? Category { get; set; }

    public string? Description { get; set; }

    public string? Sequence { get; set; }
}
