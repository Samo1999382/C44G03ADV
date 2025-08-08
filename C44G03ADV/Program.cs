using System.Collections;
namespace C44G03ADV;

// 3- implement a custom list called FixedSizeList<T> with a predetermined capacity. This list should not allow more elements than
//  its capacity and should provide clear messages if one tries to exceed it or access invalid indices.
//     Requirements:
//          1- Create a generic class named FixedSizeList<T>.
//          2- Implement a constructor that takes the fixed capacity of the list as a parameter.
//          3- Implement an Add method that adds an element to the list, but throws an exception if the list is already full.
//          4- Implement a Get method that retrieves an element at a specific index in the list but throws an exception for invalid indices.
public class FixedSizeList<T>
{
    private T[] items;
    private int count;
    
    public FixedSizeList(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be positive");
            
        items = new T[capacity];
        count = 0;
    }
    
    public void Add(T item)
    {
        if (count >= items.Length)
            throw new InvalidOperationException("List is full");
            
        items[count] = item;
        count++;
    }
    
    public T Get(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Invalid index");
            
        return items[index];
    }
    
    public int Count => count;
    public int Capacity => items.Length;
}

class Program
{
    // 1- You are given an ArrayList containing a sequence of elements. try to reverse the order of elements in the
    // ArrayList in-place(in the same arrayList) without using the built-in Reverse. Implement a function that takes
    // the ArrayList as input and modifies it to have the reversed order of elements.
    public static void ReverseArrayList(ArrayList list)
    {
        int start = 0;
        int end = list.Count - 1;

        while (start < end)
        {
            // Swap elements
            object temp = list[start];
            list[start] = list[end];
            list[end] = temp;

            // Move pointers
            start++;
            end--;
        }
    }


    // 2- You are given a list of integers. Your task is to find and return a new list containing only the even numbers from the given list.
    public static List<int> GetEvenNumbers(List<int> numbers)
    {
        List<int> evenNumbers = new List<int>();
        
        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                evenNumbers.Add(num);
            }
        }
        
        return evenNumbers;
    }
    
    // 5- Given a number N and an array of N numbers. Determine if it's palindrome or not.
    
    public static bool IsPalindrome(int[] arr, int n)
    {
        for (int i = 0; i < n / 2; i++)
        {
            if (arr[i] != arr[n - 1 - i])
            {
                return false;
            }
        }
        return true;
    }
    
    // 6- Given an array, implement a function to remove duplicate elements from an array.
    public static int[] RemoveDuplicates(int[] arr)
    {
        return arr.Distinct().ToArray();
    }
    
    // 7- Given an array list , implement a function to remove all odd numbers from it.
    
    public static void RemoveOddNumbers(ArrayList list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if ((int)list[i] % 2 != 0)
            {
                list.RemoveAt(i);
            }
        }
    }
    
    static void Main(string[] args)
    {
        Console.WriteLine("------ reverse ArrayList ------");
        ArrayList myList = new ArrayList() { 1, 2, 3, 4, 5 };
        
        ReverseArrayList(myList);
        
        foreach (var item in myList)
        {
            Console.Write(item + " ");
        }
        
        Console.WriteLine("\n------ even numbers ------");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
        List<int> evens = GetEvenNumbers(numbers);
        
        foreach (int num in evens)
        {
            Console.Write(num + " ");
        }
        
        Console.WriteLine("\n------ FixedSizeList ------");
        FixedSizeList<int> list = new FixedSizeList<int>(3);
        
        try
        {
            list.Add(1);
            list.Add(2);
            list.Add(3);
            // list.Add(4); // This would throw an exception
            
            Console.WriteLine(list.Get(1));
            // Console.WriteLine(list.Get(3)); // This would throw an exception
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        
        // 4- Given an array  consists of  numbers with size N and number of queries, in each query you will be
        // given an integer X, and you should print how many numbers in array that is greater than  X.
        
        Console.WriteLine("------ grater num cont ------");
        string[] firstLine = Console.ReadLine().Split();
        int n = int.Parse(firstLine[0]);
        int q = int.Parse(firstLine[1]);
        
        int[] arr = new int[n];
        string[] arrayElements = Console.ReadLine().Split();
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(arrayElements[i]);
        }
        
        for (int i = 0; i < q; i++)
        {
            int x = int.Parse(Console.ReadLine());
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (arr[j] > x)
                {
                    count++;
                }
            }
            Console.WriteLine(count);
        }
        
        Console.WriteLine("------ IsPalindrome ------");
        int m = int.Parse(Console.ReadLine());
        int[] arr2 = new int[m];
        string[] arrayElements2 = Console.ReadLine().Split();
        for (int i = 0; i < m; i++)
        {
            arr2[i] = int.Parse(arrayElements2[i]);
        }
        
        Console.WriteLine(IsPalindrome(arr2, m) ? "YES" : "NO");
        
        Console.WriteLine("------ remove dubs ------");
        int[] arr3 = { 1, 2, 2, 3, 4, 4, 5 };
        int[] uniqueArr = RemoveDuplicates(arr3);
        
        Console.WriteLine(string.Join(" ", uniqueArr));
        
        Console.WriteLine("------ remove odd numbers ------");
        ArrayList myList2 = new ArrayList() { 1, 2, 3, 4, 5, 6 };
        
        RemoveOddNumbers(myList2);
        
        foreach (var item in myList2)
        {
            Console.Write(item + " ");
        }
    }
}