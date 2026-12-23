using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmBanks : Form
    {
        public FrmBanks()
        {
            InitializeComponent();
            var manage = new Button { Text = "Manage accounts", Left = 690, Top = 3, Width = 160, Height = 28 };
            manage.Click += (sender, args) =>
            {
                using (var dialog = new BankAccountsDialog()) dialog.ShowDialog(this);
                FrmBanks_Load(null, EventArgs.Empty);
            };
            panel2.Controls.Add(manage);
        }
        private void FrmBanks_Load(object sender, EventArgs e)
        {
            DbUi.Run(db =>
            {
                var banks = db.Banks.OrderBy(x => x.BankId).Take(3).ToList();
                Label[] names = { label2, label5, label7 };
                Label[] balances = { lblZiraatBankBalance, lblAlbarakaBankBalance, lblİşBankBalance };
                for (int i = 0; i < names.Length; i++)
                {
                    names[i].Text = i < banks.Count ? banks[i].BankTitle : "No account";
                    balances[i].Text = i < banks.Count ? (banks[i].BankBalance ?? 0).ToString("N2") + " ₺" : "—";
                }
                var processes = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Take(5).ToList();
                Label[] labels = { lblBankProcess1, lblBankProcess2, lblBankProcess3, lblBankProcess4, lblBankProcess5 };
                for (int i = 0; i < labels.Length; i++)
                {
                    var process = i < processes.Count ? processes[i] : null;
                    labels[i].Text = process == null ? "— No transaction —" : process.Description + " - " + (process.Amount ?? 0).ToString("N2") + " ₺ - " + (process.ProcessDate.HasValue ? process.ProcessDate.Value.ToString("d") : "—");
                }
            });
        }
		private void btnBills_Click(object sender, EventArgs e)
		{
			FormLink.BillsLink();
		}

		private void btnDashboard_Click(object sender, EventArgs e)
		{
			FormLink.DashboardLink();
		}

		private void btnCategory_Click(object sender, EventArgs e)
		{
			FormLink.CategoryLink();
		}
		
		private void btnExpenses_Click(object sender, EventArgs e)
		{
			FormLink.ExpensesLink();
		}

		private void btnBankProcesses_Click(object sender, EventArgs e)
		{
			FormLink.BankProcessesLink();
		}

		private void btnSettings_Click(object sender, EventArgs e)
		{
			FormLink.SettingsLink();
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			FormLink.LogoutLink();
		}
	}
}
