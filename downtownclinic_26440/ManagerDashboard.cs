using Microsoft.Data.SqlClient;

namespace downtownclinic_26440
{
    public partial class ManagerDashboard : Form
    {
        private TabControl tabs = null!;
        private TabPage tabDoctors = null!, tabServices = null!, tabAppointments = null!;

        
        private TextBox txtDocName = null!, txtDocEmail = null!, txtDocPass = null!, txtServiceName = null!;
        private ComboBox cmbDoctorForService = null!;

        
        private DataGridView dgvDoctors = null!;
        private DataGridView dgvServices = null!;
        private DataGridView dgvAllAppointments = null!;

        public ManagerDashboard()
        {
            InitializeComponentLayout();
            LoadAllData();
        }

        private void InitializeComponentLayout()
        {
            this.Text = "DowntownHospital - Manager Panel";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

           
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Styles.DarkColor };
            Label lblTitle = new Label { Text = "Hospital Management Panel", ForeColor = Color.White, Font = new Font("Segoe UI", 15, FontStyle.Bold), Location = new Point(20, 18), AutoSize = true };
            Button btnLogout = new Button { Text = "Logout", Location = new Point(880, 18), Width = 85, Height = 30, BackColor = Styles.DangerColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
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

            tabDoctors = new TabPage("  Doctors Registration  ") { BackColor = Color.White };
            tabServices = new TabPage("  Services Management  ") { BackColor = Color.White };
            tabAppointments = new TabPage("  All Appointments  ") { BackColor = Color.White };

            BuildDoctorsTab();
            BuildServicesTab();
            BuildAppointmentsTab();

            tabs.TabPages.AddRange(new TabPage[] { tabDoctors, tabServices, tabAppointments });
            tabs.SelectedIndexChanged += (s, e) => LoadAllData();

            
            Panel pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            pnlMain.Controls.Add(tabs);
            this.Controls.Add(pnlMain);

            pnlMain.BringToFront();
            tabs.BringToFront(); 

            
            this.Refresh();
        }

        private void BuildDoctorsTab()
        {
            
            GroupBox gb = new GroupBox { Text = " Register Doctor ", Location = new Point(20, 20), Size = new Size(350, 280), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtDocName = CreateField(gb, "Full Name:", 40);
            txtDocEmail = CreateField(gb, "Email:", 90);
            txtDocPass = CreateField(gb, "Password:", 140, true);
            Button btn = new Button { Text = "Register Doctor", Location = new Point(100, 200), Size = new Size(150, 40), BackColor = Styles.PrimaryColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btn.Click += BtnRegisterDoctor_Click;
            gb.Controls.Add(btn);

            
            Label lbl = new Label { Text = "Saved Doctors:", Location = new Point(390, 20), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            dgvDoctors = CreateGrid(390, 45, 560, 500);

            tabDoctors.Controls.AddRange(new Control[] { gb, lbl, dgvDoctors });
        }

        private void BuildServicesTab()
        {
            
            GroupBox gb = new GroupBox { Text = " Create & Assign Service ", Location = new Point(20, 20), Size = new Size(350, 250), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtServiceName = CreateField(gb, "Service Name:", 40);
            Label lblD = new Label { Text = "Assign to Doctor:", Location = new Point(20, 95), AutoSize = true, Font = Styles.RegularFont };
            cmbDoctorForService = new ComboBox { Location = new Point(140, 92), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
            Button btn = new Button { Text = "Create Service", Location = new Point(100, 160), Size = new Size(150, 40), BackColor = Styles.AccentColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btn.Click += BtnCreateService_Click;
            gb.Controls.AddRange(new Control[] { lblD, cmbDoctorForService, btn });

            
            Label lbl = new Label { Text = "Saved Services:", Location = new Point(390, 20), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            dgvServices = CreateGrid(390, 45, 560, 500);

            tabServices.Controls.AddRange(new Control[] { gb, lbl, dgvServices });
        }

        private void BuildAppointmentsTab()
        {
            
            Label lbl = new Label { Text = "All Appointment Requests:", Location = new Point(15, 15), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            dgvAllAppointments = CreateGrid(15, 45, 940, 510);
            tabAppointments.Controls.AddRange(new Control[] { lbl, dgvAllAppointments });
        }

        
        private TextBox CreateField(GroupBox gb, string label, int y, bool isPass = false)
        {
            Label lbl = new Label { Text = label, Location = new Point(20, y), AutoSize = true, Font = Styles.RegularFont };
            TextBox tb = new TextBox { Location = new Point(140, y - 3), Width = 190, UseSystemPasswordChar = isPass };
            gb.Controls.AddRange(new Control[] { lbl, tb });
            return tb;
        }

        private DataGridView CreateGrid(int x, int y, int w, int h)
        {
            return new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                ReadOnly = true,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };
        }

        
        private void LoadAllData()
        {
            try
            {
                
                dgvDoctors.DataSource = DatabaseHelper.ExecuteQuery("SELECT doctor_ID as ID, fullname as Name, email as Email FROM DOCTOR");

                
                dgvServices.DataSource = DatabaseHelper.ExecuteQuery(
                    "SELECT s.service_ID as ID, s.service_Name as Service, d.fullname as Doctor FROM SERVICE s JOIN DOCTOR d ON s.doctor_id = d.doctor_ID");

               
                string q = @"SELECT p.fullname as Patient, d.fullname as [To Doctor], s.service_Name as Service, 
                                    a.appointment_datetime as [Date & Time], a.status as Status 
                             FROM APPOINTMENT a 
                             JOIN PATIENT p ON a.patient_id = p.patient_ID 
                             JOIN DOCTOR d ON a.doctor_id = d.doctor_ID 
                             JOIN SERVICE s ON a.service_id = s.service_ID";
                dgvAllAppointments.DataSource = DatabaseHelper.ExecuteQuery(q);

                
                var dt = DatabaseHelper.ExecuteQuery("SELECT doctor_ID, fullname FROM DOCTOR");
                cmbDoctorForService.DisplayMember = "fullname";
                cmbDoctorForService.ValueMember = "doctor_ID";
                cmbDoctorForService.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegisterDoctor_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocEmail.Text) || string.IsNullOrWhiteSpace(txtDocPass.Text)) return;
            string hashed = DatabaseHelper.HashPassword(txtDocPass.Text);
            DatabaseHelper.ExecuteNonQuery("INSERT INTO DOCTOR (fullname, email, password) VALUES (@n,@e,@p)",
                new[] { new SqlParameter("@n", txtDocName.Text), new SqlParameter("@e", txtDocEmail.Text), new SqlParameter("@p", hashed) });
            MessageBox.Show("Doctor Saved."); LoadAllData();
        }

        private void BtnCreateService_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceName.Text) || cmbDoctorForService.SelectedValue == null) return;

            
            if (cmbDoctorForService.SelectedValue is not int docId) return;

            DatabaseHelper.ExecuteNonQuery("INSERT INTO SERVICE (service_Name, doctor_id) VALUES (@n,@d)",
                new[] { new SqlParameter("@n", txtServiceName.Text), new SqlParameter("@d", docId) });
            MessageBox.Show("Service Saved."); LoadAllData();
        }
    }
}
