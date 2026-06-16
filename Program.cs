string? readResult;
int numericValue = 0;
bool validEntry = false;

Console.WriteLine("Enter an integer value between 5 and 10");
do
{
    readResult = Console.ReadLine();
    validEntry = int.TryParse(readResult, out numericValue);

    if (!validEntry)
    {
        Console.WriteLine("Sorry, you entered an invalid number, please try again");
    }

    else if (numericValue < 5 || numericValue > 10)
    {
        Console.WriteLine($"You entered {numericValue}. Please enter a number between 5 and 10.");
        validEntry = false;
    }
} while (validEntry == false);
Console.WriteLine($"Your input ({numericValue}) has been accepted.");