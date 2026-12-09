using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CitizenQueue_Crud
{
    public partial class Form1 : Form
    {
        private readonly QueueRepository _repository = new(
            @"Server=.\SQLEXPRESS;Database=Week4_CitizenQueue_Test;Trusted_Connection=True;TrustServerCertificate=True;");

        private readonly string _currentUser = "";

        public Form1()
        {
            InitializeComponent();
            LoadQueueGrid();
        }

        public Form1(string currentUser) : this()
        {
            _currentUser = currentUser;
            this.Text = $"Week 4 - Citizen Queue CRUD (User: {_currentUser} | v{Application.ProductVersion})";
            AppLogger.SaveSetting("lastUser", _currentUser);
        }

        private void LoadQueueGrid()
        {
            try
            {
                dgvQueue.DataSource = _repository.GetAll();
                lblStatus.Text = "Queue loaded.";
            }
            catch (Exception ex)
            {
                AppLogger.Log("ERROR", $"Failed to load queue: {ex.Message}");
                lblStatus.Text = "Unable to load queue.";
            }
        }

        private void ClearInputs()
        {
            txtCitizenName.Clear();
            txtServiceType.Clear();
            txtPriorityLevel.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtPriorityLevel.Text.Trim(), out int priority))
                {
                    MessageBox.Show("Priority level must be a valid number.");
                    return;
                }

                _repository.Add(
                    txtCitizenName.Text.Trim(),
                    txtServiceType.Text.Trim(),
                    priority);

                AppLogger.Log("INFO", $"User '{_currentUser}' added queue item for '{txtCitizenName.Text.Trim()}'.");
                ClearInputs();
                LoadQueueGrid();
                lblStatus.Text = "Record saved.";
            }
            catch (Exception ex)
            {
                AppLogger.Log("ERROR", $"Save failed: {ex.Message}");
                MessageBox.Show("Unable to save record right now.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvQueue.CurrentRow == null) return;
                int id = Convert.ToInt32(dgvQueue.CurrentRow.Cells[0].Value);

                if (!int.TryParse(txtPriorityLevel.Text.Trim(), out int priority))
                {
                    MessageBox.Show("Priority level must be a valid number.");
                    return;
                }

                _repository.Update(
                    id,
                    txtCitizenName.Text.Trim(),
                    txtServiceType.Text.Trim(),
                    priority);

                AppLogger.Log("INFO", $"User '{_currentUser}' updated QueueId {id}.");
                ClearInputs();
                LoadQueueGrid();
                lblStatus.Text = "Record updated.";
            }
            catch (Exception ex)
            {
                AppLogger.Log("ERROR", $"Update failed: {ex.Message}");
                MessageBox.Show("Unable to update record right now.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvQueue.CurrentRow == null) return;
                int id = Convert.ToInt32(dgvQueue.CurrentRow.Cells[0].Value);

                _repository.Delete(id);

                AppLogger.Log("INFO", $"User '{_currentUser}' deleted QueueId {id}.");
                ClearInputs();
                LoadQueueGrid();
                lblStatus.Text = "Record deleted.";
            }
            catch (Exception ex)
            {
                AppLogger.Log("ERROR", $"Delete failed: {ex.Message}");
                MessageBox.Show("Unable to delete record right now.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadQueueGrid();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            ExportGridToCsv();
        }

        private void dgvQueue_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvQueue.CurrentRow == null || dgvQueue.CurrentRow.IsNewRow) return;

            txtCitizenName.Text = dgvQueue.CurrentRow.Cells[1].Value?.ToString() ?? "";
            txtServiceType.Text = dgvQueue.CurrentRow.Cells[2].Value?.ToString() ?? "";
            txtPriorityLevel.Text = dgvQueue.CurrentRow.Cells[3].Value?.ToString() ?? "";
        }

        private void ExportGridToCsv()
        {
            if (dgvQueue.Rows.Count == 0)
            {
                MessageBox.Show("Walang record sa table para i-export.");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "QueueReport.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                static string Csv(string? s) => "\"" + (s ?? string.Empty).Replace("\"", "\"\"") + "\"";

                using var writer = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true));
                writer.WriteLine($"Citizen Queue Report - Generated {DateTime.Now:yyyy-MM-dd HH:mm}");
                writer.WriteLine("QueueId,CitizenName,ServiceType,PriorityLevel");

                int exportedRows = 0;

                foreach (DataGridViewRow row in dgvQueue.Rows)
                {
                    if (row.IsNewRow) continue;

                    string c0 = Csv(row.Cells.Count > 0 ? row.Cells[0].Value?.ToString() : "");
                    string c1 = Csv(row.Cells.Count > 1 ? row.Cells[1].Value?.ToString() : "");
                    string c2 = Csv(row.Cells.Count > 2 ? row.Cells[2].Value?.ToString() : "");
                    string c3 = Csv(row.Cells.Count > 3 ? row.Cells[3].Value?.ToString() : "");

                    writer.WriteLine($"{c0},{c1},{c2},{c3}");
                    exportedRows++;
                }

                AppLogger.Log("INFO", $"User '{_currentUser}' exported {exportedRows} rows to '{sfd.FileName}'.");
                lblStatus.Text = $"CSV exported ({exportedRows} rows).";
                MessageBox.Show($"CSV report exported successfully ({exportedRows} rows).");
            }
            catch (UnauthorizedAccessException ex)
            {
                AppLogger.Log("ERROR", $"CSV export access denied: {ex.Message}");
                MessageBox.Show("Unable to save CSV file due to folder permissions.");
            }
            catch (IOException ex)
            {
                AppLogger.Log("ERROR", $"CSV export IO error: {ex.Message}");
                MessageBox.Show("Unable to write CSV file right now. Isara muna ang file sa Excel kung nakabukas.");
            }
            catch (Exception ex)
            {
                AppLogger.Log("ERROR", $"CSV export failed: {ex.Message}");
                MessageBox.Show("Unable to export CSV report right now.");
            }
        }
    }
}