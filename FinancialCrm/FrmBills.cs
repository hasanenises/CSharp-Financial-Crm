using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmBills : Form
    {
        public FrmBills()
        {
            InitializeComponent();
            DbUi.Grid(dataGridView1);
            dataGridView1.CellClick += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dataGridView1.Rows[e.RowIndex];
                txtBillId.Text = Convert.ToString(row.Cells["BillId"].Value);
                txtTitle.Text = Convert.ToString(row.Cells["BillTitle"].Value);
                txtAmount.Text = Convert.ToString(row.Cells["BillAmount"].Value);
                txtPeriod.Text = Convert.ToString(row.Cells["BillPeriod"].Value);
            };
        }
        private void FrmBiils_Load(object sender, EventArgs e) { RefreshList(); }
        private void RefreshList()
        {
            DbUi.Run(db => dataGridView1.DataSource = db.Bills.OrderBy(x => x.BillTitle).Select(x => new { x.BillId, x.BillTitle, x.BillAmount, x.BillPeriod }).ToList());
        }
        private void Fill(Bills record)
        {
            record.BillTitle = DomainRules.Text(txtTitle.Text, "Bill title");
            record.BillAmount = DomainRules.Amount(txtAmount.Text, CultureInfo.CurrentCulture);
            record.BillPeriod = DomainRules.Text(txtPeriod.Text, "Period");
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db => { var record = new Bills(); Fill(record); db.Bills.Add(record); }, true)) RefreshList();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db => Fill(DbUi.Required(db.Bills.Find(DomainRules.Id(txtBillId.Text)))), true)) RefreshList();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (DbUi.ConfirmDelete() && DbUi.Run(db => db.Bills.Remove(DbUi.Required(db.Bills.Find(DomainRules.Id(txtBillId.Text)))), true)) RefreshList();
        }
		private void btnBanks_Click(object sender, EventArgs e)
		{
			FormLink.BanksLink();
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
