# Run Financial CRM locally

## Requirements

- Windows
- Visual Studio 2022 or newer with the .NET desktop development workload and the .NET Framework 4.7.2 targeting pack
- SQL Server Express or another SQL Server instance, with SQL Server Management Studio (SSMS)

## First launch

1. Download or clone the repository.
2. Open [database/setup.sql](../database/setup.sql) in SSMS and run it against your local SQL Server instance. The script prepares the database and starter accounts/categories without creating credentials or financial transactions.
3. The default connection uses local SQL Server Express and Windows authentication. If your instance differs, change it in [FinancialCrm/App.config](../FinancialCrm/App.config).
4. Open FinancialCrm.slnx or FinancialCrm/FinancialCrm.csproj in Visual Studio, restore packages and run the application.
5. Create your local user with a password of at least 12 characters. Use Bank Processes to record a positive deposit for an account before recording withdrawals.

## Existing installations

Back up the database first. Run the setup script against your existing instance to widen the Users.Password column from 50 to 200 characters without deleting records. Older plaintext passwords are upgraded after successful sign-in. Rotate old passwords and review sensitive backups that may still contain plaintext.

Earlier versions did not consistently reverse bank balances when transactions were edited or deleted. Review and correct historical discrepancies separately; opening balances cannot be inferred with certainty.

All users share one local database with equal application privileges. A production deployment needs appropriate authorization and database access controls.
