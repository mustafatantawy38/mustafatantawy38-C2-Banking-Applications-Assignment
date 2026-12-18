string correctPin = "1234";
int attemptsLeft = 3;
bool isAuthenticated = false;
decimal balance = 15000m;
bool isRunning = true;
decimal totalWithdrawn = 0m;
int notes200 = 20;
int notes100 = 30;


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
                Console.Write("Enter withdrawal amount: ");
                string? withdrawalInput = Console.ReadLine();

                if (decimal.TryParse(withdrawalInput, out decimal withdrawalAmount))
                {
                    if (withdrawalAmount < 100)
                    {
                        Console.WriteLine("Minimum withdrawal amount is 100 EGP.");
                    }
                    else if (withdrawalAmount > 5000)
                    {
                        Console.WriteLine("Maximum withdrawal amount is 5000 EGP.");
                    }
                    else if (withdrawalAmount % 100 != 0)
                    {
                        Console.WriteLine("Withdrawal amount must be a multiple of 100.");
                    }
                    else if (withdrawalAmount > balance)
                    {
                        Console.WriteLine("Insufficient account balance.");
                    }
                    else if (totalWithdrawn + withdrawalAmount > 10000)
                    {
                        Console.WriteLine("Daily withdrawal limit of 10000 EGP exceeded.");
                    }
                    else
                    {
                        int notes200Needed = (int)(withdrawalAmount / 200);

                        if (notes200Needed > notes200)
                        {
                            notes200Needed = notes200;
                        }

                        decimal remainingAmount = withdrawalAmount - (notes200Needed * 200);

                        int notes100Needed = (int)(remainingAmount / 100);

                        if (notes100Needed <= notes100)
                        {
                            Console.WriteLine("Withdrawal can be processed.");
                            Console.WriteLine($"200 EGP notes: {notes200Needed}");
                            Console.WriteLine($"100 EGP notes: {notes100Needed}");


                            notes200 -= notes200Needed;
                            notes100 -= notes100Needed;

                            balance -= withdrawalAmount;
                            totalWithdrawn += withdrawalAmount;

                            Console.WriteLine($"Remaining balance: {balance} EGP");
                            Console.WriteLine($"Remaining 200 EGP notes: {notes200}");
                            Console.WriteLine($"Remaining 100 EGP notes: {notes100}");
                        }
                        else
                        {
                            Console.WriteLine("ATM does not have enough cash in the required denominations.");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid amount. Please enter a valid number.");
                }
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