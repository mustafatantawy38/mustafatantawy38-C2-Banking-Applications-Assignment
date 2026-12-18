# Banking Applications Assignment

A C# Console Applications project developed as part of the .NET training program. This repository contains two banking-related applications built using .NET 10.

## Projects

### 1. Bank ATM

A console-based ATM simulation that allows users to perform basic banking operations.

**Features:**
- PIN authentication with a limited number of attempts.
- Check account balance.
- Withdraw cash with transaction limits and validation.
- Deposit cash using accepted banknote denominations.
- Track ATM cash availability.
- Display a transaction summary when exiting.

### 2. Smart Loan Management System

A console-based application that evaluates customer loan applications and generates financing reports.

**Features:**
- Collect and validate customer information.
- Calculate customer age and employment duration.
- Perform financial assessment and calculate Debt-to-Income (DTI) ratio.
- Compare flat-rate and reducing-balance interest calculations.
- Evaluate loan eligibility based on defined business rules.
- Classify customer risk levels.
- Generate a loan repayment schedule.
- Display a complete financing report.

## Technologies Used

- C#
- .NET 10
- Console Applications
- Git & GitHub

## Project Structure

```text
.
├── BankAtm/
│   ├── BankAtm.csproj
│   └── Program.cs
├── SmartLoanManagement/
│   ├── SmartLoanManagement.csproj
│   └── Program.cs
├── LinkedIn.md
└── README.md
```

## How to Run

Make sure .NET 10 SDK is installed.

**Run Bank ATM:**

```bash
dotnet run --project BankAtm
```

**Run Smart Loan Management:**

```bash
dotnet run --project SmartLoanManagement
```

## Learning Objectives

This assignment focuses on applying C# fundamentals, input validation, conditional logic, loops, calculations, and problem-solving to practical banking scenarios.

---

**Developed by:** Mustafa Tantawy

