
using Blackjacks.Views;
using System;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;

namespace Blackjacks.Models;

public class Player(string name)
{
    #region Field

    private IList<Chip> _chips =
    [
        new Chip(ChipDenomination.One),
        new Chip(ChipDenomination.One),
        new Chip(ChipDenomination.One),
        new Chip(ChipDenomination.One),
        //new Chip(ChipDenomination.One),
        //new Chip(ChipDenomination.Five),
        //new Chip(ChipDenomination.Five),
        new Chip(ChipDenomination.Five),
        new Chip(ChipDenomination.Five),
        new Chip(ChipDenomination.Five),
        new Chip(ChipDenomination.Ten),
        new Chip(ChipDenomination.Ten),
        new Chip(ChipDenomination.Ten),
        new Chip(ChipDenomination.Ten),

        new Chip(ChipDenomination.Fifty),
        new Chip(ChipDenomination.Fifty),
        new Chip(ChipDenomination.Fifty),
        new Chip(ChipDenomination.Fifty),
        new Chip(ChipDenomination.Hundred),
        new Chip(ChipDenomination.Hundred),
        new Chip(ChipDenomination.Hundred)
    ];

    #endregion

    #region Properties

    public string Name { get; set; } = name;

    //public Hand Hand { get; } = new Hand();

    public List<Hand> Hands { get; } = [];

    public List<Chip> BetDenoms { get; private set; } = [];

    public IList<Chip> Chips => _chips;

    public int TotalChipsValue => _chips.Sum(chip => (int)chip.Denomination);

    public Dictionary<ChipDenomination, int> ChipCounts
    {
        get
        {
            return Chips
                .GroupBy(c => c.Denomination)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }

    #endregion

    #region Methods

    //public int BetAmount()
    //{
    //    int total = 0;
    //    foreach (var chip in Bet)
    //    {
    //        //total += chip.Value;
    //        total += (int)chip.Denomination;
    //    }
    //    return total;
    //}
    //===============================================================================
    //public int BetAmount()//???
    //{
    //    int total = 0;
    //    foreach (var chip in Bet)
    //    {
    //        //total += chip.Value;
    //        total += (int)chip.Denomination;
    //    }
    //    return total;
    //}

    //public void PlaceInitialBet(List<Chip> chips) => Hands.Add(new Hand(chips));

    public void DoubleDown(Player player, Deck deck, int handIndex)
    {
        //Remove player's chip
        foreach(var betDenom in player.BetDenoms)
        {
            if(betDenom != null)
                player.RemoveChip(betDenom);     
        }

        //Add extra bet
        player.Hands[handIndex].Bet.AddRange(player.BetDenoms);

        // Availability to draw only one card
        Card drewCard = deck.Draw();
        player.Hands[handIndex].Add(drewCard);
        Console.WriteLine($"You drew: - {drewCard}");

        /* //And thus, force stoond is required
        player.Hands[numberOfHand].IsStand = true;*/
    }

    public void SplitHand(Player player, Deck deck, int handIndex)
    {
        List<Chip> originalBets = [];
        originalBets.AddRange(player.Hands[handIndex].Bet);

        Card card1 = player.Hands[handIndex].Cards[0];
        Card card2 = player.Hands[handIndex].Cards[1];

        //Match bet: In Hand class,  public Hand(int betAmount)=> BetAmount = betAmount;
        Hand newHand1 = new(originalBets);
        newHand1.Add(card1);
        newHand1.Add(deck.Draw());

        //Remove player's chip
        foreach (var betDenom in player.BetDenoms)
        {
            if (betDenom != null)
                player.RemoveChip(betDenom);    
        }

        //To Add Match Bet into new hand: In Hand class,  public Hand(int betAmount)=> BetAmount = betAmount;
        Hand newHand2 = new(player.BetDenoms);

        newHand2.Add(card2);
        newHand2.Add(deck.Draw());

        //Remove current hand index
        player.Hands.Remove(player.Hands[handIndex]);

        player.Hands.Add(newHand1);
        player.Hands.Add(newHand2);

        //==================================================================
        //Card card1 = player.Hands[numberOfHand].Cards[0];
        //Card card2 = player.Hands[numberOfHand].Cards[1];

        //Hand newHand1 = new();
        //newHand1.Add(card1);
        //newHand1.Add(deck.Draw());

        //Hand newHand2 = new();
        //newHand2.Add(card2);
        //newHand2.Add(deck.Draw());

        //player.Hands.Remove(player.Hands[numberOfHand]);

        //player.Hands.Add(newHand1);
        //player.Hands.Add(newHand2);

        /*// Match bets
        //int originalBet = handBets[currentHand];
        //handBets.Remove(currentHand);
        //handBets[newHand1] = originalBet;*/
    }

    public void AddChip(Chip chip) => _chips.Add(chip);

    public void RemoveChip(Chip chip)
    {
        var chipToRemove = _chips.FirstOrDefault(c => c.Denomination == chip.Denomination);
        if (chipToRemove != null)
            _chips.Remove(chipToRemove);

        /*if (TotalChipsValue < (int)chip.Denomination || TotalChipsValue <= 0)
        //    Console.WriteLine("❌ Insufficient chips");
        */
    }

    public bool ExchangeChip(ChipDenomination toChip, string colourUpOrDown)
    {
        if(colourUpOrDown == "Colour Up" )
           return Chip.ColourUp(Chips, toChip);

        else if (colourUpOrDown == "Colour Down")
            return Chip.ColourDown(Chips, toChip);

        return false;
    }

    public bool CheckEnoughChips(ChipDenomination selectedBetAmount)
    {
        BetDenoms.Clear();

        bool hasDenom = Chips.Any(c => c.Denomination == selectedBetAmount);

        if (hasDenom)
        {
            BetDenoms.Add(new Chip(selectedBetAmount));
            return true;
        }

        List<Chip> result = this.CheckHasNoneExistBetDenom(Chips, selectedBetAmount);

        if (result == null || result.Count == 0)
            return false;

        return true;
    }

    private List<Chip> CheckHasNoneExistBetDenom(IList<Chip> chips, ChipDenomination selectedBetAmount)//Remark: Try to using recursive afterwards
    {
        var filteredChips = chips
            .Where(c => (int)c.Denomination < (int)selectedBetAmount)
            .ToList();

        BetDenoms = TryBuildBetDenoms(filteredChips.OrderBy(c => (int)c.Denomination), selectedBetAmount);
        if (BetDenoms.Count > 0)
            return BetDenoms;

        BetDenoms = TryBuildBetDenoms(filteredChips.OrderByDescending(c => (int)c.Denomination), selectedBetAmount);
        return BetDenoms;
    }

    private static List<Chip> TryBuildBetDenoms(IEnumerable<Chip> sortedChips, ChipDenomination selectedBetAmount)
    {
        var sum = 0;
        var result = new List<Chip>();

        foreach (var chip in sortedChips)
        {
            sum += (int)chip.Denomination;
            result.Add(chip);

            if (sum == (int)selectedBetAmount)
                return result;
            else if (sum > (int)selectedBetAmount)
                break;
        }

        return [];
    }

    #endregion
}
