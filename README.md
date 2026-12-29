# Financial CRM

**Manage your personal finances in one desktop workspace.**

Financial CRM brings your bank accounts, balances, transactions, expenses and bills together, helping you understand where your money goes and stay organized.

**Technology:** C# · Windows Forms · Entity Framework · SQL Server

## What you can do

- View balance and bill summaries on a single dashboard.
- Add and manage bank accounts.
- Record deposits, withdrawals and incoming or outgoing transfers.
- Edit transactions while keeping account balances up to date.
- Organize expenses by category and track bills.
- Sign in to your local account and manage user accounts.

## Getting started

**[Download the Windows package](https://github.com/hasanenises/CSharp-Financial-Crm/releases/latest/download/Financial-CRM-Windows.zip)**

1. Extract the complete ZIP. It includes the native Windows app, required library files and database setup guide.
2. Prepare your local SQL Server Express or LocalDB database using `START-HERE.txt` and the included schema.
3. Double-click **FinancialCrm.exe** and create your own user account on first use. Add an opening deposit and start tracking transactions.

Requires .NET Framework 4.7.2 or later and a prepared local database. No Visual Studio or command prompt is needed for the ready application. Already using Financial CRM? Back up your database and follow the [local setup and upgrade guide](docs/LOCAL-SETUP.md) before opening an existing database.

## Good to know

Financial CRM displays amounts in TRY and works with your own local database. Expenses and bills are tracking records; use Bank Processes to record withdrawals from bank accounts. The application does not connect to real banks or make payments.

This is a personal finance tracking project, not an audited accounting system. Users share the local database with equal application privileges.

## Technologies

C#, Windows Forms, Entity Framework 6, SQL Server.
