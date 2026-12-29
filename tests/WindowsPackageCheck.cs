using System;
using System.Linq;
using FinancialCrm.Models;

internal static class WindowsPackageCheck
{
    private static int Main()
    {
        using (var db = new FinancialCrmDbEntities())
        {
            // Exercise the shipped EF model against a new, isolated database created from setup.sql.
            if (db.Users.Any() || db.Banks.Count() != 3 || db.Categories.Count() != 3)
                return 1;
            if (db.Bills.Any() || db.BankProcesses.Any() || db.Spendings.Any())
                return 2;
        }
        return 0;
    }
}
