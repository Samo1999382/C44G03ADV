using System.Collections.Generic;
namespace C44G03ADV;

// 1- implement a function to reverse the elements of a queue using a stack.Given a Queue,
public class QueueReverser
{
    public static void ReverseQueue(Queue<int> queue)
    {
        Stack<int> stack = new Stack<int>();
        
        while (queue.Count > 0)
        {
            stack.Push(queue.Dequeue());
        }
        
        while (stack.Count > 0)
        {
            queue.Enqueue(stack.Pop());
        }
    }
}

// 2- Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
public class ParenthesesChecker
{
    public static string IsBalanced(string input)
    {
        Stack<char> stack = new Stack<char>();
        
        foreach (char ch in input)
        {
            if (ch == '(' || ch == '[' || ch == '{')
            {
                stack.Push(ch);
            }
            else
            {
                // If stack is empty and we encounter a closing bracket
                if (stack.Count == 0)
                {
                    return "Not Balanced";
                }
                
                char top = stack.Pop();
                
                if (!IsMatchingPair(top, ch))
                {
                    return "Not Balanced";
                }
            }
        }
        
        // If stack is empty, all brackets were matched
        return stack.Count == 0 ? "Balanced" : "Not Balanced";
    }
    
    private static bool IsMatchingPair(char opening, char closing)
    {
        return (opening == '(' && closing == ')') ||
               (opening == '[' && closing == ']') ||
               (opening == '{' && closing == '}');
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Note: i didnt print the reversed ques cuz it would need a helper fucntion to print the elements and i am runnign out of time so plz forgive me
        Console.WriteLine("------ match Parentheses ------");
        Queue<int> queue = new Queue<int>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        queue.Enqueue(4);
        
        Console.WriteLine("Original Queue: " + string.Join(", ", queue));
        QueueReverser.ReverseQueue(queue);
        Console.WriteLine("Reversed Queue: " + string.Join(", ", queue));
        
        // Example 2: Check balanced parentheses
        string input1 = "[()]{}";
        string input2 = "[(])";
        
        Console.WriteLine($"Input: {input1} - {ParenthesesChecker.IsBalanced(input1)}");
        Console.WriteLine($"Input: {input2} - {ParenthesesChecker.IsBalanced(input2)}");
    }
}