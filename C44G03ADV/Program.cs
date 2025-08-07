namespace C44G03ADV;

// create a generic Range<T> class that represents a range of values from a minimum value to a maximum value.
// The range should support basic operations such as checking if a value is within the range and determining the length of the range.
//     Requirements:
//      1- Create a generic class named Range<T> where T represents the type of values.
//      2- Implement a constructor that takes the minimum and maximum values to define the range.
//      3- Implement a method IsInRange(T value) that returns true if the given  value is within the range, otherwise false.
//      4- Implement a method Length() that returns the length of the range (the difference between the maximum and minimum values).
//     Note: You can assume that the type T used in the Range<T> class implements the IComparable<T> interface to allow for comparisons.

public class Range<T> where T : IComparable<T>
{
    public T Minimum { get; private set; }
    public T Maximum { get; private set; }

    public Range(T minimum, T maximum)
    {
        if (minimum.CompareTo(maximum) > 0)
            throw new ArgumentException("Minimum value cannot be greater than maximum value");
            
        Minimum = minimum;
        Maximum = maximum;
    }

    public bool IsInRange(T value)
    {
        return value.CompareTo(Minimum) >= 0 && value.CompareTo(Maximum) <= 0;
    }

    public T Length()
    {
        // For numeric types, we can use dynamic to perform subtraction
        // Note: This requires that T supports subtraction operation
        dynamic min = Minimum;
        dynamic max = Maximum;
        return max - min;
    }
}


class Program
{
    // The Bubble Sort algorithm has a time complexity of O(n^2) in its worst and average cases, which makes it inefficient for large datasets. How we can optimize the Bubble Sort algorithm 
    // And implement the code of this optimized bubble sort algorithm

    // ANS: can be optimized by adding a flag to check if any swaps were made during a pass. Sorta like how in game-theory unnecessary steps get skipped
    public static void OptimizedBubbleSort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;
    
        for (int i = 0; i < n - 1; i++)
        {
            var swapped = false;
        
            for (int j = 0; j < n - i - 1; j++)
            {
                if (array[j].CompareTo(array[j + 1]) > 0)
                {
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    swapped = true;
                }
            }
        
            if (!swapped)
                break;
        }
    }
    
    
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}