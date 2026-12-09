using System;
using System.Windows.Forms;

namespace Week4_CitizenQueue_Crud
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtCitizenName;
        private TextBox txtServiceType;
        private TextBox txtPriorityLevel;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnExportCsv;
        private DataGridView dgvQueue;
        private Label lblName;
        private Label lblService;
        private Label lblPriority;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblName = new Label { Text = "Citizen Name:", Left = 20, Top = 20, Width = 100 };
            txtCitizenName = new TextBox { Left = 130, Top = 18, Width = 220 };

            lblService = new Label { Text = "Service Type:", Left = 20, Top = 55, Width = 100 };
            txtServiceType = new TextBox { Left = 130, Top = 53, Width = 220 };

            lblPriority = new Label { Text = "Priority (1-4):", Left = 20, Top = 90, Width = 100 };
            txtPriorityLevel = new TextBox { Left = 130, Top = 88, Width = 80 };

            btnSave = new Button { Text = "Add", Left = 380, Top = 18, Width = 90 };
            btnUpdate = new Button { Text = "Update", Left = 380, Top = 53, Width = 90 };
            btnDelete = new Button { Text = "Delete", Left = 480, Top = 18, Width = 90 };
            btnRefresh = new Button { Text = "Refresh", Left = 480, Top = 53, Width = 90 };
            btnExportCsv = new Button { Text = "Export CSV", Left = 380, Top = 88, Width = 190 };

            dgvQueue = new DataGridView
            {
                Left = 20,
                Top = 130,
                Width = 640,
                Height = 230,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            lblStatus = new Label { Text = "Ready.", Left = 20, Top = 370, Width = 640 };

            btnSave.Click += btnSave_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += (s, e) => LoadQueueGrid();
            btnExportCsv.Click += btnExportCsv_Click;
            dgvQueue.SelectionChanged += dgvQueue_SelectionChanged;

            ClientSize = new System.Drawing.Size(680, 410);
            Text = "Week 4 - Citizen Queue CRUD";
            Controls.AddRange(new Control[]
            {
                lblName, txtCitizenName, lblService, txtServiceType,
                lblPriority, txtPriorityLevel, btnSave, btnUpdate,
                btnDelete, btnRefresh, btnExportCsv, dgvQueue, lblStatus
            });
        }
    }
}