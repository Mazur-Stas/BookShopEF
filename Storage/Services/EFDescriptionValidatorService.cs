using Storage.Interfaces;

namespace Storage.Services;


public class EFDescriptionValidatorService : IDescriptionValidatorService
{
    private readonly List<string> _bannedWords = new()
    {
        "hate", "bomb", "virus", "kill" 
    };

    public bool ContainsBannedWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        string lower = text.ToLower();

        return _bannedWords.Any(b => lower.Contains(b));
    }
}