namespace MyMonkeyApp.Models;

/// <summary>
/// Represents a monkey species used by the console application.
/// </summary>
public sealed class Monkey
{
    /// <summary>
    /// Common name of the monkey (e.g. "Proboscis Monkey").
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Geographic habitat or location (e.g. "Borneo").
    /// </summary>
    public string? Location { get; init; }

    /// <summary>
    /// Descriptive details about the species.
    /// </summary>
    public string? Details { get; init; }

    /// <summary>
    /// Image URL or local path.
    /// </summary>
    public string? Image { get; init; }

    /// <summary>
    /// Estimated population. Use -1 when unknown.
    /// </summary>
    public int Population { get; init; }

    /// <summary>
    /// Geographic latitude for mapping, if available.
    /// </summary>
    public double? Latitude { get; init; }

    /// <summary>
    /// Geographic longitude for mapping, if available.
    /// </summary>
    public double? Longitude { get; init; }

    /// <summary>
    /// Create a new Monkey instance.
    /// </summary>
    /// <param name="name">Common name (required).</param>
    /// <param name="location">Location or habitat.</param>
    /// <param name="details">Descriptive details.</param>
    /// <param name="image">Image URL or path.</param>
    /// <param name="population">Estimated population, or -1 if unknown.</param>
    /// <param name="latitude">Latitude coordinate.</param>
    /// <param name="longitude">Longitude coordinate.</param>
    public Monkey(string name, string? location = null, string? details = null, string? image = null, int population = -1, double? latitude = null, double? longitude = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Location = location;
        Details = details;
        Image = image;
        Population = population;
        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Returns a human-friendly multi-line summary including small ASCII art.
    /// </summary>
    public override string ToString()
    {
        var popText = Population >= 0 ? Population.ToString() : "Unknown";
        var coords = (Latitude.HasValue && Longitude.HasValue)
            ? $"Lat: {Latitude.Value:F5}, Lon: {Longitude.Value:F5}"
            : "Coordinates: —";

        var art =
@"  _._
 (o o)
  / \\
 (___)";

        return $"{Name} ({Location ?? "—"})\nPopulation: {popText}\n{coords}\n\n{Details ?? string.Empty}\n\n{art}";
    }
}
