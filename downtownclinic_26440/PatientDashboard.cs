using Microsoft.Data.SqlClient;

namespace downtownclinic_26440
{
    public partial class PatientDashboard : Form
    {

        private TabControl tabs = null!;
        private TabPage tabMyApps = null!;
        private TabPage tabBook = null!;
        private DataGridView dgvMyApps = null!;
        private DateTimePicker dtpUpdate = null!;
        private ComboBox cmbUpdateDoctor = null!;
        private ComboBox cmbUpdateService = null!;
        private Button btnCancel = null!;
        private Button btnUpdate = null!;


        private DataGridView dgvDoctors = null!;
        private ComboBox cmbDoctor = null!;
        private ComboBox cmbService = null!;
        private DateTimePicker dtpBook = null!;
        private Button btnBook = null!;

        public PatientDashboard()
        {
            InitializeComponentLayout();
            LoadData();
        }

        private void InitializeComponentLayout()
        {
            this.Text = "DowntownHospital - Patient Portal";
            this.Size = new Size(980, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;


            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Styles.PrimaryColor };
            Label lblTitle = new Label
            {
                Text = $"Welcome, {Session.UserName}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(20, 18),
                AutoSize = true
            };
            Button btnLogout = new Button
            {
                Text = "Logout",
                Location = new Point(865, 18),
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


            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = Styles.RegularFont,
                Padding = new Point(12, 6),
                HotTrack = true
            };

            tabMyApps = new TabPage("  My Appointments  ") { BackColor = Color.White };
            tabBook = new TabPage("  Book Appointment  ") { BackColor = Color.White };

            BuildMyAppointmentsTab();
            BuildBookTab();

            tabs.TabPages.AddRange(new TabPage[] { tabMyApps, tabBook });
            tabs.SelectedIndexChanged += (s, e) =>
            {
                if (tabs.SelectedTab == tabMyApps) LoadMyAppointments();
            };


            Panel pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            pnlMain.Controls.Add(tabs);
            this.Controls.Add(pnlMain);
            pnlMain.BringToFront();
        }


