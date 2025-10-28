using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class ParserHelper
{
    public static Vector2 ParseCoord(string s, string context)
    {
        var parts = s.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim()).ToArray();
        if (parts.Length < 2) throw new FormatException($"Invalid coord ({context}): '{s}'");
        if (!float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x))
            throw new FormatException($"Invalid coord X ({context}): '{parts[0]}'");
        if (!float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
            throw new FormatException($"Invalid coord Y ({context}): '{parts[1]}'");
        return new Vector2(x, y);
    }

    public static IEnumerable<int> ParseIndexList(string s)
    {
        var parts = s.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim()).ToArray();
        foreach (var p in parts)
        {
            if (int.TryParse(p, NumberStyles.Integer, CultureInfo.InvariantCulture, out int idx))
                yield return idx;
            else
                throw new FormatException($"Invalid index in list: '{p}'");
        }
    }

    public static (int a, int b) ParsePair(string s, string context)
    {
        var parts = s.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim()).ToArray();
        if (parts.Length < 2) throw new FormatException($"Invalid pair ({context}): '{s}'");
        if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int a))
            throw new FormatException($"Invalid int a ({context}): '{parts[0]}'");
        if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int b))
            throw new FormatException($"Invalid int b ({context}): '{parts[1]}'");
        return (a, b);
    }
    
    public static int ParseIntLine(string s, string context)
    {
        if (int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
            return v;
        throw new FormatException($"Invalid integer for {context}: '{s}'");
    }
}