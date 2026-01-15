namespace SqliteBenchmarks.Models;

public record Todo
{
    public long Id { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public bool Done { get; set; }

    public DateTime LastTime { get; set; }
}
