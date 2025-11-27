namespace Blackjacks.Models;

public enum Outcome
{
    Blackjack,   // Player wins with a natural 21
    Win,         // Player wins with a higher hand than dealer
    Loss,        // Player loses to dealer
    Push,        // Tie — both hands are equal
    Bust,        // Player busts (goes over 21)
    DealerBust,  // Dealer busts, player wins
    Surrender,   // Player surrenders and loses half the bet
}