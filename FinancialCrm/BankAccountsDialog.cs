using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    internal sealed class BankAccountsDialog : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly TextBox bankName = new TextBox();
        private readonly TextBox accountNumber = new TextBox();
        private int selectedId;
        public BankAccountsDialog()
        {
            Text = "Manage bank accounts";
            ClientSize = new Size(660, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 10);
            var info = new Label { Text = "New accounts start at zero; record opening deposits in Bank Processes.", Left = 12, Top = 12, Width = 635, Height = 26 };
            grid.SetBounds(12, 44, 636, 245);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DbUi.Grid(grid);
            grid.CellClick += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = grid.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["BankId"].Value);
                bankName.Text = Convert.ToString(row.Cells["BankTitle"].Value);
                accountNumber.Text = Convert.ToString(row.Cells["BankAccountNumber"].Value);
            };
            var nameLabel = new Label { Text = "Bank name", Left = 12, Top = 306, Width = 120 };
            bankName.SetBounds(132, 302, 516, 26);
            bankName.MaxLength = 50;
            var accountLabel = new Label { Text = "Account label", Left = 12, Top = 338, Width = 120 };
            accountNumber.SetBounds(132, 334, 516, 26);
            accountNumber.MaxLength = 50;
            Controls.AddRange(new Control[] { info, grid, nameLabel, bankName, accountLabel, accountNumber });
            ButtonFor("Create", 12, CreateAccount);
            ButtonFor("Update", 130, UpdateAccount);
            ButtonFor("Delete", 248, DeleteAccount);
            ButtonFor("Close", 534, Close);
            Load += (sender, args) => RefreshAccounts();
        }
        private void ButtonFor(string title, int x, Action action)
        {
            var button = new Button { Text = title, Left = x, Top = 375, Width = 114, Height = 31 };
            button.Click += (sender, args) => action();
            Controls.Add(button);
        }
        private void RefreshAccounts()
        {
            DbUi.Run(db => grid.DataSource = db.Banks.OrderBy(x => x.BankTitle).Select(x => new { x.BankId, x.BankTitle, x.BankAccountNumber, x.BankBalance }).ToList());
            selectedId = 0;
            bankName.Clear();
            accountNumber.Clear();
        }
        private void Fill(FinancialCrmDbEntities db, Banks bank)
        {
            var title = DomainRules.Text(bankName.Text, "Bank name");
            if (db.Banks.Any(x => x.BankId != bank.BankId && x.BankTitle == title))
                throw new InvalidOperationException("An account with that name already exists.");
            bank.BankTitle = title;
            bank.BankAccountNumber = string.IsNullOrWhiteSpace(accountNumber.Text) ? null : DomainRules.Text(accountNumber.Text, "Account label");
        }
        private void CreateAccount()
        {
            if (DbUi.Run(db => { var bank = new Banks { BankBalance = 0 }; Fill(db, bank); db.Banks.Add(bank); }, true)) RefreshAccounts();
        }
        private void UpdateAccount()
        {
            if (DbUi.Run(db => Fill(db, DbUi.Required(db.Banks.Find(selectedId))), true)) RefreshAccounts();
        }
        private void DeleteAccount()
        {
            if (!DbUi.ConfirmDelete()) return;
            if (DbUi.Run(db =>
            {
                var bank = DbUi.Required(db.Banks.Find(selectedId));
                if ((bank.BankBalance ?? 0) != 0 || db.BankProcesses.Any(x => x.BankId == bank.BankId))
                    throw new InvalidOperationException("Only unused zero-balance accounts can be deleted.");
                db.Banks.Remove(bank);
            }, true)) RefreshAccounts();
        }
    }
}
