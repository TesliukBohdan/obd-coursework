using System;
using System.Data.SqlClient;
using System.Drawing; 
using System.IO;
using System.Windows.Forms;

namespace TechAccountingApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyModernStyle(); 
        }

        
        private void ApplyModernStyle()
        {
            
            this.BackColor = Color.White; 
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen; 
            this.MaximizeBox = false;


            foreach (Control ctrl in this.Controls)
            {

                if (ctrl is TextBox txt)
                {
                    txt.Font = new Font("Segoe UI", 12F); 
                    txt.BorderStyle = BorderStyle.FixedSingle;


                    if (txt.Name.ToLower().Contains("pass"))
                    {
                        txt.UseSystemPasswordChar = true;
                    }
                }


                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Color.FromArgb(0, 120, 215); 
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.Height = 45; 
                }


                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(64, 64, 64); 
                    lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string filePath = Path.Combine(Application.StartupPath, "DBConnectionString");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл конфігурації DBConnectionString не знайдено!", "Помилка файлу");
                return;
            }

            try
            {

                string baseConnectionString = File.ReadAllText(filePath).Trim();


                string user = txtLogin.Text.Trim();
                string pass = txtPassword.Text.Trim();
                string finalConnectionString = $"{baseConnectionString}User Id={user};Password={pass};";


                using (SqlConnection connection = new SqlConnection(finalConnectionString))
                {
                    connection.Open();


                    string role = "User"; 

                    if (user.Equals("AdminLogin", StringComparison.OrdinalIgnoreCase) || user.ToLower() == "sa")
                    {
                        role = "Admin";
                    }
                    else if (user.Equals("ManagerLogin", StringComparison.OrdinalIgnoreCase))
                    {
                        role = "Manager";
                    }

        
                    MainForm main = new MainForm(finalConnectionString, role);
                    main.Show();

   
                    this.Hide();

      
                    main.FormClosed += (s, args) => Application.Exit();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка підключення до БД: \n" + ex.Message, "Вхід не вдалося", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Загальна помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}