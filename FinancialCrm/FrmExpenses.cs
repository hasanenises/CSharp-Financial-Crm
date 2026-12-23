using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmExpenses : Form
    {
        public FrmExpenses()
        {
            InitializeComponent();
            DbUi.Grid(dataGridView1);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            dataGridView1.CellClick += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dataGridView1.Rows[e.RowIndex];
                txtSpendingId.Text = Convert.ToString(row.Cells["SpendingId"].Value);
                txtSpendingTitle.Text = Convert.ToString(row.Cells["SpendingTitle"].Value);
                txtSpendingAmount.Text = Convert.ToString(row.Cells["SpendingAmount"].Value);
                if (row.Cells["SpendingDate"].Value is DateTime) dtpSpendingDate.Value = (DateTime)row.Cells["SpendingDate"].Value;
                if (row.Cells["CategoryId"].Value != null) cmbCategory.SelectedValue = row.Cells["CategoryId"].Value;
            };
        }
        private void FrmExpenses_Load(object sender, EventArgs e)
        {
            DbUi.Run(db =>
            {
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
                cmbCategory.DataSource = db.Categories.OrderBy(x => x.CategoryName).ToList();
            });
            Spendinglist();
        }
        private void Spendinglist()
        {
            DbUi.Run(db =>
            {
                dataGridView1.DataSource = db.Spendings.OrderByDescending(x => x.SpendingDate).Select(x => new { x.SpendingId, x.SpendingTitle, x.SpendingAmount, x.SpendingDate, x.CategoryId, CategoryName = x.Categories.CategoryName }).ToList();
                dataGridView1.Columns["CategoryId"].Visible = false;
            });
        }
        private void Fill(FinancialCrmDbEntities db, Spendings record)
        {
            if (!(cmbCategory.SelectedValue is int)) throw new InvalidOperationException("Create a category and select it first.");
            var category = DbUi.Required(db.Categories.Find((int)cmbCategory.SelectedValue));
            record.SpendingTitle = DomainRules.Text(txtSpendingTitle.Text, "Expense title");
            record.SpendingAmount = DomainRules.Amount(txtSpendingAmount.Text, CultureInfo.CurrentCulture);
            record.SpendingDate = dtpSpendingDate.Value.Date;
            record.CategoryId = category.CategoryId;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db => { var record = new Spendings(); Fill(db, record); db.Spendings.Add(record); }, true)) Spendinglist();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db => Fill(db, DbUi.Required(db.Spendings.Find(DomainRules.Id(txtSpendingId.Text)))), true)) Spendinglist();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (DbUi.ConfirmDelete() && DbUi.Run(db => db.Spendings.Remove(DbUi.Required(db.Spendings.Find(DomainRules.Id(txtSpendingId.Text)))), true)) Spendinglist();
        }
		private void btnCategory_Click(object sender, EventArgs e)
		{
			FormLink.CategoryLink();
		}

		private void btnBanks_Click(object sender, EventArgs e)
		{
			FormLink.BanksLink();
		}

		private void btnBills_Click(object sender, EventArgs e)
		{
			FormLink.BillsLink();
		}

		private void btnBankProcesses_Click(object sender, EventArgs e)
		{
			FormLink.BankProcessesLink();
		}

		private void btnDashboard_Click(object sender, EventArgs e)
		{
			FormLink.DashboardLink();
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
