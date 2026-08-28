namespace AgapeApps.EzraReader.Publications.Helpers;

public static class PauseCalculator
{
    public static int Calculate(WordToken token, int wpm)
    {
        int baseInterval = 60000 / wpm;

        return token.Punctuation switch
        {
            '.' or '?' or '!' => baseInterval * 3,
            ',' or ';' or ':' => baseInterval * 2,
            _ => baseInterval
        };
    }
}