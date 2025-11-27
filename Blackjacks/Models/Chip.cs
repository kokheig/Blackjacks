using System.Collections.Generic;
using System.Collections.Immutable;

namespace Blackjacks.Models;

#region Enum
public enum ChipDenomination
{
    One = 1,
    Five = 5,
    Ten = 10,
    TwentyFive = 25,
    Fifty = 50,
    Hundred = 100
}
#endregion

public class Chip(ChipDenomination denomination)
{
    #region Properties

    public ChipDenomination Denomination { get; } = denomination;

    #endregion

    #region Methods

    public static bool ColourUp(IList<Chip> chips, ChipDenomination toChip)
    {
        //IList dont have sort(), so, cast it 
        ((List<Chip>)chips).Sort((a, b) => b.Denomination.CompareTo(a.Denomination));// ascending order

        bool changed = ReplaceFirstCombination(chips, toChip);
        
        if (changed == true)
        {
            //dummiesChips.Sort();
            //((List<Chip>)chips).Sort();
            //_ = chips.OrderBy(c => c.Denomination).ToList();

            //  Console.WriteLine("Updated chips: " + string.Join(", ", chips));
            return true;
        }

        return false;
    }

    private static bool ReplaceFirstCombination(IList<Chip> chips, ChipDenomination target)
    {
        // 1. Convert the current chip list denominations to a List<int> for the search algorithm
        List<int> currentDenominations = [.. chips.Select(c => (int)c.Denomination)];

        var resultDenominations = FindCombination(currentDenominations, (int)target);

        if (resultDenominations != null)
        {
            Console.WriteLine($"Found combination: {string.Join(" + ", resultDenominations)} = {(int)target}");

            // 2. Modify the ORIGINAL LIST

            // Remove the chips whose denominations were part of the combination
            foreach (int num in resultDenominations)
            {
                // Find the FIRST Chip object in the ORIGINAL list with this denomination
                Chip? chipToRemove = chips.FirstOrDefault(c => (int)c.Denomination == num);
                if (chipToRemove != null)
                {
                    // This line removes the actual Chip object from the original list.
                    chips.Remove(chipToRemove);
                }
            }

            // Add the new Chip object to the original list
            chips.Add(new Chip(target));

            return true;
        }

        return false;
    }

    //private static bool ReplaceFirstCombination(List<int> chips, int target)
    //{
    //    var result = FindCombination((List<int>)chips, target);
    //    if (result != null)
    //    {
    //        Console.WriteLine($"Found combination: {string.Join(" + ", result)} = {target}");

    //        // Remove each number in the combination
    //        foreach (int num in result)
    //            chips.Remove((int)(ChipDenomination)num);
    //            //player.RemoveChip(chip((ChipDenomination)num));
    //        //foreach (int num in result)
    //        //{
    //        //    var chipToRemove = chips.FirstOrDefault(c => (int)c.Denomination == num);
    //        //    if (chipToRemove != null)
    //        //        chips.Remove(chipToRemove);
    //        //}

    //        // Add the target value

    //        //player.AddChip(new Chip((ChipDenomination)target));

    //        //chips.Add(target); // ❌ target is int, chips is List<Chip>

    //        chips.Add((int)(ChipDenomination)target);

    //        //chips.Add(new Chip { Denomination = (ChipDenomination)target });

    //        return true;
    //    }

    //    return false;
    //}

    //private static bool ReplaceFirstCombination(List<int> chips, int target)
    //{
    //    var result = FindCombination(chips, target);
    //    if (result != null)
    //    {
    //        Console.WriteLine($"Found combination: {string.Join(" + ", result)} = {target}");

    //        // Remove each number in the combination
    //        foreach (int num in result)
    //            chips.Remove(num);

    //        // Add the target value
    //        chips.Add(target);
    //        return true;
    //    }

    //    return false;
    //}

    public static bool ColourDown(IList<Chip> chips, ChipDenomination toChip)
    {
        var result = FindSeperation(chips, toChip);

        if (result == null)
            return false;
        else
        {
            Console.WriteLine($"Found ${result.Sum(c => (int)c.Denomination)}seperated into: {result.Count} pc's of ${(int)toChip}");

            ChipDenomination chipToRemoveValue = (ChipDenomination)result.Sum(C => (int)C.Denomination);

            var chipToRemove = chips.FirstOrDefault(c => c.Denomination == chipToRemoveValue);

            if (chipToRemove != null)
                chips.Remove(chipToRemove);

            foreach (var num in result)
                chips.Add(num);

            return true;
        }
    }

    private static List<Chip>? FindSeperation(IList<Chip> chips, ChipDenomination toChip)
    {
        int value = (int)toChip;
        
        List<Chip> result = [];

        var sortedChips = chips.OrderBy(c => (int)c.Denomination).ToList();

        var higherThantoChipDenoms = sortedChips
            .Where(c => c.Denomination > toChip)
            .ToList();

        foreach (var denom in higherThantoChipDenoms)
        {
            int denomValue = (int)denom.Denomination;
            int count = denomValue / (int)toChip;

            if((denomValue % (int)toChip) == 0)
            {
                for (int i = 0; i < count; i++)
                    result.Add(new Chip(toChip));

                return result;
            }
        }

        return null;
    }

    private static List<int>? FindCombination(List<int> chips, int target) => FindCombinationRecursive(chips, target, [], 0);

    private static List<int>? FindCombinationRecursive(List<int> chips, int target, List<int> current, int start)
    {
        int sum = current.Sum();
        if (sum == target)
            return [.. current];

        if (sum > target)
            return null;

        for (int i = start; i < chips.Count; i++)
        {
            if (chips[i] == target) continue; //  Skip using the target value itself

            current.Add(chips[i]);
            var result = FindCombinationRecursive(chips, target, current, i + 1);
            if (result != null)
                return result;
            current.RemoveAt(current.Count - 1);
        }

        return null;
    }

    public override string ToString() => $"${(int)Denomination} chip";

    //==========================Do this in UI/View .cs========================================
    public void DisplayChipsColours()//(string text, ConsoleColor color)
    {
        Console.ForegroundColor = GetColorForDenomination(Denomination);
        Console.WriteLine(this.ToString());
        Console.ResetColor(); 
    }

    //==========================Do this in UI/View .cs========================================
    public static ConsoleColor GetColorForDenomination(ChipDenomination denom)
    {
        return denom switch
        {
            ChipDenomination.One => ConsoleColor.Cyan,
            ChipDenomination.Five => ConsoleColor.Green,
            ChipDenomination.Ten => ConsoleColor.Red,
            ChipDenomination.TwentyFive => ConsoleColor.DarkYellow,
            ChipDenomination.Fifty => ConsoleColor.Blue,
            ChipDenomination.Hundred => ConsoleColor.Magenta,
            _ => throw new NotImplementedException(),
        };
    }

    #endregion
}








