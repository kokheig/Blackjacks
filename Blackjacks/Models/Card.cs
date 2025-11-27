namespace Blackjacks.Models;

public class Card(string suit, string rank)
{
    #region Properties
    public string Suit { get; private set; } = suit;//***
    public string Rank { get; private set; } = rank;//***
    #endregion

    #region Methods
    // - Default string representation
    // - Every class in C# inherits from System.Object, which includes a default ToString() method.
    // - That default method returns the class name — not very useful for custom objects.
    // - By using override, we're telling the compiler:
    // - "I want to replace the default behavior with my own version."

    public override string ToString() => $"{Rank}{Suit}";
    #endregion
}
