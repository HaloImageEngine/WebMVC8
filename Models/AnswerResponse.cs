using System;
using System.Collections.Generic;

namespace WebMVC8.Models;

public partial class AnswerResponse
{
    public int Id { get; set; }

    public int? TrackId { get; set; }

    public string? Category { get; set; }

    public string? Question { get; set; }

    public string? Answer { get; set; }

    public string? AnswerValid { get; set; }
}
