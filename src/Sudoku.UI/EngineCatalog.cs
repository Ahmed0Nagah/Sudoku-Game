using System;
using Sudoku.Contracts;
using Sudoku.Functional;
using Sudoku.Imperative;

namespace Sudoku.UI;

/// <summary>
/// Catalog of <see cref="ISudokuEngine"/> implementations selectable in the UI.
/// </summary>
public static class EngineCatalog
{
    /// <summary>
    /// Gets the names of all registered Sudoku engines.
    /// </summary>
    public static readonly string[] Names =
    {
        "Imperative",
        "Functional",
    };

    /// <summary>
    /// Creates a new <see cref="ISudokuEngine"/> instance for the specified engine <paramref name="name"/>.
    /// </summary>
    /// <param name="name">The engine name from <see cref="Names"/>.</param>
    /// <returns>An <see cref="ISudokuEngine"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not registered.</exception>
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
