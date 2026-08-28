namespace AgapeApps.EzraReader.Publications.Models;

using System;
using System.Runtime.CompilerServices;

public readonly struct WordToken
{
    public string Word { get; }
    public char Punctuation { get; }
    public byte OrpIndex { get; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public WordToken(string word, char punctuation)
    {
        Word = word;
        Punctuation = punctuation;
        OrpIndex = (byte)OrpCalculator.Calculate(word);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public WordToken(string word, char punctuation, byte orpIndex)
    {
        Word = word;
        Punctuation = punctuation;
        OrpIndex = orpIndex;
    }

    public PauseType PauseType => Punctuation switch
    {
        '.' or '!' or '?' => PauseType.Long,
        ',' or ';' or ':' => PauseType.Short,
        _ => PauseType.None
    };

    public bool HasPause => PauseType != PauseType.None;
    public override string ToString()
        => $"{Word}{Punctuation}";
}

public readonly ref struct WordTokenRef
{
    public ReadOnlySpan<char> Word { get; }
    public char Punctuation { get; }
    public byte OrpIndex { get; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public WordTokenRef(ReadOnlySpan<char> word, char punctuation)
    {
        Word = word;
        Punctuation = punctuation;
        OrpIndex = (byte)OrpCalculator.Calculate(word);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public WordToken ToToken()
    {
        return new WordToken(
            Word.ToString(),
            Punctuation,
            OrpIndex);
    }

    public PauseType PauseType => Punctuation switch
    {
        '.' or '!' or '?' => PauseType.Long,
        ',' or ';' or ':' => PauseType.Short,
        _ => PauseType.None
    };

    public bool HasPause => PauseType != PauseType.None;
}

public enum PauseType : byte
{
    None = 0,
    Short = 1,
    Long = 2
}