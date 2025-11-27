using Blackjacks.Views;
using System.Numerics;

namespace Blackjacks.Models;

public class Hand
{
    #region Constructor

    public Hand() { }

    public Hand(List<Chip> initialBet) => Bet.AddRange(initialBet);

    #endregion

    #region Properties

    // A list of chips for this hand
    public List<Chip> Bet { get; set; } = [];

    public int BetAmount => Bet.Sum(c => (int)c.Denomination);

    public IList<Card> Cards { get; } = [];//private readonly IList<Card> _cards = [];

    public int CardsCount => Cards.Count;

    public bool IsBusted => Score > 21;

    public bool IsBlackJack => CardsCount == 2 && Score == 21;

    public int Score
    {
        get
        {
            int score = 0, aceCount = 0;

            foreach (var card in Cards)
            {
                if (card.Rank == "A")
                {
                    score += 11;
                    aceCount++;
                }
                else if (int.TryParse(card.Rank, out int value))
                    score += value;
                else
                    score += 10; // J, Q, K
            }

            while (score > 21 && aceCount-- > 0)
                score -= 10;

            return score;
        }
    }

    #endregion

    #region Methods

    public void Add(Card card) => Cards.Add(card);

    public void Clear() => Cards.Clear();

    public override string ToString()
    {
        return $"\nHand: [{string.Join(",", Cards)}] | Bet : {string.Join("+", Bet.Select(c => c.Denomination))} = ${BetAmount}";
    }

    #endregion

}
