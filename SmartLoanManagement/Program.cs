
using System.Globalization;

// CUSTOMER INFORMATION

Console.Write("Enter application date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Enter full name: ");
string fullName = Console.ReadLine()!;

Console.Write("Enter national ID: ");
string nationalId = Console.ReadLine()!;

Console.Write("Enter email: ");
string email = Console.ReadLine()!;

Console.Write("Enter date of birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Enter employment start date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);


// EMPLOYMENT AND INCOME

Console.Write("Enter monthly net income: ");
decimal monthlyNetIncome = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter monthly living expenses: ");
decimal monthlyLivingExpenses = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter existing monthly debt payments: ");
decimal existingMonthlyDebtPayments = decimal.Parse(Console.ReadLine()!);


// FINANCING REQUEST

Console.Write("Enter requested financing amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter duration in months: ");
int durationInMonths = int.Parse(Console.ReadLine()!);

Console.Write("Enter annual interest rate (%): ");
decimal annualInterestRate = decimal.Parse(Console.ReadLine()!);



bool isValid = true;
string errorMessage = "";


if (nationalId.Length != 14)
{
    isValid = false;
    errorMessage = "Error: National identification number must contain exactly 14 digits.";
}
else
{
    for (int i = 0; i < nationalId.Length; i++)
    {
        if (nationalId[i] < '0' || nationalId[i] > '9')
        {
            isValid = false;
            errorMessage = "Error: National identification number must contain exactly 14 digits.";
            break;
        }
    }
}

// Validate remaining information in the required order

if (isValid)
{
    if (dateOfBirth > applicationDate)
    {
        isValid = false;
        errorMessage = "Error: Date of birth cannot be in the future.";
    }
    else if (employmentStartDate > applicationDate)
    {
        isValid = false;
        errorMessage = "Error: Employment start date cannot be in the future.";
    }
    else if (employmentStartDate < dateOfBirth)
    {
        isValid = false;
        errorMessage = "Error: Employment start date cannot be earlier than the date of birth.";
    }
    else if (monthlyNetIncome <= 0)
    {
        isValid = false;
        errorMessage = "Error: Monthly net income must be greater than zero.";
    }
    else if (monthlyLivingExpenses < 0)
    {
        isValid = false;
        errorMessage = "Error: Monthly living expenses cannot be negative.";
    }
    else if (existingMonthlyDebtPayments < 0)
    {
        isValid = false;
        errorMessage = "Error: Existing monthly debt payments cannot be negative.";
    }
    else if (requestedAmount <= 0)
    {
        isValid = false;
        errorMessage = "Error: Requested financing amount must be greater than zero.";
    }
    else if (durationInMonths <= 0)
    {
        isValid = false;
        errorMessage = "Error: Financing duration must be greater than zero.";
    }
    else if (annualInterestRate < 0)
    {
        isValid = false;
        errorMessage = "Error: Annual interest rate cannot be negative.";
    }
}



if (!isValid)
{
    Console.WriteLine(errorMessage);
}
else
{
    // handling the full name formatting

    string formattedName = "";
    bool capitalizeNext = true;

    fullName = fullName.Trim();

    for (int i = 0; i < fullName.Length; i++)
    {
        char currentCharacter = fullName[i];

        if (char.IsWhiteSpace(currentCharacter))
        {
            if (formattedName.Length > 0 &&
                formattedName[formattedName.Length - 1] != ' ')
            {
                formattedName += " ";
                capitalizeNext = true;
            }
        }
        else
        {
            if (capitalizeNext)
            {
                formattedName += char.ToUpper(currentCharacter);
                capitalizeNext = false;
            }
            else
            {
                formattedName += char.ToLower(currentCharacter);
            }
        }
    }

    fullName = formattedName;


    // FORMAT EMAIL

    email = email.Trim().ToLower();

    int atPosition = email.IndexOf('@');
    string emailProvider = "";

    if (atPosition >= 0)
    {
        emailProvider = email.Substring(atPosition + 1);
    }



    string maskedNationalId = new string('*', 10) +
                              nationalId.Substring(10, 4);



    string customerReference =
        "LN-" + applicationDate.ToString("yyyyMMdd") +
        "-" + nationalId.Substring(10, 4);



    int customerAge = applicationDate.Year - dateOfBirth.Year;

    if (applicationDate.Month < dateOfBirth.Month ||
        (applicationDate.Month == dateOfBirth.Month &&
         applicationDate.Day < dateOfBirth.Day))
    {
        customerAge--;
    }


    // CALCULATE EMPLOYMENT DURATION

    int employmentMonths =
        (applicationDate.Year - employmentStartDate.Year) * 12
        + applicationDate.Month - employmentStartDate.Month;

    if (applicationDate.Day < employmentStartDate.Day)
    {
        employmentMonths--;
    }

    int employmentYears = employmentMonths / 12;
    int remainingEmploymentMonths = employmentMonths % 12;



    Console.WriteLine("\n===== CUSTOMER INFORMATION =====");

    Console.WriteLine($"Customer Reference: {customerReference}");
    Console.WriteLine($"Application Date: {applicationDate:dd/MM/yyyy}");
    Console.WriteLine($"Full Name: {fullName}");
    Console.WriteLine($"National ID: {maskedNationalId}");
    Console.WriteLine($"Email: {email}");
    Console.WriteLine($"Email Provider: {emailProvider}");
    Console.WriteLine($"Date of Birth: {dateOfBirth:dd/MM/yyyy}");
    Console.WriteLine($"Age: {customerAge} years");

    Console.WriteLine($"Employment Start Date: {employmentStartDate:dd/MM/yyyy}");
    Console.WriteLine($"Employment Duration: {employmentYears} years and {remainingEmploymentMonths} months");

    Console.WriteLine($"Monthly Net Income: {monthlyNetIncome:F2} EGP");
    Console.WriteLine($"Monthly Living Expenses: {monthlyLivingExpenses:F2} EGP");
    Console.WriteLine($"Existing Monthly Debt Payments: {existingMonthlyDebtPayments:F2} EGP");

    Console.WriteLine($"Requested Financing Amount: {requestedAmount:F2} EGP");
    Console.WriteLine($"Duration: {durationInMonths} months");
    Console.WriteLine($"Annual Interest Rate: {annualInterestRate:F2}%");


    // FINANCIAL ASSESSMENT - BEFORE FINANCING

    decimal disposableIncome =
        monthlyNetIncome -
        monthlyLivingExpenses -
        existingMonthlyDebtPayments;

    decimal currentDebtToIncomeRatio =
        (existingMonthlyDebtPayments / monthlyNetIncome) * 100;


    // CALCULATE MONTHLY INTEREST RATE

    decimal monthlyInterestRate = annualInterestRate / 100 / 12;


    // CALCULATE REDUCING BALANCE MONTHLY INSTALLMENT

    decimal reducingBalanceInstallment;

    if (monthlyInterestRate == 0)
    {
        reducingBalanceInstallment =
            requestedAmount / durationInMonths;
    }
    else
    {
        decimal powerFactor = 1;

        for (int i = 0; i < durationInMonths; i++)
        {
            powerFactor *= (1 + monthlyInterestRate);
        }

        reducingBalanceInstallment =
            requestedAmount *
            monthlyInterestRate *
            powerFactor /
            (powerFactor - 1);
    }

    reducingBalanceInstallment = Math.Round(
        reducingBalanceInstallment, 2, MidpointRounding.AwayFromZero);


    // FINANCIAL ASSESSMENT - AFTER FINANCING

    decimal totalMonthlyDebtAfterFinancing =
        existingMonthlyDebtPayments + reducingBalanceInstallment;

    decimal updatedDebtToIncomeRatio =
        (totalMonthlyDebtAfterFinancing / monthlyNetIncome) * 100;

    decimal remainingMonthlyIncome =
        monthlyNetIncome -
        monthlyLivingExpenses -
        totalMonthlyDebtAfterFinancing;


    // DISPLAY FINANCIAL ASSESSMENT

    Console.WriteLine("\n===== FINANCIAL ASSESSMENT =====");

    Console.WriteLine(
        $"Disposable Income Before Financing: {disposableIncome:F2} EGP");

    Console.WriteLine(
        $"Current Debt-to-Income Ratio: {currentDebtToIncomeRatio:F2}%");

    Console.WriteLine(
        $"New Monthly Installment (Reducing Balance): {reducingBalanceInstallment:F2} EGP");

    Console.WriteLine(
        $"Total Monthly Debt After Financing: {totalMonthlyDebtAfterFinancing:F2} EGP");

    Console.WriteLine(
        $"Updated Debt-to-Income Ratio: {updatedDebtToIncomeRatio:F2}%");

    Console.WriteLine(
        $"Remaining Monthly Income: {remainingMonthlyIncome:F2} EGP");


    //  FLAT INTEREST PLAN

    decimal flatTotalInterest =
        requestedAmount * annualInterestRate * durationInMonths / 1200;

    flatTotalInterest = Math.Round(
        flatTotalInterest, 2, MidpointRounding.AwayFromZero);

    decimal flatTotalRepayment =
        requestedAmount + flatTotalInterest;

    decimal flatMonthlyInstallment =
        flatTotalRepayment / durationInMonths;

    flatMonthlyInstallment = Math.Round(
        flatMonthlyInstallment, 2, MidpointRounding.AwayFromZero);


    //  REDUCING BALANCE TOTAL INTEREST

    decimal openingBalance = requestedAmount;
    decimal reducingBalanceTotalInterest = 0;

    for (int month = 1; month <= durationInMonths; month++)
    {
        decimal monthlyInterest = Math.Round(
            openingBalance * monthlyInterestRate,
            2,
            MidpointRounding.AwayFromZero);

        reducingBalanceTotalInterest += monthlyInterest;

        decimal monthlyPayment;

        if (month == durationInMonths)
        {
            monthlyPayment = openingBalance + monthlyInterest;
        }
        else
        {
            monthlyPayment = reducingBalanceInstallment;
        }

        decimal principalPayment = monthlyPayment - monthlyInterest;

        openingBalance -= principalPayment;
    }

    reducingBalanceTotalInterest = Math.Round(
        reducingBalanceTotalInterest, 2, MidpointRounding.AwayFromZero);

    decimal reducingBalanceTotalRepayment =
        requestedAmount + reducingBalanceTotalInterest;


    // CALCULATE DIFFERENCES BETWEEN PLANS

    decimal installmentDifference = Math.Abs(
        flatMonthlyInstallment - reducingBalanceInstallment);

    decimal interestDifference = Math.Abs(
        flatTotalInterest - reducingBalanceTotalInterest);

    decimal repaymentDifference = Math.Abs(
        flatTotalRepayment - reducingBalanceTotalRepayment);


    // DETERMINE LOWER TOTAL COST

    string lowerCostPlan;

    if (flatTotalRepayment < reducingBalanceTotalRepayment)
    {
        lowerCostPlan = "Flat Interest";
    }
    else if (reducingBalanceTotalRepayment < flatTotalRepayment)
    {
        lowerCostPlan = "Reducing Balance";
    }
    else
    {
        lowerCostPlan = "Both plans cost the same";
    }


    // DISPLAY FINANCING PLANS COMPARISON

    Console.WriteLine("\n===== FINANCING PLANS COMPARISON =====");

    Console.WriteLine(
        $"{"",30}{"Flat Interest",20}{"Reducing Balance",22}{"Difference",18}");

    Console.WriteLine(
        $"{"Monthly Installment",30}{flatMonthlyInstallment,20:F2}{reducingBalanceInstallment,22:F2}{installmentDifference,18:F2}");

    Console.WriteLine(
        $"{"Total Interest",30}{flatTotalInterest,20:F2}{reducingBalanceTotalInterest,22:F2}{interestDifference,18:F2}");

    Console.WriteLine(
        $"{"Total Repayment",30}{flatTotalRepayment,20:F2}{reducingBalanceTotalRepayment,22:F2}{repaymentDifference,18:F2}");

    Console.WriteLine(
        $"\nLower Total Cost: {lowerCostPlan}");



    string riskClassification;

    if (updatedDebtToIncomeRatio <= 20)
    {
        riskClassification = "Low Risk";
    }
    else if (updatedDebtToIncomeRatio <= 30)
    {
        riskClassification = "Medium Risk";
    }
    else if (updatedDebtToIncomeRatio <= 40)
    {
        riskClassification = "High Risk";
    }
    else
    {
        riskClassification = "Unacceptable Risk";
    }



    bool isEligible = true;
    string rejectionReasons = "";



    if (customerAge < 21 || customerAge > 60)
    {
        isEligible = false;
        rejectionReasons +=
            "Customer age must be between 21 and 60 years."
            + Environment.NewLine;
    }



    if (monthlyNetIncome < 5000)
    {
        isEligible = false;
        rejectionReasons +=
            "Monthly net income must be at least 5,000.00 EGP."
            + Environment.NewLine;
    }


    // Check employment duration

    if (employmentMonths < 6)
    {
        isEligible = false;
        rejectionReasons +=
            "Employment duration must be at least 6 completed months."
            + Environment.NewLine;
    }



    if (durationInMonths < 6 || durationInMonths > 60)
    {
        isEligible = false;
        rejectionReasons +=
            "Financing duration must be between 6 and 60 months."
            + Environment.NewLine;
    }



    if (requestedAmount > 500000)
    {
        isEligible = false;
        rejectionReasons +=
            "Requested financing amount must not exceed 500,000.00 EGP."
            + Environment.NewLine;
    }



    if (updatedDebtToIncomeRatio > 40)
    {
        isEligible = false;
        rejectionReasons +=
            "Updated debt-to-income ratio must not exceed 40.00%."
            + Environment.NewLine;
    }


    // Check remaining monthly income

    if (remainingMonthlyIncome < 2000)
    {
        isEligible = false;
        rejectionReasons +=
            "Remaining monthly income must be at least 2,000.00 EGP."
            + Environment.NewLine;
    }



    Console.WriteLine("\n===== RISK AND ELIGIBILITY =====");

    Console.WriteLine($"Risk Classification: {riskClassification}");

    if (isEligible)
    {
        Console.WriteLine("Application Decision: APPROVED");
    }
    else
    {
        Console.WriteLine("Application Decision: REJECTED");
        Console.WriteLine("Rejection Reasons:");

        Console.Write(rejectionReasons);
    }


    // STORY 2.5 - REPAYMENT SCHEDULE

    if (isEligible)
    {
        DateTime firstPaymentDate = applicationDate.AddMonths(1);
        DateTime finalPaymentDate = applicationDate.AddMonths(durationInMonths);

        Console.WriteLine("\nFirst Payment Date: " +
            firstPaymentDate.ToString("dd/MM/yyyy"));

        Console.WriteLine("Final Payment Date: " +
            finalPaymentDate.ToString("dd/MM/yyyy"));

        Console.WriteLine("\n===== MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP) =====");

        Console.WriteLine(
            $"{"No.",4}{"Due Date",14}{"Opening Balance",19}{"Payment",14}{"Interest",13}{"Principal",13}{"Closing Balance",19}");

        decimal scheduleOpeningBalance = requestedAmount;

        for (int month = 1; month <= durationInMonths; month++)
        {
            DateTime dueDate = applicationDate.AddMonths(month);

            decimal scheduleInterest = Math.Round(
                scheduleOpeningBalance * monthlyInterestRate,
                2,
                MidpointRounding.AwayFromZero);

            decimal schedulePayment;

            if (month == durationInMonths)
            {
                schedulePayment = scheduleOpeningBalance + scheduleInterest;
            }
            else
            {
                schedulePayment = reducingBalanceInstallment;
            }

            decimal schedulePrincipal = schedulePayment - scheduleInterest;

            decimal scheduleClosingBalance =
                scheduleOpeningBalance - schedulePrincipal;

            string dueDateText = dueDate.ToString("dd/MM/yyyy");

            Console.WriteLine(
                $"{month,4}{dueDateText,14}" +
                $"{scheduleOpeningBalance,19:F2}" +
                $"{schedulePayment,14:F2}" +
                $"{scheduleInterest,13:F2}" +
                $"{schedulePrincipal,13:F2}" +
                $"{scheduleClosingBalance,19:F2}");

            scheduleOpeningBalance = scheduleClosingBalance;
        }
    }


}