        private void BuildMyAppointmentsTab()
        {

            dgvMyApps = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(930, 380),
                ReadOnly = true,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                Font = Styles.SmallFont
            };
            dgvMyApps.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvMyApps.SelectionChanged += DgvMyApps_SelectionChanged;
            dgvMyApps.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow row in dgvMyApps.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString() ?? "";
                    if (status == "Approved") row.DefaultCellStyle.ForeColor = Styles.AccentColor;
                    else if (status == "Denied") row.DefaultCellStyle.ForeColor = Styles.DangerColor;
                    else row.DefaultCellStyle.ForeColor = Styles.PrimaryColor;
                }
            };
            tabMyApps.Controls.Add(dgvMyApps);

            Label lblInstr = new Label { Text = "Update Selected Appointment:", Location = new Point(15, 410), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Styles.DarkColor };

            Label lblU1 = new Label { Text = "Doctor:", Location = new Point(15, 445), AutoSize = true, Font = Styles.RegularFont };
            cmbUpdateDoctor = new ComboBox { Location = new Point(85, 442), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = Styles.RegularFont };
            cmbUpdateDoctor.SelectedIndexChanged += (s, e) => LoadUpdateServices();

            Label lblU2 = new Label { Text = "Service:", Location = new Point(310, 445), AutoSize = true, Font = Styles.RegularFont };
            cmbUpdateService = new ComboBox { Location = new Point(380, 442), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = Styles.RegularFont };

            Label lblU3 = new Label { Text = "Date & Time:", Location = new Point(15, 490), AutoSize = true, Font = Styles.RegularFont };
            dtpUpdate = new DateTimePicker
            {
                Location = new Point(120, 487),
                Width = 220,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd  HH:mm",
                Font = Styles.RegularFont,
                Value = DateTime.Now.AddDays(1)
            };

            btnUpdate = new Button
            {
                Text = "Confirm Changes",
                Location = new Point(380, 485),
                Size = new Size(180, 36),
                BackColor = Styles.PrimaryColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            btnCancel = new Button
            {
                Text = "Cancel Appointment",
                Location = new Point(580, 485),
                Size = new Size(180, 36),
                BackColor = Styles.DangerColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            tabMyApps.Controls.AddRange(new Control[] { lblInstr, lblU1, cmbUpdateDoctor, lblU2, cmbUpdateService, lblU3, dtpUpdate, btnUpdate, btnCancel });
        }


        private void BuildBookTab()
        {

            GroupBox gbForm = new GroupBox
            {
                Text = " Appointment Details ",
                Location = new Point(15, 15),
                Size = new Size(400, 300),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label l1 = new Label { Text = "Doctor:", Location = new Point(15, 38), AutoSize = true, Font = Styles.RegularFont };
            cmbDoctor = new ComboBox { Location = new Point(130, 35), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList, Font = Styles.RegularFont };
            cmbDoctor.SelectedIndexChanged += (s, e) => LoadServicesForDoctor();

            Label l2 = new Label { Text = "Service:", Location = new Point(15, 85), AutoSize = true, Font = Styles.RegularFont };
            cmbService = new ComboBox { Location = new Point(130, 82), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList, Font = Styles.RegularFont };

            Label l3 = new Label { Text = "Date & Time:", Location = new Point(15, 132), AutoSize = true, Font = Styles.RegularFont };
            dtpBook = new DateTimePicker
            {
                Location = new Point(130, 129),
                Width = 240,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd  HH:mm",
                Font = Styles.RegularFont,
                Value = DateTime.Now.AddDays(1)
            };

            btnBook = new Button
            {
                Text = "Send Appointment Request",
                Location = new Point(60, 225),
                Size = new Size(280, 45),
                BackColor = Styles.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            gbForm.Controls.AddRange(new Control[] { l1, cmbDoctor, l2, cmbService, l3, dtpBook, btnBook });
            tabBook.Controls.Add(gbForm);


            GroupBox gbDoctors = new GroupBox
            {
                Text = " Available Doctors & Services ",
                Location = new Point(430, 15),
                Size = new Size(510, 540),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            dgvDoctors = new DataGridView
            {
                Location = new Point(10, 25),
                Size = new Size(485, 500),
                ReadOnly = true,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = Styles.SmallFont
            };
            dgvDoctors.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvDoctors.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvDoctors.Rows[e.RowIndex];
                if (row.Cells["doctor_ID"].Value != null && row.Cells["doctor_ID"].Value != DBNull.Value)
                    cmbDoctor.SelectedValue = row.Cells["doctor_ID"].Value;
                if (row.Cells["service_ID"].Value != null && row.Cells["service_ID"].Value != DBNull.Value)
                    cmbService.SelectedValue = row.Cells["service_ID"].Value;
            };
            gbDoctors.Controls.Add(dgvDoctors);
            tabBook.Controls.Add(gbDoctors);
        }


        private void LoadData()
        {
            LoadMyAppointments();
            LoadDoctorDropdown();
            LoadDoctorsList();
        }

        private void LoadMyAppointments()
        {

            string q = @"SELECT a.appointment_ID  AS ID,
                                d.fullname          AS Doctor,
                                s.service_Name      AS Service,
                                a.appointment_datetime AS [Date & Time],
                                a.status            AS Status,
                                a.doctor_id,
                                a.service_id
                         FROM APPOINTMENT a
                         JOIN DOCTOR  d ON a.doctor_id  = d.doctor_ID
                         JOIN SERVICE s ON a.service_id = s.service_ID
                         WHERE a.patient_id = @pid
                         ORDER BY a.appointment_datetime DESC";
            dgvMyApps.DataSource = DatabaseHelper.ExecuteQuery(q,
                new[] { new SqlParameter("@pid", Session.UserID) });


            if (dgvMyApps.Columns.Contains("doctor_id"))
                dgvMyApps.Columns["doctor_id"]!.Visible = false;
            if (dgvMyApps.Columns.Contains("service_id"))
                dgvMyApps.Columns["service_id"]!.Visible = false;
        }

        private void LoadDoctorDropdown()
        {
            var dt = DatabaseHelper.ExecuteQuery("SELECT doctor_ID, fullname FROM DOCTOR ORDER BY fullname");

            cmbDoctor.DisplayMember = "fullname";
            cmbDoctor.ValueMember = "doctor_ID";
            cmbDoctor.DataSource = dt;


            cmbUpdateDoctor.DisplayMember = "fullname";
            cmbUpdateDoctor.ValueMember = "doctor_ID";
            cmbUpdateDoctor.DataSource = dt.Copy();
        }

        private void LoadServicesForDoctor()
        {
            if (cmbDoctor.SelectedValue == null || cmbDoctor.SelectedValue is not int docId) return;
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT service_ID, service_Name FROM SERVICE WHERE doctor_id=@did",
                new[] { new SqlParameter("@did", docId) });
            cmbService.DisplayMember = "service_Name";
            cmbService.ValueMember = "service_ID";
            cmbService.DataSource = dt;
        }

        private void InitializeComponent()
        {

        }

        private void LoadUpdateServices(int? serviceToSelect = null)
        {
            if (cmbUpdateDoctor.SelectedValue == null || cmbUpdateDoctor.SelectedValue is not int docId) return;
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT service_ID, service_Name FROM SERVICE WHERE doctor_id=@did",
                new[] { new SqlParameter("@did", docId) });
            cmbUpdateService.DataSource = null;
            cmbUpdateService.DisplayMember = "service_Name";
            cmbUpdateService.ValueMember = "service_ID";
            cmbUpdateService.DataSource = dt;
            if (serviceToSelect.HasValue) cmbUpdateService.SelectedValue = serviceToSelect.Value;
        }

        private bool isSyncing = false;
        private void DgvMyApps_SelectionChanged(object? sender, EventArgs e)
        {
            if (isSyncing || dgvMyApps.CurrentRow == null) return;
            isSyncing = true;
            try
            {
                var row = dgvMyApps.CurrentRow;
                if (row.Cells["doctor_id"].Value != DBNull.Value)
                {
                    cmbUpdateDoctor.SelectedValue = row.Cells["doctor_id"].Value;
                    int sid = Convert.ToInt32(row.Cells["service_id"].Value);
                    LoadUpdateServices(sid);
                }
                if (row.Cells["Date & Time"].Value != DBNull.Value)
                {
                    dtpUpdate.Value = Convert.ToDateTime(row.Cells["Date & Time"].Value);
                }
            }
            finally { isSyncing = false; }
        }

        private void LoadDoctorsList()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                @"SELECT d.doctor_ID, s.service_ID, d.fullname AS Doctor, s.service_Name AS Service
                  FROM DOCTOR d LEFT JOIN SERVICE s ON d.doctor_ID = s.doctor_id
                  ORDER BY d.fullname, s.service_Name");
            dgvDoctors.DataSource = dt;
            if (dgvDoctors.Columns.Contains("doctor_ID")) dgvDoctors.Columns["doctor_ID"]!.Visible = false;
            if (dgvDoctors.Columns.Contains("service_ID")) dgvDoctors.Columns["service_ID"]!.Visible = false;
        }


        private static DateTime TruncateSeconds(DateTime dt) =>
            new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0);

        private bool CheckConflict(int doctorId, DateTime dt, int excludeId = -1)
        {

            string q = excludeId == -1
                ? "SELECT COUNT(*) FROM APPOINTMENT WHERE doctor_id=@d AND appointment_datetime=@dt AND status != 'Denied'"
                : "SELECT COUNT(*) FROM APPOINTMENT WHERE doctor_id=@d AND appointment_datetime=@dt AND appointment_ID!=@ex AND status != 'Denied'";
            var pars = excludeId == -1
                ? new[] { new SqlParameter("@d", doctorId), new SqlParameter("@dt", dt) }
                : new[] { new SqlParameter("@d", doctorId), new SqlParameter("@dt", dt), new SqlParameter("@ex", excludeId) };
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(q, pars)) > 0;
        }


        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (cmbDoctor.SelectedValue == null || cmbService.SelectedValue == null)
            {
                MessageBox.Show("Please select a doctor and a service.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int docId = (int)cmbDoctor.SelectedValue;
            DateTime dt = TruncateSeconds(dtpBook.Value);

            if (dt < DateTime.Now)
            {
                MessageBox.Show("Please select another date and time in the future.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CheckConflict(docId, dt))
            {
                MessageBox.Show("doctor not available", "Time Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO APPOINTMENT (patient_id, doctor_id, service_id, appointment_datetime, status) VALUES (@p,@d,@s,@dt,'Pending')",
                new[]
                {
                    new SqlParameter("@p",  Session.UserID),
                    new SqlParameter("@d",  docId),
                    new SqlParameter("@s",  cmbService.SelectedValue),
                    new SqlParameter("@dt", dt)
                });

            MessageBox.Show("Appointment request sent successfully!", "Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tabs.SelectedTab = tabMyApps;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            if (dgvMyApps.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment to cancel.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Cancel this appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int aid = Convert.ToInt32(dgvMyApps.CurrentRow.Cells["ID"].Value);
            DatabaseHelper.ExecuteNonQuery("DELETE FROM APPOINTMENT WHERE appointment_ID=@id",
                new[] { new SqlParameter("@id", aid) });
            LoadMyAppointments();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvMyApps.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbUpdateDoctor.SelectedValue == null || cmbUpdateService.SelectedValue == null)
            {
                MessageBox.Show("Please select a doctor and a service.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int aid = Convert.ToInt32(dgvMyApps.CurrentRow.Cells["ID"].Value);
            int did = (int)cmbUpdateDoctor.SelectedValue;
            int sid = (int)cmbUpdateService.SelectedValue;
            DateTime newDt = TruncateSeconds(dtpUpdate.Value);

            if (newDt < DateTime.Now)
            {
                MessageBox.Show("Please select a date and time in the future.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CheckConflict(did, newDt, aid))
            {
                MessageBox.Show("doctor not available", "Time Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE APPOINTMENT SET doctor_id=@did, service_id=@sid, appointment_datetime=@dt, status='Pending' WHERE appointment_ID=@id",
                new[] {
                    new SqlParameter("@did", did),
                    new SqlParameter("@sid", sid),
                    new SqlParameter("@dt", newDt),
                    new SqlParameter("@id", aid)
                });

            MessageBox.Show("Appointment updated successfully. Status reset to Pending for approval.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadMyAppointments();
        }
    }
}
