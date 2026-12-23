using System;
using System.Linq;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmLogin : Form
    {
        private bool firstRun;
        public FrmLogin()
        {
            InitializeComponent();
            txtPassword.Multiline = false;
            txtPassword.UseSystemPasswordChar = true;
            txtUserName.MaxLength = 50;
            txtPassword.MaxLength = 256;
            AcceptButton = btnLogin;
            Load += (sender, args) => DbUi.Run(db =>
            {
                firstRun = !db.Users.Any();
                btnLogin.Text = firstRun ? "Create first account" : "Login";
                if (firstRun) MessageBox.Show("Welcome! Create your first local account with a password of at least 12 characters.", "First run");
            });
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            int loggedIn = 0;
            bool success = DbUi.Run(db =>
            {
                var name = DomainRules.Text(txtUserName.Text, "Username");
                var password = txtPassword.Text;
                if (!db.Users.Any())
                {
                    if (!firstRun) throw new InvalidOperationException("Reload the login screen to create the first account.");
                    var account = new Users { UserName = name, Password = Passwords.Hash(password) };
                    db.Users.Add(account);
                    db.SaveChanges();
                    loggedIn = account.UserId;
                    return;
                }
                var user = db.Users.FirstOrDefault(x => x.UserName == name);
                if (user == null || !Passwords.Verify(password, user.Password))
                    throw new InvalidOperationException("Invalid username or password.");
                if (!Passwords.IsHashed(user.Password)) user.Password = Passwords.UpgradeLegacy(password);
                loggedIn = user.UserId;
            }, true);
            txtPassword.Clear();
            if (success && loggedIn > 0)
            {
                // Enter only when DbUi has completed the database transaction.
                FormLink.CurrentUserId = loggedIn;
                FormLink.DashboardLink();
            }
        }
    }
}
