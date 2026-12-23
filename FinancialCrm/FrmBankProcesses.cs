using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmBankProcesses : Form
    {
        public FrmBankProcesses()
        {
            InitializeComponent();
            DbUi.Grid(dataGridView1);
            cmbProcessType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBank.DropDownStyle = ComboBoxStyle.DropDownList;
            dataGridView1.CellClick += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dataGridView1.Rows[e.RowIndex];
                txtProcessId.Text = Convert.ToString(row.Cells["BankProcessId"].Value);
                txtDescription.Text = Convert.ToString(row.Cells["Description"].Value);
                cmbProcessType.SelectedItem = Convert.ToString(row.Cells["ProcessType"].Value);
                txtAmount.Text = Convert.ToString(row.Cells["Amount"].Value);
                if (row.Cells["ProcessDate"].Value is DateTime) dtpProcessDate.Value = (DateTime)row.Cells["ProcessDate"].Value;
                if (row.Cells["BankId"].Value != null) cmbBank.SelectedValue = row.Cells["BankId"].Value;
            };
        }
        private void BankProcessList()
        {
            DbUi.Run(db =>
            {
                dataGridView1.DataSource = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Select(x => new
                {
                    x.BankProcessId, x.Description, x.ProcessType, x.Amount, x.ProcessDate, x.BankId, BankTitle = x.Banks.BankTitle
                }).ToList();
                dataGridView1.Columns["BankId"].Visible = false;
            });
        }
        private void FrmBankProcesses_Load(object sender, EventArgs e)
        {
            cmbProcessType.SelectedIndex = 0;
            DbUi.Run(db =>
            {
                cmbBank.DisplayMember = "BankTitle";
                cmbBank.ValueMember = "BankId";
                cmbBank.DataSource = db.Banks.OrderBy(x => x.BankTitle).ToList();
            });
            BankProcessList();
        }
        private Banks SelectedBank(FinancialCrmDbEntities db)
        {
            if (!(cmbBank.SelectedValue is int)) throw new InvalidOperationException("Select a bank.");
            return DbUi.Required(db.Banks.Find((int)cmbBank.SelectedValue));
        }
        private decimal SignedExisting(BankProcesses process)
        {
            if (!process.Amount.HasValue || !process.BankId.HasValue) throw new InvalidOperationException("This historical transaction is incomplete; correct it in the database before editing.");
            return DomainRules.Signed(process.ProcessType, process.Amount.Value);
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db =>
            {
                var bank = SelectedBank(db);
                var amount = DomainRules.Amount(txtAmount.Text, CultureInfo.CurrentCulture);
                var description = DomainRules.Text(txtDescription.Text, "Description");
                var type = cmbProcessType.Text;
                bank.BankBalance = DomainRules.Apply(bank.BankBalance ?? 0, DomainRules.Signed(type, amount));
                db.BankProcesses.Add(new BankProcesses { Description = description, Amount = amount, ProcessType = type, ProcessDate = dtpProcessDate.Value.Date, BankId = bank.BankId });
            }, true)) BankProcessList();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!DbUi.ConfirmDelete()) return;
            if (DbUi.Run(db =>
            {
                var process = DbUi.Required(db.BankProcesses.Find(DomainRules.Id(txtProcessId.Text)));
                decimal oldSigned = SignedExisting(process);
                var bank = DbUi.Required(db.Banks.Find(process.BankId.Value));
                bank.BankBalance = DomainRules.Apply(bank.BankBalance ?? 0, -oldSigned);
                db.BankProcesses.Remove(process);
            }, true)) BankProcessList();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db =>
            {
                var process = DbUi.Required(db.BankProcesses.Find(DomainRules.Id(txtProcessId.Text)));
                decimal oldSigned = SignedExisting(process);
                var previousBank = DbUi.Required(db.Banks.Find(process.BankId.Value));
                var nextBank = SelectedBank(db);
                var amount = DomainRules.Amount(txtAmount.Text, CultureInfo.CurrentCulture);
                var type = cmbProcessType.Text;
                var description = DomainRules.Text(txtDescription.Text, "Description");
                decimal newSigned = DomainRules.Signed(type, amount);
                if (previousBank.BankId == nextBank.BankId)
                    previousBank.BankBalance = DomainRules.Replace(previousBank.BankBalance ?? 0, oldSigned, newSigned);
                else
                {
                    previousBank.BankBalance = DomainRules.Apply(previousBank.BankBalance ?? 0, -oldSigned);
                    nextBank.BankBalance = DomainRules.Apply(nextBank.BankBalance ?? 0, newSigned);
                }
                process.Description = description;
                process.ProcessType = type;
                process.Amount = amount;
                process.ProcessDate = dtpProcessDate.Value.Date;
                process.BankId = nextBank.BankId;
            }, true)) BankProcessList();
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

		private void btnExpenses_Click(object sender, EventArgs e)
		{
			FormLink.ExpensesLink();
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
