using System;
using System.Windows.Forms;

namespace FinancialCrm
{
    internal sealed class NavigationContext : ApplicationContext
    {
        public NavigationContext(Form form) { MainForm = form; }
        public void Switch(Form next)
        {
            Form previous = MainForm;
            MainForm = next; // detach the previous form's exit handler before closing it
            next.Show();
            previous.Close();
        }
    }
    public static class FormLink
    {
        internal static NavigationContext Context { get; set; }
        public static void CategoryLink() { Context.Switch(new FrmCategory()); }
        public static void BanksLink() { Context.Switch(new FrmBanks()); }
        public static void BillsLink() { Context.Switch(new FrmBills()); }
        public static void ExpensesLink() { Context.Switch(new FrmExpenses()); }
        public static void BankProcessesLink() { Context.Switch(new FrmBankProcesses()); }
        public static void DashboardLink() { Context.Switch(new FrmDashboard()); }
        public static void SettingsLink() { Context.Switch(new FrmSettings()); }
        public static void LogoutLink()
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                CurrentUserId = 0;
                Context.Switch(new FrmLogin());
            }
        }
        internal static int CurrentUserId { get; set; }
    }
}
