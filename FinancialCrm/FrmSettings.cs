using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmSettings : Form
    {
        public FrmSettings()
        {
            InitializeComponent();
            DbUi.Grid(dataGridView1);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 256;
            dataGridView1.CellClick += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dataGridView1.Rows[e.RowIndex];
                txtUserId.Text = Convert.ToString(row.Cells["UserId"].Value);
                txtUserName.Text = Convert.ToString(row.Cells["UserName"].Value);
                txtPassword.Clear();
            };
        }
        private void FrmSettings_Load(object sender, EventArgs e) { UserList(); }
        private void UserList()
        {
            DbUi.Run(db => dataGridView1.DataSource = db.Users.OrderBy(x => x.UserName).Select(x => new { x.UserId, x.UserName }).ToList());
        }
        private string NameFor(FinancialCrmDbEntities db, int exceptId = 0)
        {
            string name = DomainRules.Text(txtUserName.Text, "Username");
            if (db.Users.Any(x => x.UserName == name && x.UserId != exceptId))
                throw new InvalidOperationException("Username already exists.");
            return name;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db => db.Users.Add(new Users { UserName = NameFor(db), Password = Passwords.Hash(txtPassword.Text) }), true)) UserList();
            txtPassword.Clear();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (DbUi.Run(db =>
            {
                var user = DbUi.Required(db.Users.Find(DomainRules.Id(txtUserId.Text)));
                user.UserName = NameFor(db, user.UserId);
                if (!string.IsNullOrEmpty(txtPassword.Text)) user.Password = Passwords.Hash(txtPassword.Text);
            }, true)) UserList();
            txtPassword.Clear();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!DbUi.ConfirmDelete()) return;
            if (DbUi.Run(db =>
            {
                var user = DbUi.Required(db.Users.Find(DomainRules.Id(txtUserId.Text)));
                if (user.UserId == FormLink.CurrentUserId) throw new InvalidOperationException("You cannot delete the active account.");
                if (db.Users.Count() <= 1) throw new InvalidOperationException("Keep at least one account.");
                db.Users.Remove(user);
            }, true)) UserList();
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

		private void btnBankProcesses_Click(object sender, EventArgs e)
		{
			FormLink.BankProcessesLink();
		}

		private void btnDashboard_Click(object sender, EventArgs e)
		{
			FormLink.DashboardLink();
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			FormLink.LogoutLink();
		}
	}
}
