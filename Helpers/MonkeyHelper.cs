using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using MyMonkeyApp.Models;

namespace MyMonkeyApp.Helpers;

/// <summary>
/// Provides in-memory monkey data and query helpers. Tracks access counts for each monkey.
/// </summary>
public static class MonkeyHelper
{
    // In-memory canonical list of monkey species. Use this as the source of truth.
    private static readonly List<Monkey> _monkeys = new()
    {
        new Monkey("Proboscis Monkey", "Borneo", "A large-nosed monkey found in mangrove forests.", null, 10000, 1.53100, 114.0),
        new Monkey("Golden Snub-nosed Monkey", "China", "Striking golden fur and lives in mountainous forests.", null, 15000, 33.0, 108.0),
        new Monkey("Capuchin", "Central/South America", "Highly intelligent New World monkey often seen using tools.", null, 300000, -10.0, -60.0),
        new Monkey("Howler Monkey", "South America", "Known for loud howls that travel through the forest.", null, 50000, -3.0, -58.0),
        new Monkey("Spider Monkey", "Central/South America", "Long limbs and tail, excellent brachiators.", null, 120000, -5.0, -75.0),
        new Monkey("Colobus Monkey", "Africa", "Black-and-white colobus monkeys are leaf-eating Old World monkeys.", null, 80000, 0.5, 37.0),
        new Monkey("Squirrel Monkey", "Central/South America", "Small, agile monkeys often found in large troops.", null, 200000, -1.5, -54.0),
        new Monkey("Mandrill", "Central Africa", "One of the largest monkeys with colorful face markings.", null, 10000, 2.5, 15.0),
        new Monkey("Rhesus Macaque", "Asia", "Widespread macaque species often found near human settlements.", null, 1000000, 28.6, 77.2),
        new Monkey("Hanuman Langur", "Indian Subcontinent", "Also known as the gray langur; common in South Asia.", null, 500000, 22.0, 79.0),
        new Monkey("Emperor Tamarin", "Amazon", "Small tamarin with a distinctive white mustache.", null, 40000, -3.0, -60.0),
        new Monkey("Common Marmoset", "Brazil", "Tiny New World monkey often kept in captivity.", null, 150000, -12.0, -55.0),
        new Monkey("Woolly Monkey", "South America", "Thick-furred monkeys that live in the canopy.", null, 30000, -4.0, -70.0),
        new Monkey("Titi Monkey", "South America", "Monogamous New World monkeys often found in pairs.", null, 25000, -6.0, -62.0),
        new Monkey("Uakari", "Amazon", "Short-tailed monkey with a bright red face.", null, 12000, -2.0, -66.0),
    };

    // Thread-safe access counter keyed by normalized monkey name.
    private static readonly ConcurrentDictionary<string, int> _accessCounts = new(StringComparer.OrdinalIgnoreCase);

    private static readonly Random _rng = new();

    /// <summary>
    /// Returns a shallow copy list of all monkeys (so callers may enumerate or modify without affecting the internal store).
    /// </summary>
    public static List<Monkey> GetMonkeys() => new(_monkeys);

    /// <summary>
    /// Finds a monkey by case-insensitive name. If found, increments its access count.
    /// Returns null when not found.
    /// </summary>
    public static Monkey? GetMonkeyByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var monkey = _monkeys.FirstOrDefault(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
        if (monkey is not null)
        {
            IncrementAccess(monkey.Name);
        }

        return monkey;
    }

    /// <summary>
    /// Returns a random monkey or null if the collection is empty. Increments the access count for the selected monkey.
    /// </summary>
    public static Monkey? GetRandomMonkey()
    {
        if (_monkeys.Count == 0) return null;
        var idx = _rng.Next(0, _monkeys.Count);
        var selected = _monkeys[idx];
        IncrementAccess(selected.Name);
        return selected;
    }

    /// <summary>
    /// Returns how many times the named monkey has been accessed via the helper methods.
    /// Case-insensitive. Returns 0 for unknown monkeys.
    /// </summary>
    public static int GetMonkeyAccessCount(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return 0;
        return _accessCounts.TryGetValue(name.Trim(), out var count) ? count : 0;
    }

    private static void IncrementAccess(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        _accessCounts.AddOrUpdate(name.Trim(), 1, (_, existing) => existing + 1);
    }
}
