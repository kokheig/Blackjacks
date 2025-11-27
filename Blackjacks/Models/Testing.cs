
namespace Blackjacks.Models;
public class Chipz
{
    public int Value { get; set; }
    public Chipz(int value) => Value = value;
}

public class Hands
{
    public List<int> Cards { get; private set; } = [];
    public List<Chipz> Bet { get; private set; } = [];

    public Hands(List<Chipz> initialBet)
    {
        Bet.AddRange(initialBet);
    }

    public int BetAmount()
    {
        int total = 0;
        foreach (var chip in Bet)
            total += chip.Value;
        return total;
    }

    public void AddCard(int card)
    {
        Cards.Add(card);
    }

    public override string ToString()
    {
        return $"Hand: [{string.Join(",", Cards)}] | Bet = ${BetAmount()}";
    }
}

public class Players
{
    public List<Hands> Hands { get; private set; } = [];

    public void PlaceInitialBet(List<Chipz> chips)
    {
        Hands.Add(new Hands(chips));
    }

    public void SplitHand(int handIndex)
    {
        Hands original = Hands[handIndex];
        if (original.Cards.Count == 2 && original.Cards[0] == original.Cards[1])
        {
            // Create new hand with same bet
            List<Chipz> newBet = [.. original.Bet];

            Hands newHand = new(newBet);

            // Move one card to new hand
            int cardToMove = original.Cards[1];
            original.Cards.RemoveAt(1);
            newHand.AddCard(cardToMove);

            Hands.Add(newHand);
        }
    }
}

class Program
{
    static void Mainz()
    {
        // Player starts with $10 bet
        Players player = new Players();
        player.PlaceInitialBet([new(10)]);

        // Deal two 8s
        player.Hands[0].AddCard(8);
        player.Hands[0].AddCard(8);

        Console.WriteLine("Before Split:");
        foreach (var hand in player.Hands)
            Console.WriteLine(hand);

        // Split the hand
        player.SplitHand(0);

        Console.WriteLine("\nAfter Split:");
        foreach (var hand in player.Hands)
            Console.WriteLine(hand);
    }
}