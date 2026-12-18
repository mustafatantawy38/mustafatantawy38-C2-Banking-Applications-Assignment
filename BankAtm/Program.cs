string correctPin = "1234";
int attemptsLeft = 3;
bool isAuthenticated = false;
decimal balance = 15000m;
bool isRunning = true;

while (attemptsLeft > 0 && !isAuthenticated)
{
    Console.Write("Enter your PIN: ");
    string? enteredPin = Console.ReadLine();

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
        Console.WriteLine("Authentication successful!");
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine("Incorrect PIN.");
        Console.WriteLine($"Attempts left: {attemptsLeft}");
    }
}

if (!isAuthenticated)
{
    Console.WriteLine("Access denied. Your account is blocked.");
}

if (isAuthenticated)
{
    while (isRunning)
    {
        Console.WriteLine("\n===== ATM MENU =====");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Withdraw Cash");
        Console.WriteLine("3. Deposit Cash");
        Console.WriteLine("4. Exit");

        Console.Write("Choose an option: ");
        string? choice = Console.ReadLine();

        // Handle user choice:
        switch (choice)
        {
            case "1":
                Console.WriteLine($"Your current balance is: {balance} EGP");
                break;

            case "2":
                Console.WriteLine("Withdraw Cash selected.");
                break;

            case "3":
                Console.WriteLine("Deposit Cash selected.");
                break;

            case "4":
                isRunning = false;
                Console.WriteLine("Thank you for using our ATM.");
                break;

            default:
                Console.WriteLine("Invalid choice. Please select from 1 to 4.");
                break;
        }
    }
}