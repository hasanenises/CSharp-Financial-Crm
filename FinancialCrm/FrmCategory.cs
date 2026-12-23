using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmCategory : Form
    {
        public FrmCategory()
        {
            InitializeComponent();
            DbUi.Grid(dataGridView1);
        }
        private void FrmCategory_Load(object sender, EventArgs e) { CategoryList(); }
        private void CategoryList()
        {
            DbUi.Run(db => dataGridView1.DataSource = db.Categories.OrderBy(x => x.CategoryName).Select(x => new { x.CategoryId, x.CategoryName }).ToList());
        }
        private string NameFor(FinancialCrmDbEntities db, int exceptId = 0)
        {
            string name = DomainRules.Text(txtCategoryName.Text, "Category name");
            if (db.Categories.Any(x => x.CategoryName == name && x.CategoryId != exceptId))
                throw new InvalidOperationException("That category already exists.");
            return name;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db => db.Categories.Add(new Categories { CategoryName = NameFor(db) }), true)) CategoryList();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db =>
            {
                var record = DbUi.Required(db.Categories.Find(DomainRules.Id(txtCategoryId.Text)));
                record.CategoryName = NameFor(db, record.CategoryId);
            }, true)) CategoryList();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!DbUi.ConfirmDelete()) return;
            if (DbUi.Run(db =>
            {
                var record = DbUi.Required(db.Categories.Find(DomainRules.Id(txtCategoryId.Text)));
                if (db.Spendings.Any(x => x.CategoryId == record.CategoryId))
                    throw new InvalidOperationException("Move or remove expenses from this category first.");
                db.Categories.Remove(record);
            }, true)) CategoryList();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            txtCategoryId.Text = Convert.ToString(row.Cells["CategoryId"].Value);
            txtCategoryName.Text = Convert.ToString(row.Cells["CategoryName"].Value);
        }
		private void btnBanks_Click(object sender, EventArgs e)
		{
			FormLink.BanksLink();
		}

		private void btnBills_Click(object sender, EventArgs e)
		{
			FormLink.BillsLink();
		}

		private void btnExpenses_Click(object sender, EventArgs e)
		{
			FormLink.ExpensesLink();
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
