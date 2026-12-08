using Microsoft.Data.SqlClient;

namespace Week4_CitizenQueue_Crud
{
    public partial class Form1 : Form
    {
        private readonly QueueRepository _repository = new(
            @"Server=.\SQLEXPRESS;Database=Week4_CitizenQueue_Test;Trusted_Connection=True;TrustServerCertificate=True;");

        public Form1()
        {
            InitializeComponent();
            LoadQueueGrid();
        }

        private void LoadQueueGrid()
        {
            try
            {
                dgvQueue.DataSource = _repository.GetAll();
                lblStatus.Text = "Queue loaded.";
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to connect to the database.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryValidateInputs(out string name, out string service, out int priority)
        {
            name = txtCitizenName.Text.Trim();
            service = txtServiceType.Text.Trim();
            priority = 0;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(service))
            {
                MessageBox.Show("Citizen Name and Service Type are required.", "Validation Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtPriorityLevel.Text.Trim(), out priority) || priority < 1 || priority > 4)
            {
                MessageBox.Show("Priority Level must be a whole number from 1 to 4.", "Validation Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!TryValidateInputs(out string name, out string service, out int priority))
            {
                return;
            }

            try
            {
                _repository.Add(name, service, priority);
                LoadQueueGrid();
                ClearInputs();
                lblStatus.Text = $"Added {name}.";
            }
            catch (SqlException)
            {
                MessageBox.Show("A database error occurred while saving the record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvQueue.CurrentRow?.DataBoundItem is not QueueItem selected)
            {
                MessageBox.Show("Select a row first before updating.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateInputs(out string name, out string service, out int priority))
            {
                return;
            }

            try
            {
                if (_repository.Update(selected.QueueId, name, service, priority) > 0)
                {
                    LoadQueueGrid();
                    lblStatus.Text = $"Updated QueueId {selected.QueueId}.";
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("A database error occurred while updating the record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvQueue.CurrentRow?.DataBoundItem is not QueueItem selected)
            {
                MessageBox.Show("Select a row first before deleting.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_repository.Delete(selected.QueueId) > 0)
                {
                    LoadQueueGrid();
                    ClearInputs();
                    lblStatus.Text = $"Deleted QueueId {selected.QueueId}.";
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("A database error occurred while deleting the record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvQueue_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvQueue.CurrentRow?.DataBoundItem is QueueItem selected)
            {
                txtCitizenName.Text = selected.CitizenName;
                txtServiceType.Text = selected.ServiceType;
                txtPriorityLevel.Text = selected.PriorityLevel.ToString();
            }
        }

        private void ClearInputs()
        {
            txtCitizenName.Clear();
            txtServiceType.Clear();
            txtPriorityLevel.Clear();
        }
    }
}