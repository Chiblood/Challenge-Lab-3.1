/* Challenge Lab 3.1
1. Given a string, write a method that checks if it is a palindrome (is read the same backward as forward). Assume that string may consist only of lower-case letters.

Expected input and output
IsPalindrome("eye") → true
IsPalindrome("home") → false

*/
public class Program
{

    /// <summary> Prompts the user for input and ensures a non-empty string is returned. This is the non-generic overload.</summary>
    /// <param name="prompt">The message to display to the user.</param>
    /// <returns>A non-null, non-whitespace string from the user.</returns>
    private static string GetUserInput(string prompt)
    {
        string? input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        } while (string.IsNullOrWhiteSpace(input));
        return input;
    }
    public static void Main(string[] args)
    {
        // test cases
        Console.WriteLine("Is 'eye' a palindrome: " + IsPalindrome("eye")); // true
        Console.WriteLine("Is 'home' a palindrome: " + IsPalindrome("home")); // false
        Console.WriteLine("Is 'racecar' a palindrome: " + IsPalindrome("racecar")); // true
        Console.WriteLine("Is 'hello' a palindrome: " + IsPalindrome("hello")); // false
        Console.WriteLine("Is 'level' a palindrome: " + IsPalindrome("level")); // true
        // user input
        string input = GetUserInput("Enter a string to check if it is a palindrome: ");
        Console.WriteLine("Is '" + input + "' a palindrome: " + IsPalindrome(input));
    }

    public static bool IsPalindrome(string word)
    {
        word = word.ToLower(); // ensure case insensitivity
        int left = 0;
        int right = word.Length - 1;
        while (left < right)
        {
            if (word[left] != word[right])
            {
                return false;
            }
            left++;
            right--;
        }
        return true;
    }
}