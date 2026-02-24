// This program determines whether a user-entered number is even or odd.
// It validates the input to ensure it's a valid integer before performing the check.
Console.WriteLine("Even-odd");
Console.WriteLine("Enter a number:");

// Declare a variable to store the user's input
int number;

// Attempt to parse the user's input as an integer
if (int.TryParse(Console.ReadLine(), out number))
{
  // Check if the number is divisible by 2 (even) or not (odd)
  if (number % 2 == 0)
  {
    // Number is even
    Console.WriteLine($"{number} is even.");
  }
  else
  {
    // Number is odd
    Console.WriteLine($"{number} is odd.");
  }
}
else
{
  // Input was not a valid integer
  Console.WriteLine("Invalid input. Please enter a valid integer.");
}
