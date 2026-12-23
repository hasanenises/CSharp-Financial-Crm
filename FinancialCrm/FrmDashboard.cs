using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmDashboard : Form
    {
        private System.Collections.Generic.List<FinancialCrm.Models.Bills> bills = new System.Collections.Generic.List<FinancialCrm.Models.Bills>();
        private int count;
        public FrmDashboard()
        {
            InitializeComponent();
        }
        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            DbUi.Run(db =>
            {
                lblTotalBalance.Text = (db.Banks.Sum(x => x.BankBalance) ?? 0).ToString("N2") + " ₺";
                lblLastBankProcessAmount.Text = (db.BankProcesses.OrderByDescending(x => x.BankProcessId).Select(x => x.Amount).FirstOrDefault() ?? 0).ToString("N2") + " ₺";
                var bankData = db.Banks.Select(x => new { x.BankTitle, x.BankBalance }).ToList();
                bills = db.Bills.OrderBy(x => x.BillTitle).ToList();
                chart1.Series.Clear();
                var series = chart1.Series.Add("Banks");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                foreach (var item in bankData.Where(x => x.BankBalance > 0))
                {
                    int index = series.Points.AddXY(item.BankTitle, item.BankBalance.Value);
                    series.Points[index].LegendText = item.BankTitle;
                }
                chart2.Series.Clear();
                var billSeries = chart2.Series.Add("Bills");
                foreach (var bill in bills) billSeries.Points.AddXY(bill.BillTitle, bill.BillAmount ?? 0);
                count = 0;
                timer1_Tick(null, EventArgs.Empty);
            });
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (bills.Count == 0)
            {
                lblBillTitle.Text = "No bills";
                lblBillAmount.Text = "0.00 ₺";
                return;
            }
            var bill = bills[count++ % bills.Count];
            if (count >= bills.Count) count = 0;
            lblBillTitle.Text = bill.BillTitle;
            lblBillAmount.Text = (bill.BillAmount ?? 0).ToString("N2") + " ₺";
        }
		private void btnBanks_Click(object sender, EventArgs e)
		{
			FormLink.BanksLink();
		}

		private void btnBills_Click(object sender, EventArgs e)
		{
			FormLink.BillsLink();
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
