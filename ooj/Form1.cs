using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ooj
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=DESKTOP-NF04CJQ\SQLEXPRESS;Initial Catalog=pipka;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
            this.Font = new System.Drawing.Font("Times New Roman", 9);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT Id, RoleId, Surname, Name, Patronmic 
                                    FROM [User] 
                                    WHERE Login = @log AND Password = @pass";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@log", textBox1.Text);
                    cmd.Parameters.AddWithValue("@pass", textBox2.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int userId = reader.GetInt32(0);
                        int roleId = reader.GetInt32(1);
                        string fio = $"{reader.GetString(2)} {reader.GetString(3)} {reader.GetString(4)}";

                        MessageBox.Show("Авторизация прошла успешно!",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form2 f = new Form2(roleId, fio, userId); // Передаём userId
                        f.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message);
                }
            }
        }
    }
}