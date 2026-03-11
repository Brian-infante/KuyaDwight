using Final_Project.StudentApp;

namespace Final_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void chbShow_CheckedChanged(object sender, EventArgs e)
        {
            if (chbShow.Checked)
            {
                txtPass.UseSystemPasswordChar = false; // show password
                txtPass.PasswordChar = '\0';
                chbShow.Text = "Hide";
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;  // hide password
                txtPass.PasswordChar = '•';
                chbShow.Text = "Show";
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Empty Password or Username.", "Error");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM student_account WHERE username=@username AND password=@password";
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose();

                if (count == 0)
                {
                    MessageBox.Show("Incorrect Username or Password");
                }

                else
                {
                    MessageBox.Show("Login Success!!");
                    new frmDashboard().Show();
                    this.Hide();

                }

            }

            catch
            {
                MessageBox.Show("Something Went Wrong!!", "Error");
            }

            finally
            {
                db.Close();
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
