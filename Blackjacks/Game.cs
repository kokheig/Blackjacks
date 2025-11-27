using Blackjacks.Models;
using Blackjacks.Views;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Security.Principal;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Blackjacks;

 class Game
{
    #region Constructor

    private Deck deck = new();

    public readonly Player  player = new("Alie");

    //public readonly Player player2 = new("Howard");

    //private List<Player> Players = [];

    private readonly Hand dealer = new();

    #endregion

    #region Methods
    private void Dummies()
    {
        player.BetDenoms.Add(new Chip(ChipDenomination.One));

        Chip removeChip = new (ChipDenomination.One);
        player.RemoveChip(removeChip);

        //for (int i = 0; i < player.BetDenoms.Count; i++)
        //{
        //    player.RemoveChip(player.BetDenoms[i]);
        //}
    }

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var game = new Game();
        game.StartGame();
        //game.Dummies();
    }

    public void StartGame()
    {
        Console.WriteLine($"Welcome {player.Name}");

        //Show the count for each denomination in the player's hand
        DisplayChipCounts();
        DisplayPlayerBalance(player, player.TotalChipsValue);

        //To select: 1)Exchange 2)Topup 3)Skip
        string selected = ExchangeOrTopUp();

        if (selected == "Exchange Chip" && player.ExchangeChip(AskForChip("ColourUpOrDown"), AskToColourUpOrDown()) == false)
        {
            if(player.ExchangeChip(AskForChip("ColourUpOrDown"), AskToColourUpOrDown()) == false)
            {
                if (TopUpMessage() == "Yes")
                {
                    player.AddChip(new Chip(AskForChip("TopUp")));
                    DisplayChipCounts();
                    DisplayPlayerBalance(player, player.TotalChipsValue);
                }
            }
        }
        else if (selected == "Top Up")
        {
            Console.WriteLine("Please select 1–6 to top up: ");

            player.AddChip(new Chip(AskForChip("TopUp")));
            DisplayChipCounts();
            DisplayPlayerBalance(player, player.TotalChipsValue);
        }

        deck.Shuffle();

        //2) Duel
        CheckHasBetDenom(player);
        /*Console.WriteLine(player.Hands[0].Bet.Sum(c=>(int)c.Denomination)+5); //???

        ////player.Hands[0].Bet.Add(new Chip(ChipDenomination.Fifty));          //???

        //player.Hands[0].Bet.AddRange(player.BetDenoms);                       //???

        //Console.WriteLine(player.Hands[0].Bet.Sum(c => (int)c.Denomination) );//???

        //player.BetDenoms.Add(new Chip(ChipDenomination.Fifty));               //???

        //Console.WriteLine("list of chips:");                                  //???
        //Console.WriteLine(string.Join(",",player.BetDenoms));                 //???
        */
         
        //Dealt two cards, and to foreach players...
        for (int i = 0; i < 2; i++)
        {
            //player.Hands[0].Add(deck.Draw());
            dealer.Add(deck.Draw());
        }

        Card drewFirst = new("♠", "2");
        Card drewSecond = new("♦", "2");
        player.Hands[0].Add(drewFirst);
        player.Hands[0].Add(drewSecond);

        /*player1.playerHands.Add()

        //Card drewFirst = new("Spade", "A");
        //Card drewSecond = new("Queen", "Q");

        //Card drewThird = new("Diamond", "10");
        //Card drewFourth = new("Club", "Q");

        //player1.Hand.Add(drewFirst);
        //player1.Hand.Add(drewSecond);

        //dealer.Add(drewThird);
        //dealer.Add(drewFourth);*/

        DisplayHand("Player", player.Hands[0]);
        //DisplayHand("Dealer", dealer);
        
        //3) Check blackjack
        if (CheckInitialBlackJacks(player, dealer) != true)
        {
            //4) Without blackjack winner, then player's turn
            bool splited = false;

            for (int i = 0; i < player.Hands.Count; i++)
            {
                //This is the switcher, squence check from left to right
                if (splited)
                {
                    i--;
                    splited = false;
                }

                while (true)
                {
                    string choice = GetUserAvailableActions(player, i);
                    if (choice == "HIT")
                    {
                        Card drawnCard = deck.Draw();
                        player.Hands[i].Add(drawnCard);
                        Console.WriteLine($"Drawn:{drawnCard}\nHand {i}'s score: {player.Hands[i].Score}");

                        //check bust and than next of the hand immediately
                        if (player.Hands[i].IsBusted)
                            break;
                    }
                    else if (choice == "STAND")
                        break;

                    else if (choice == "DOUBLE DOWN")
                    {
                        player.DoubleDown(player, deck, i);
                        break;
                    }
                    else if (choice == "SPLIT")
                    {
                        splited = true;
                        player.SplitHand(player, deck, i);
                        DisplayHand("Player", player.Hands[i]);
                        DisplayHand("Player", player.Hands[i + 1]);
                        break;
                    }
                }
            }
            ////4) Without blackjack winner, then player's turn
            //do
            //{
            //    string choice = GetUserAvailableActions(player);

            //    if(choice == "HIT")
            //    {
            //        player.Hand.Add(deck.Draw());
            //        DisplayHand("Player", player.Hand);

            //        //check if bursts than 
            //        if (player.Hand.Score > 21)
            //            break;
            //    }
            //    else if(choice == "STAND")
            //        player.IsStoond = true;

            //    else if (choice == "DOUBLE DOWN")
            //        player.Hand.DoubleDown(player, deck);

            //    else if (choice == "SPLIT")
            //        player.Hand.Split(player.Hand[i], deck);

            //    //else if (choice == "SURRENDER")
            //    //{

            //    //}

            //} while (!player.IsStoond) ;
        }

        // While all Players round resolved than dealer's turn
        while (dealer.Score < 17)
            dealer.Add(deck.Draw());

        //5) Determine winners
        DetermineWinner(player);

        DisplayHand("Dealer", dealer);

        DisplayChipCounts();

        //6)Round to resolve
        ResetGame();
        
        /*if (CheckInitialBlackJacks() == false)
        //{
        //    //4)Without blackjack winner, then player's turn

        //    var availableActions = GetAvailableActions(player1.Hand, player1.TotalChipsValue, player1.BetDenoms.Sum(currentBet => (int)currentBet.Denomination));

        //    foreach (var action in availableActions)
        //    {
        //        int count = 1;
        //        if (action.Value)
        //        {
        //            Console.WriteLine($"{count}: {action.Key}");
        //            count++;
        //        }
        //    }

        //    if (availableActions["Double Down"])
        //    {
        //        Console.WriteLine("You can double down.");
        //    }

        //    while (player1.Hand.Score < 21)
        //    {
        //        Console.Write("Hit or Stand? ");
        //        var choice = Console.ReadLine()?.ToLower();

        //        if (choice == "hit")
        //        {
        //            player1.Hand.Add(deck.Draw());
        //            DisplayHand("Player", player1.Hand);
        //        }
        //        else
        //            break;
        //    }

        //    while (dealer.Score < 17)
        //        dealer.Add(deck.Draw());

        //    DisplayHand("Dealer", dealer);

        //    //5) Determine winners

        //    DetermineWinner();
        //    DisplayChipCounts();
        //}

        //6)Round to resolve 
        //ResetGame();*/
    }

    private static void CheckHasBetDenom(Player player)
    {
        while (true)
        {
            ChipDenomination selectedBetAmount = GetBetAmount();

            bool hasBetDenom = player.CheckEnoughChips(selectedBetAmount);

            if (hasBetDenom == true)
            {
                for (int i = 0; i < player.BetDenoms.Count; i++)
                    player.RemoveChip(player.BetDenoms[i]);

                Console.WriteLine(player.TotalChipsValue);

                Hand initialBet = new(player.BetDenoms);
                player.Hands.Add(initialBet);
                break;
            }
            //Topup
            else if (TopUpMessage() == "Yes")
                player.AddChip(new Chip(AskForChip("TopUp")));
        }
    }

    private static bool CheckInitialBlackJacks(Player player, Hand dealerHand) => player.Hands[0].IsBlackJack || dealerHand.IsBlackJack;

    private void DetermineWinner(Player player)
    {
        int handIndex = player.Hands.Count;

        for (int i = 0; i < handIndex; i++)
        {
            Outcome outcome = EvaluateOutcome(player, dealer, i);

            HandlePayout(player, outcome);

            Console.WriteLine(player.Hands[i]);

            ShowOutcomeMessage(outcome);
        }
    }

    private static Outcome EvaluateOutcome(Player player, Hand dealerHand, int handIndex)
    {
        if (player.Hands[handIndex].IsBlackJack && dealerHand.IsBlackJack)
            return Outcome.Push;

        else if(player.Hands[handIndex].IsBlackJack)
            return Outcome.Blackjack;

        else if (player.Hands[handIndex].Score > 21)
            return Outcome.Bust;                                    //loss

        else if (dealerHand.Score > 21)
            return Outcome.DealerBust;                              //win

        else if (dealerHand.Score > player.Hands[handIndex].Score)
            return Outcome.Loss;                                    //loss

        else if (player.Hands[handIndex].Score > dealerHand.Score)  //win
            return Outcome.Win;

        else
            return Outcome.Push;

        /*if (player.Hands[handIndex].Score == 21 && (dealerHand.Score < player.Hands[handIndex].Score) )
            return Outcome.Blackjack;

        if (player.Hands[handIndex].Score == 21 && dealerHand.Score >21)
            return Outcome.Blackjack;

        if (player.Hands[handIndex].Score > 21)//This is consider as busted, regardless dealer turn later
            return Outcome.Bust;//loss

        else if (dealerHand.Score > 21)
            return Outcome.DealerBust;

        else if (dealerHand.Score > player.Hands[handIndex].Score)
            return Outcome.Loss;//loss

        else if (player.Hands[handIndex].Score > dealerHand.Score)
            return Outcome.Win;

        else if (player.Hands[handIndex].Score < dealerHand.Score)
            return Outcome.Loss;

        else
            return Outcome.Push;
        */
    }

    private static void HandlePayout(Player player, Outcome outcome)
    {
        int initialBetDenoms = player.BetDenoms.Sum(c => (int)c.Denomination);

        if (outcome == Outcome.Blackjack)
        {
            int blackjackWon = (int)Math.Ceiling((player.BetDenoms.Sum(c => (int)c.Denomination)) * 1.5);

            int excessWon = blackjackWon - initialBetDenoms;

            var filteredDenoms = Enum.GetValues<ChipDenomination>()
                             .Cast<ChipDenomination>()
                             .Where(d => (int)d <= excessWon)
                             .OrderByDescending(d => (int)d);
            int sum = 0;
            int count = 0;
            int tempValue = excessWon;

            foreach (var filteredDenom in filteredDenoms)
            {
                if(excessWon == 0)
                    break;

                else if (excessWon % (int)filteredDenom == 0)
                {
                    count = excessWon / (int)filteredDenom;

                    excessWon -= count * (excessWon / count);

                    for (int i = 0; i < count; i++) 
                        player.AddChip(new Chip(filteredDenom));

                }
                else if (excessWon >= sum && sum <= tempValue)
                {
                    player.AddChip(new Chip(filteredDenom));

                    excessWon -= (int)filteredDenom;

                    sum += (int)filteredDenom;
                }
                else
                    continue;
            }

            foreach (var c in player.BetDenoms)
                player.AddChip(c);

            // Get new chip after won
            player.AddChip(new Chip((ChipDenomination)initialBetDenoms));
        }
        else if (outcome == Outcome.Win || outcome == Outcome.DealerBust)
        {
            // Return/get back the original bet
            foreach (var c in player.BetDenoms)
                player.AddChip(c);

            // Get new won of chip
            player.AddChip(new Chip((ChipDenomination)initialBetDenoms));
        }
        else if (outcome == Outcome.Push)
        {
            // Return original bet
            foreach(var c in player.BetDenoms)
                player.AddChip(c);  
        }
        //case Outcome.Loss : No chips needs to be returned
    }

    private void ResetGame()
    {
        deck = new Deck();
        //player.Hand.Clear();
        player.Hands.Clear();
        dealer.Clear();
        player.BetDenoms.Clear();//??

        Console.WriteLine("\n---------------------");

        Console.Write("|New game started!  |\n");
        Console.WriteLine("---------------------");

        StartGame();
    }
    //============================================= HOW CAN WE STRUCTURE THE CODE BELOW WITHIN A VIEW CLASS?? ===================================================================
    private void DisplayChipCounts() =>
    player.ChipCounts
    .OrderBy(entry => entry.Key)
    .ToList()
    .ForEach(entry => Console.WriteLine($"{entry.Key}: {entry.Value} chips"));

    public static void DisplayHand(string name, Hand hand)
    {
        Console.WriteLine($"{name}'s Hand:");
        foreach (var card in hand.Cards)
            Console.WriteLine($" - {card}");

        Console.WriteLine($"Total: {hand.Score}\n");
    }
    
    public static string ExchangeOrTopUp()
    {
        var option = new Dictionary<string, string>
        {
            {"1", "Exchange Chip" },
            {"2", "Top Up" },
            {"3", "Skip" }
        };

        Console.WriteLine("Would you like to Exchange or Top Up?");
        Console.WriteLine("Enter 1 for Exchange, 2 for Top Up, 3 for Skip:");

        while (true)
        {
            var input = Console.ReadLine();

            if (input != null &&  option.TryGetValue(input, out string? value))
                return value;

            else
                Console.WriteLine("❌ Invalid input. Please enter 1 or 2.");
        }
    }

    public static string TopUpMessage()
    {
        var option = new Dictionary<string, string>
        {
            {"Y", "Yes" },
            {"N", "No" }
        };

        Console.WriteLine("Would you like to Top-Up?(Y/N)");
        Console.WriteLine("Enter y for \"Yes\", n for \"No\": ");

        while (true)
        {
            var input = Console.ReadLine()?.ToUpper();
            if (input != null && option.TryGetValue(input, out string? value))
                return value;
            else
                Console.WriteLine("❌ Invalid input. Please enter y or n.");
        }
    }
    
    public static void ShowOutcomeMessage(Outcome outcome)
    {
        switch (outcome)
        {
            case Outcome.Blackjack:
                Console.WriteLine("Blackjack! Player wins!");//win at special rate(3:2)
                break;
            case Outcome.Win:
                Console.WriteLine("Player wins!");//win
                break;
            case Outcome.Loss:
                Console.WriteLine("Dealer wins!");//loss
                break;
            case Outcome.Bust:
                Console.WriteLine("Busted! Dealer wins!");//loss
                break;
            case Outcome.DealerBust:
                Console.WriteLine("Busted! Player wins!");//win
                break;
            case Outcome.Push:
                Console.WriteLine("It's a tie!");
                break;
            default:
                break;
        }
    }
    
    public static ChipDenomination GetBetAmount()
    {
        Console.WriteLine("\nWelcome, please place your bet amount below");
        Console.WriteLine($"1) ${(int)ChipDenomination.One}, 2) ${(int)ChipDenomination.Five}, 3) ${(int)ChipDenomination.Ten}, 4) ${(int)ChipDenomination.TwentyFive}, 5) ${(int)ChipDenomination.Fifty}, 6) ${(int)ChipDenomination.Hundred}");

        while (true)
        {
            var input = Console.ReadLine();
            if (int.TryParse(input, out int number))
            {
                switch (number)
                {
                    case 1: return ChipDenomination.One;
                    case 2: return ChipDenomination.Five;
                    case 3: return ChipDenomination.Ten;
                    case 4: return ChipDenomination.TwentyFive;
                    case 5: return ChipDenomination.Fifty;
                    case 6: return ChipDenomination.Hundred;
                    default:
                        Console.WriteLine("❌ Invalid choice. Please select 1–6.");
                        break;
                }
            }
            else
                Console.WriteLine("❌ Invalid number.");
        }
    }

    public static void DisplayPlayerBalance(Player player, int balance) => Console.WriteLine($"{player.Name} your balance is ${balance}");

    public static ChipDenomination AskForChip(string intendedPurpose)
    {
        var options = new Dictionary<int, ChipDenomination>
        {
            { 1, ChipDenomination.One },
            { 2, ChipDenomination.Five },
            { 3, ChipDenomination.Ten },
            { 4, ChipDenomination.TwentyFive },
            { 5, ChipDenomination.Fifty },
            { 6, ChipDenomination.Hundred }
        };

        if (intendedPurpose == "ColourUpOrDown")
            Console.WriteLine("Select denomination below to Exchange: ");
        else
            Console.WriteLine("Select denomination below to Top-Up: ");

        foreach (var option in options)
            Console.WriteLine($"{option.Key}) ${(int)option.Value}");

        while (true)
        {
            var input = Console.ReadLine();
            if (int.TryParse(input, out int number) && options.TryGetValue(number, out ChipDenomination value))
                return value;
            //if (int.TryParse(input, out int number) && options.ContainsKey(number))
            //    return options[number];
            else
                Console.WriteLine("❌ Invalid choice. Please select a number between 1 and 6.");
        }
    }

    public static string GetUserAvailableActions(Player player, int handNumber)
    {
        string choice = string.Empty;
        var availableActions = GetAvailableActions(player, handNumber, player.TotalChipsValue, player.BetDenoms.Sum(currentBet => (int)currentBet.Denomination));
        foreach (var action in availableActions)
        {
            if (action.Value)
                Console.WriteLine($"Available option: {action.Key}");
        }

        // Loop until valid input is received
        do
        {
            Console.Write("Enter/Type your option: ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input. Please enter a valid option.");
                continue;
            }

            choice = input.ToUpper();

            if (!availableActions.ContainsKey(choice))
            {
                Console.WriteLine($"'{choice}' is currently not available. Try another option.");
                continue;
            }

            break; // Valid and available choice

        } while (true);

        return choice;  
    }

    public static Dictionary<string, bool> GetAvailableActions(Player player,int handIndex, int playerBalance, int currentBet)
    {
        var actions = new Dictionary<string, bool>
        {
            { "HIT", true },
            { "STAND", true },
            { "DOUBLE DOWN", false },
            { "SPLIT", false },
            { "SURRENDER", false }
        };

        if (player.CheckEnoughChips((ChipDenomination)currentBet) != false && player.Hands[handIndex].Cards.Count == 2)
        {
            if (playerBalance >= currentBet)
                actions["DOUBLE DOWN"] = true;

            if (player.Hands[handIndex].Cards[0].Rank == player.Hands[handIndex].Cards[1].Rank)
                actions["SPLIT"] = true;
        }

        /*if (player.Hands[handNumber].Cards.Count == 2)
        //{
        //    if (playerBalance >= currentBet && player.CheckEnoughChips((ChipDenomination)currentBet, player.Hands[handNumber].Bet))
        //        actions["DOUBLE DOWN"] = true;

        //    if (player.CanSplit(handNumber) && player.CheckEnoughChips((ChipDenomination)currentBet, player.Hands[handNumber].Bet))
        //        actions["SPLIT"] = true;

        //    //if (playerBalance >= currentBet && player.Chips.Any(c => (int)c.Denomination == currentBet))
        //    //    actions["DOUBLE DOWN"] = true;

        //    //if (player.PlayerHands[handNumber].CanSplit() && playerBalance >= currentBet)
        //    //    actions["SPLIT"] = true;

        //    //actions["SURRENDER"] = true;
        }*/
        return actions;
    }

    public static string AskToColourUpOrDown()
    {
        var options = new Dictionary<string, string>
        {
            { "1", "Colour Up" },
            { "2", "Colour Down" }
        };

        Console.WriteLine("\nWould you like to Colour Up or Colour Down?");
        Console.WriteLine("Enter 1 for Colour Up, 2 for Colour Down:");

        while (true)
        {
            var input = Console.ReadLine();

            if (input != null && options.TryGetValue(input, out string? value))
            {
                Console.WriteLine($"✅ You selected: {value}");
                return value;
            }
            else
                Console.WriteLine("❌ Invalid input. Please enter 1 or 2.");
        }
    }

    #endregion
}
