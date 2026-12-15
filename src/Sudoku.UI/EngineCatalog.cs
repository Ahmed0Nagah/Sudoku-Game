using System;
using Sudoku.Contracts;
using Sudoku.Functional;
using Sudoku.Imperative;

namespace Sudoku.UI;

public static class EngineCatalog
{
    public static readonly string[] Names =
    {
        "Imperative",
        "Functional",
    };

    public static ISudokuEngine Create(string name)
    {
        switch (name)
        {
            case "Imperative":
                return new ImperativeEngine();
            case "Functional":
                return new FunctionalEngine();
            default:
                throw new ArgumentException($"Unknown engine name: '{name}'.", nameof(name));
        }
    }
}
