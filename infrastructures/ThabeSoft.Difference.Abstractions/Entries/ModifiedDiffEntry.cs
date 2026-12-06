using System.Diagnostics.CodeAnalysis;

namespace ThabeSoft.Difference.Entries;


public sealed record class ModifiedDiffEntry : DiffEntry
{
    internal ModifiedDiffEntry() { }

    public required object OldValue { get; init; }
    public required object NewValue { get; init; }


    public bool TryGetValue<TValue>([NotNullWhen(true)] out TValue old, [NotNullWhen(true)] out TValue @new)
    {
        if (OldValue is TValue oldTValue && NewValue is TValue newTValue)
        {
            old = oldTValue;
            @new = newTValue;
            return true;
        }

        old = default!;
        @new = default!;
        return false;
    }
}