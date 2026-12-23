# Financial CRM

A Windows desktop personal-finance workspace built with **C#**, **Windows Forms**, **Entity Framework 6** and **SQL Server**. Track accounts, balances, transactions, expenses and bills from a single local application.

[![Windows build and tests](https://github.com/hasanenises/CSharp-Financial-Crm/actions/workflows/ci.yml/badge.svg)](https://github.com/hasanenises/CSharp-Financial-Crm/actions/workflows/ci.yml)

## Features

- Dashboard with account balance and bill charts, latest transaction and rotating bill summaries.
- Bank account creation, updates and guarded deletion. The overview displays three accounts; the account manager lists all.
- Deposits, withdrawals and incoming/outgoing transfers with atomic balance updates when creating, editing or deleting transactions.
- Expense categories, expense and bill records with validated inputs and safe deletion.
- First-run account creation, salted PBKDF2-HMAC-SHA256 password hashing and account administration.
- Desktop navigation without accumulating hidden forms.

Expenses and bills are independent tracking records and do not automatically debit a bank. To record an actual withdrawal, use Bank Processes. TRY is the display currency. This application has no live bank connection or scheduled payment execution.

## Quick start

**Requirements:** Windows, Visual Studio 2022 or newer with .NET desktop development and the .NET Framework 4.7.2 targeting pack, SQL Server Express or another SQL Server instance. The test console also requires the .NET 10 SDK.

1. Clone the repository.
2. Run [database/setup.sql](database/setup.sql) against your local SQL Server instance in SQL Server Management Studio. The default connection targets local SQL Express using Windows authentication. If necessary, change the instance in [FinancialCrm/App.config](FinancialCrm/App.config). The setup creates the database, tables and starter accounts and categories, but no credentials or financial transactions.
3. Open FinancialCrm.slnx or FinancialCrm/FinancialCrm.csproj in Visual Studio. Restore NuGet packages and run. On first launch create your own local user with a password of at least 12 characters.
4. Select a bank in Bank Processes and record a positive deposit to initialize its balance, then add expenses, bills and subsequent withdrawals.

From a Visual Studio Developer PowerShell with NuGet installed:

    nuget restore FinancialCrm/packages.config -PackagesDirectory packages
    msbuild FinancialCrm/FinancialCrm.csproj /p:Configuration=Release

Run FinancialCrm/bin/Release/FinancialCrm.exe on Windows.

## Regression tests

    dotnet run --project tests/FinancialCrm.Tests --configuration Release

The dependency-free test console exercises the same domain and password functions used by Windows Forms: currency parsing, signed transactions, balance reversal, balance limits, record IDs, password verification and migration. It does not launch the GUI or a real SQL Server. GitHub Actions builds the Windows application and runs the regression suite.

## Existing installations

Back up your database first. Run the setup script against the existing instance to widen Users.Password from 50 to 200 characters without deleting records. Old plaintext passwords are upgraded after successful sign-in. Rotate old passwords and review backups that may still contain plaintext. New passwords require at least 12 characters.

Previous versions did not consistently reverse bank balances when transactions were edited or deleted. Review existing balances and correct historical discrepancies separately before relying on them. Opening balances cannot be inferred with certainty.

## Project structure

- FinancialCrm/ — Windows Forms, original EF database-first model, navigation and validation.
- database/setup.sql — repeatable setup and compatible password-column widening.
- tests/FinancialCrm.Tests/ — executable regression checks for shared domain logic.
- .github/workflows/ci.yml — Windows build and test automation.

This is a local portfolio project, not an audited accounting system. All users share one local database with equal application privileges; production use would require proper authorization and database access controls.
