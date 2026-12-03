using System;
using System.Collections.Generic;
using Sudoku.Contracts;
using Sudoku.Imperative;

namespace Sudoku.EngineConformance.Tests;

/// <summary>
/// Registry of <see cref="ISudokuEngine"/> implementations covered by the conformance suite.
/// </summary>
public static class EngineRegistry
{
    public static readonly string[] AllNames =
    {
        "Imperative",
    };

    public static IEnumerable<object[]> EngineNames
    {
        get
        {
            foreach (string name in AllNames)
            {
                yield return new object[] { name };
            }
        }
    }

    public static ISudokuEngine Create(string name)
    {
        switch (name)
        {
            case "Imperative":
                return new ImperativeEngine();
            default:
                throw new ArgumentException($"Unknown engine name: '{name}'.", nameof(name));
        }
    }
}
