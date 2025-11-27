namespace Blackjacks.Models;

 public class Deck
{
    #region Field

    //public List<Card> Cards { get; } = new List<Card>(); //Prevent external modification can make it read only
    //public List<Card> Cards { get; private set; } //Prevent external modification can make it read only
   
    private List<Card> _cards = [];

    #endregion

    // Deck of card creation
    #region Constructor
    public Deck()
    {
        string[] suits = ["♥", "♦", "♣", "♠"];//"Heart", "Diamond", "Club", "Spade"
        string[] ranks = ["A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K"];

        foreach (var suit in suits)
        {
            foreach (var rank in ranks)
                _cards.Add(new Card(suit, rank));
        }
    }
    #endregion

    #region Properties

    public int CountCards => _cards.Count;

    #endregion

    #region Method

    public void Shuffle()
    {
        Random random = new();
        _cards = [.. _cards.OrderBy(c => random.Next())];

    }

    public Card Draw()
    {
        if (_cards.Count == 0)
            throw new InvalidOperationException("Deck is empty.");

        Card card = _cards[0];//Drawn from top of a deck??
        _cards.RemoveAt(0);
        return card;
    }

    #endregion
}
