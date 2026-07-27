using Microsoft.Data.SqlClient;

namespace downtownclinic_26440
{
    public partial class LoginForm : Form
    {
        private TextBox txtEmail = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Button btnRegister = null!;
        private Label lblError = null!;

        public LoginForm()
        {
            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            this.Text = "DowntownHospital – Login";
            this.Size = new Size(420, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;


            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Styles.PrimaryColor
            };
            Label lblHospital = new Label
            {
                Text = " DowntownHospital",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(55, 30)
            };
            Label lblSub = new Label
            {
                Text = "Appointment System",
                ForeColor = Color.FromArgb(200, 230, 255),
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(120, 75)
            };
            header.Controls.AddRange(new Control[] { lblHospital, lblSub });
            this.Controls.Add(header);


            Label l1 = new Label { Text = "Email Address", Location = new Point(50, 155), AutoSize = true, Font = Styles.SmallFont };
            txtEmail = new TextBox { Location = new Point(50, 173), Width = 310, Font = Styles.RegularFont };

            Label l2 = new Label { Text = "Password", Location = new Point(50, 215), AutoSize = true, Font = Styles.SmallFont };
            txtPassword = new TextBox { Location = new Point(50, 233), Width = 310, Font = Styles.RegularFont, UseSystemPasswordChar = true };


            btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(50, 285),
                Size = new Size(310, 48),
                BackColor = Styles.PrimaryColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;


            btnRegister = new Button
            {
                Text = "New Patient? Create Account",
                Location = new Point(100, 350),
                Size = new Size(220, 30),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Styles.PrimaryColor,
                Font = Styles.SmallFont,
                Cursor = Cursors.Hand,
                BackColor = Color.White
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += (s, e) => new RegisterPatientForm().ShowDialog();

            lblError = new Label
            {
                ForeColor = Styles.DangerColor,
                Font = Styles.SmallFont,
                Location = new Point(50, 395),
                Width = 310,
                TextAlign = ContentAlignment.MiddleCenter
            };



            this.Controls.AddRange(new Control[] { l1, txtEmail, l2, txtPassword, btnLogin, btnRegister, lblError });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text;
            lblError.Text = "";

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                lblError.Text = "Please enter both email and password.";
                return;
            }

            
            if (email == "manager@hospital.com" && pass == "manager123")
            {
                Session.UserID = -1;
                Session.UserName = "Manager";
                Session.Role = Session.UserRole.Manager;
                try { OpenDashboard(new ManagerDashboard()); }
                catch (Exception ex) { lblError.Text = "DB error: " + ex.Message; }
                return;
            }

           
            try
            {
                string hashed = DatabaseHelper.HashPassword(pass);

                var dtDoc = DatabaseHelper.ExecuteQuery(
                    "SELECT doctor_ID, fullname FROM DOCTOR WHERE email=@e AND password=@p",
                    new[] { new SqlParameter("@e", email), new SqlParameter("@p", hashed) });
                if (dtDoc.Rows.Count > 0)
                {
                    Session.UserID = (int)dtDoc.Rows[0]["doctor_ID"];
                    Session.UserName = dtDoc.Rows[0]["fullname"]?.ToString();
                    Session.Role = Session.UserRole.Doctor;
                    OpenDashboard(new DoctorDashboard());
                    return;
                }

                var dtPat = DatabaseHelper.ExecuteQuery(
                    "SELECT patient_ID, fullname FROM PATIENT WHERE email=@e AND password=@p",
                    new[] { new SqlParameter("@e", email), new SqlParameter("@p", hashed) });
                if (dtPat.Rows.Count > 0)
                {
                    Session.UserID = (int)dtPat.Rows[0]["patient_ID"];
                    Session.UserName = dtPat.Rows[0]["fullname"]?.ToString();
                    Session.Role = Session.UserRole.Patient;
                    OpenDashboard(new PatientDashboard());
                    return;
                }

                lblError.Text = "Invalid email or password.";
            }
            catch (Exception ex)
            {
                lblError.Text = "Connection error: " + ex.Message;
            }
        }

        private void InitializeComponent()
        {

        }

        private void OpenDashboard(Form f)
        {
            this.Hide();
            f.FormClosed += (s, ev) => this.Show();
            f.Show();
        }
    }
}
