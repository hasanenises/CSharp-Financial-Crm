using System;
using System.Data;
using System.Data.Entity;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    internal static class DbUi
    {
        public static bool Run(Action<FinancialCrmDbEntities> action, bool transaction = false)
        {
            try
            {
                using (var db = new FinancialCrmDbEntities())
                {
                    if (!transaction) { action(db); return true; }
                    using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
                    {
                        action(db);
                        db.SaveChanges();
                        tx.Commit();
                        return true;
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Input or database error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                MessageBox.Show("The change could not be saved. Check duplicate or linked records and retry.", "Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Database operation failed. Check SQL Server and the setup instructions, then retry.", "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
        public static T Required<T>(T item) where T : class
        {
            if (item == null) throw new InvalidOperationException("Record not found. Refresh the list.");
            return item;
        }
        public static void Grid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
        }
        public static bool ConfirmDelete()
        {
            return MessageBox.Show("Delete the selected record?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
