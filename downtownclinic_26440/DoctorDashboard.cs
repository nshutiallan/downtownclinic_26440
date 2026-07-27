using Microsoft.Data.SqlClient;

namespace downtownclinic_26440
{
    public partial class DoctorDashboard : Form
    {
        private DataGridView dgvAppointments = null!;
        private Button btnApprove = null!;
        private Button btnDeny = null!;

        public DoctorDashboard()
        {
            InitializeComponentLayout();
            LoadAppointments();
        }

        private void InitializeComponentLayout()
        {
            this.Text = $"DowntownHospital - Dr. {Session.UserName}";
            this.Size = new Size(850, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Header
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Styles.PrimaryColor };
            Label lblTitle = new Label
            {
                Text = $"Dr. {Session.UserName}  -  My Appointments",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(20, 18),
                AutoSize = true
            };
            Button btnLogout = new Button
            {
                Text = "Logout",
                Location = new Point(735, 18),
                Width = 85,
                Height = 30,
                BackColor = Styles.DangerColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();
            pnlTop.Controls.AddRange(new Control[] { lblTitle, btnLogout });
            this.Controls.Add(pnlTop);

            // Appointment grid
            dgvAppointments = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(800, 330),
                ReadOnly = true,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                Font = Styles.SmallFont
            };
            dgvAppointments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.Controls.Add(dgvAppointments);

            // Approve / Deny buttons
            btnApprove = new Button
            {
                Text = "Approve",
                Location = new Point(20, 430),
                Size = new Size(140, 42),
                BackColor = Styles.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += (s, e) => UpdateStatus("Approved");

            btnDeny = new Button
            {
                Text = "Deny",
                Location = new Point(175, 430),
                Size = new Size(140, 42),
                BackColor = Styles.DangerColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDeny.FlatAppearance.BorderSize = 0;
            btnDeny.Click += (s, e) => UpdateStatus("Denied");

            this.Controls.AddRange(new Control[] { btnApprove, btnDeny });
        }

        private void LoadAppointments()
        {
            string q = @"SELECT a.appointment_ID AS ID,
                                p.fullname AS Patient,
                                s.service_Name AS Service,
                                a.appointment_datetime AS [Date & Time],
                                a.status AS Status
                         FROM APPOINTMENT a
                         JOIN PATIENT p ON a.patient_id = p.patient_ID
                         JOIN SERVICE s ON a.service_id = s.service_ID
                         WHERE a.doctor_id = @did
                         ORDER BY a.appointment_datetime";
            dgvAppointments.DataSource = DatabaseHelper.ExecuteQuery(q,
                new[] { new SqlParameter("@did", Session.UserID) });
        }

        private void UpdateStatus(string newStatus)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int aid = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["ID"].Value);
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE APPOINTMENT SET status=@s WHERE appointment_ID=@id",
                new[] { new SqlParameter("@s", newStatus), new SqlParameter("@id", aid) });
            LoadAppointments();
        }
    }
}
