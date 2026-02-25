using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ooj
{
    public partial class Form4 : Form
    {
        string podkl = @"Data Source=DESKTOP-NF04CJQ\SQLEXPRESS;Initial Catalog=pipka;Integrated Security=True;TrustServerCertificate=True";
        int _role;
        int _currentUserId;

        public Form4(int role, int userId)
        {
            InitializeComponent();
            _role = role;
            _currentUserId = userId;
            if (_role != 1) btnAdd.Visible = false;
            LoadOrders();
        }

        public void LoadOrders()
        {
            flowLayoutPanel1.Controls.Clear();
            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT o.Id, os.Name as StatusName, 
                                 p.City + ', ' + p.Street as FullAddr, 
                                 o.CreationDate, o.DeliveryDate,
                                 (SELECT COUNT(*) FROM ProductinOrder WHERE OrderId = o.Id) as ItemsCount
                                 FROM [Order] o
                                 JOIN Status os ON o.StatusId = os.Id
                                 JOIN PickUpPoint p ON o.PickUpPointId = p.Id
                                 ORDER BY o.CreationDate DESC";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        UserControl1 card = new UserControl1();
                        card.Fill(
                            (int)r["Id"],
                            r["StatusName"].ToString(),
                            r["FullAddr"].ToString(),
                            (DateTime)r["CreationDate"],
                            (DateTime)r["DeliveryDate"]
                        );
                        card.Tag = r["Id"];

                        if (_role == 1)
                        {
                            card.Click += (s, e) => OpenEdit((int)((Control)s).Tag);
                            foreach (Control c in card.Controls)
                                c.Click += (s, e) => OpenEdit((int)((Control)s).Parent.Tag);
                        }
                        flowLayoutPanel1.Controls.Add(card);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки заказов: " + ex.Message); }
            }
        }

        void OpenEdit(int? orderId)
        {
            Form5 f5 = new Form5(orderId, _currentUserId);
            if (f5.ShowDialog() == DialogResult.OK) LoadOrders();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form5 f5 = new Form5(_currentUserId);
            if (f5.ShowDialog() == DialogResult.OK) LoadOrders();
        }
    }
}