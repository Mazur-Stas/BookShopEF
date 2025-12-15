namespace Storage.Interfaces;


public interface IDescriptionValidatorService
{
    bool ContainsBannedWords(string text);
}