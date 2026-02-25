using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ooj
{
    public partial class Form5 : Form
    {
        string podkl = @"Data Source=DESKTOP-NF04CJQ\SQLEXPRESS;Initial Catalog=pipka;Integrated Security=True;TrustServerCertificate=True";
        int? _id;          // id заказа (null для нового)
        int _userId;       // id текущего пользователя

        // Конструктор для нового заказа
        public Form5(int userId) : this(null, userId)
        {
        }

        // Основной конструктор
        public Form5(int? orderId, int userId)
        {
            InitializeComponent();
            _id = orderId;
            _userId = userId;

            LoadLists();

            if (_id != null)
            {
                this.Text = "Редактирование заказа";
                LoadOrderData();
                btnDelete.Visible = true;
            }
            else
            {
                this.Text = "Добавление заказа";
                btnDelete.Visible = false;
            }
        }

        void LoadLists()
        {
            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da1 = new SqlDataAdapter("SELECT Id, Name FROM Status", conn);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cmbStatus.DataSource = dt1;
                    cmbStatus.DisplayMember = "Name";
                    cmbStatus.ValueMember = "Id";

                    SqlDataAdapter da2 = new SqlDataAdapter("SELECT Id, City + ', ' + Street as Addr FROM PickUpPoint", conn);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    cmbPoint.DataSource = dt2;
                    cmbPoint.DisplayMember = "Addr";
                    cmbPoint.ValueMember = "Id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки списков: " + ex.Message);
                }
            }
        }

        void LoadOrderData()
        {
            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM [Order] WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", _id);
                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        cmbStatus.SelectedValue = r["StatusId"];
                        cmbPoint.SelectedValue = r["PickUpPointId"];
                        dtpOrder.Value = Convert.ToDateTime(r["CreationDate"]);
                        dtpDelivery.Value = Convert.ToDateTime(r["DeliveryDate"]);
                        // receiptcode не редактируется
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных заказа: " + ex.Message);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();

                    if (_id == null) // новый заказ
                    {
                        int newId = GetNextOrderId(conn);
                        int newReceiptCode = GetNextReceiptCode(conn);
                        string sql = @"
                            INSERT INTO [Order] 
                            (Id, CreationDate, DeliveryDate, PickUpPointId, StatusId, UserId, receiptcode)
                            VALUES (@id, @d1, @d2, @p, @s, @uid, @rc)";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", newId);
                        cmd.Parameters.AddWithValue("@d1", dtpOrder.Value);
                        cmd.Parameters.AddWithValue("@d2", dtpDelivery.Value);
                        cmd.Parameters.AddWithValue("@p", cmbPoint.SelectedValue);
                        cmd.Parameters.AddWithValue("@s", cmbStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@uid", _userId);
                        cmd.Parameters.AddWithValue("@rc", newReceiptCode);
                        cmd.ExecuteNonQuery();
                    }
                    else // редактирование
                    {
                        string sql = @"
                            UPDATE [Order] 
                            SET CreationDate = @d1, DeliveryDate = @d2, PickUpPointId = @p, StatusId = @s
                            WHERE Id = @id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", _id);
                        cmd.Parameters.AddWithValue("@d1", dtpOrder.Value);
                        cmd.Parameters.AddWithValue("@d2", dtpDelivery.Value);
                        cmd.Parameters.AddWithValue("@p", cmbPoint.SelectedValue);
                        cmd.Parameters.AddWithValue("@s", cmbStatus.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Данные сохранены!", "Успех");
                    this.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }

        private int GetNextOrderId(SqlConnection connection)
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Id), 0) + 1 FROM [Order]", connection);
            return (int)cmd.ExecuteScalar();
        }

        private int GetNextReceiptCode(SqlConnection connection)
        {
            // Если в таблице нет записей, начинаем с 2000 (или другого базового числа)
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(receiptcode), 2000) + 1 FROM [Order]", connection);
            return (int)cmd.ExecuteScalar();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить заказ?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(podkl))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM [Order] WHERE Id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", _id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Заказ удалён!", "Успех");
                        this.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gbOrderInfo_Enter(object sender, EventArgs e)
        {

        }
    }
}