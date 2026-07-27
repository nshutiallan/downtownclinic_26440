using Microsoft.Data.SqlClient;

namespace downtownclinic_26440
{
    public partial class RegisterPatientForm : Form
    {
        private TextBox txtFullName = null!;
        private TextBox txtAge = null!;
        private TextBox txtTelephone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtPassword = null!;
        private ComboBox cmbSex = null!;
        private Label lblError = null!;

        public RegisterPatientForm()
        {
            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            this.Text = "DowntownHospital – Patient Registration";
            this.Size = new Size(480, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Styles.PrimaryColor };
            Label lblTitle = new Label
            {
                Text = "Create Patient Account",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(110, 20)
            };
            pnlTop.Controls.Add(lblTitle);
            this.Controls.Add(pnlTop);

            int y = 90;
            AddField("Full Name *", ref txtFullName, y); y += 50;
            AddField("Age *", ref txtAge, y); y += 50;
            AddSexField(y); y += 50;
            AddField("Telephone", ref txtTelephone, y); y += 50;
            AddField("Email (login) *", ref txtEmail, y); y += 50;
            AddField("Password *", ref txtPassword, y, true); y += 50;

            Button btnRegister = new Button
            {
                Text = "Create Account",
                Location = new Point(60, y + 5),
                Size = new Size(340, 45),
                BackColor = Styles.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            lblError = new Label
            {
                ForeColor = Styles.DangerColor,
                Font = Styles.SmallFont,
                Location = new Point(60, y + 60),
                Width = 340,
                TextAlign = ContentAlignment.MiddleCenter
            };

            this.Controls.AddRange(new Control[] { btnRegister, lblError });
        }

        private void AddField(string label, ref TextBox tb, int y, bool isPass = false)
        {
            Label lbl = new Label { Text = label, Location = new Point(60, y), AutoSize = true, Font = Styles.SmallFont };
            tb = new TextBox { Location = new Point(200, y - 3), Width = 200, Font = Styles.RegularFont, UseSystemPasswordChar = isPass };
            this.Controls.Add(lbl);
            this.Controls.Add(tb);
        }

        private void AddSexField(int y)
        {
            Label lbl = new Label { Text = "Sex *", Location = new Point(60, y), AutoSize = true, Font = Styles.SmallFont };
            cmbSex = new ComboBox { Location = new Point(200, y - 3), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = Styles.RegularFont };
            cmbSex.Items.AddRange(new[] { "Male", "Female", "Other" });
            cmbSex.SelectedIndex = 0;
            this.Controls.Add(lbl);
            this.Controls.Add(cmbSex);
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Please fill all required (*) fields.";
                return;
            }
            if (!int.TryParse(txtAge.Text, out int age) || age <= 0)
            {
                lblError.Text = "Please enter a valid age.";
                return;
            }
            try
            {
                string hashed = DatabaseHelper.HashPassword(txtPassword.Text);
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO PATIENT (fullname, age, sex, telephone, email, password) VALUES (@n,@a,@s,@t,@e,@p)",
                    new[]
                    {
                        new SqlParameter("@n", txtFullName.Text),
                        new SqlParameter("@a", age),
                        new SqlParameter("@s", cmbSex.SelectedItem?.ToString() ?? "Other"),
                        new SqlParameter("@t", txtTelephone.Text),
                        new SqlParameter("@e", txtEmail.Text),
                        new SqlParameter("@p", hashed)
                    });
                MessageBox.Show("Account created! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
