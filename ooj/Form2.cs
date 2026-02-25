using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ooj
{
    public partial class Form2 : Form
    {
        string connString = @"Data Source=DESKTOP-NF04CJQ\SQLEXPRESS;Initial Catalog=pipka;Integrated Security=True;TrustServerCertificate=True";
        private int currentRoleId;
        private int currentUserId;
        private int? selectedProductId = null;

        public Form2(int roleId, string fio, int userId)
        {
            InitializeComponent();
            currentRoleId = roleId;
            currentUserId = userId;
            if (label1 != null) label1.Text = fio;

            // Подписка на события
            txtSearch.TextChanged += (s, e) => LoadProducts();
            cmbSort.SelectedIndexChanged += (s, e) => LoadProducts();
            cmbFilter.SelectedIndexChanged += (s, e) => LoadProducts();

            ApplyPermissions();
            LoadProducts();
        }

        // Настройка видимости элементов в зависимости от роли
        private void ApplyPermissions()
        {
            bool isPrivileged = (currentRoleId == 1 || currentRoleId == 2); // Админ или менеджер
            txtSearch.Visible = isPrivileged;
            cmbSort.Visible = isPrivileged;
            cmbFilter.Visible = isPrivileged;
            btnAdd.Visible = isPrivileged;
            btnEdit.Visible = isPrivileged;
            btnDelete.Visible = isPrivileged;
            btnOrders.Visible = true;      // Заказы видны всем
            btnRefresh.Visible = true;      // Обновление всем
        }

        // Загрузка товаров в flowLayoutPanel1
        public void LoadProducts()
        {
            if (flowLayoutPanel1 == null) return;

            flowLayoutPanel1.Controls.Clear();
            selectedProductId = null;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT p.*, c.Name as CatName, pr.Name as ProName, prov.Name as ProvName
                        FROM Product p
                        LEFT JOIN Category c ON p.CategoryId = c.Id
                        LEFT JOIN Producer pr ON p.ProducerId = pr.Id
                        LEFT JOIN Provider prov ON p.ProviderId = prov.Id
                        WHERE 1=1 ";

                    // Поиск по названию (если включён)
                    if (txtSearch.Visible && !string.IsNullOrWhiteSpace(txtSearch.Text))
                        query += " AND p.Name LIKE @search ";

                    // Фильтр по категории
                    if (cmbFilter.Visible && cmbFilter.SelectedIndex > 0)
                        query += " AND c.Name = @cat ";

                    // Сортировка
                    if (cmbSort.Visible)
                    {
                        if (cmbSort.SelectedIndex == 0)
                            query += " ORDER BY p.Price ASC ";
                        else if (cmbSort.SelectedIndex == 1)
                            query += " ORDER BY p.Price DESC ";
                        else
                            query += " ORDER BY p.Id ";
                    }
                    else
                    {
                        query += " ORDER BY p.Id ";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (query.Contains("@search"))
                        cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                    if (query.Contains("@cat"))
                        cmd.Parameters.AddWithValue("@cat", cmbFilter.SelectedItem.ToString());

                    SqlDataReader r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        try
                        {
                            Producties item = new Producties();
                            int productId = Convert.ToInt32(r["Id"]);
                            item.Tag = productId;

                            // Клик по карточке выделяет товар
                            item.Click += (s, e) => SelectProduct((int)((Control)s).Tag);
                            foreach (Control c in item.Controls)
                                c.Click += (s, e) => SelectProduct((int)((Control)s).Parent.Tag);

                            string category = r["CatName"]?.ToString() ?? "Товар";
                            string name = r["Name"]?.ToString() ?? "";
                            string title = $"{category} | {name}";

                            item.FillData(
                                title,
                                r["Description"]?.ToString() ?? "",
                                r["ProName"]?.ToString() ?? "",
                                r["ProvName"]?.ToString() ?? "",
                                Convert.ToDecimal(r["Price"]),
                                r["Discount"] != DBNull.Value ? Convert.ToInt32(r["Discount"]) : 0,
                                "шт.",
                                Convert.ToInt32(r["AmountInStock"]),
                                r["Photo"]?.ToString() ?? ""
                            );
                            flowLayoutPanel1.Controls.Add(item);
                        }
                        catch (Exception ex)
                        {
                            // Логирование ошибки (можно заменить на вывод в консоль)
                            Console.WriteLine("Ошибка создания карточки: " + ex.Message);
                            continue;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
                }
            }
        }

        // Выделение выбранного товара
        private void SelectProduct(int productId)
        {
            selectedProductId = productId;
            foreach (Producties item in flowLayoutPanel1.Controls)
            {
                if (item.Tag is int id && id == productId)
                    item.BackColor = System.Drawing.Color.LightYellow;
                else
                    item.BackColor = System.Drawing.Color.White;
            }
        }

        // Обработчики кнопок
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form3 addForm = new Form3(null);
            if (addForm.ShowDialog() == DialogResult.OK) LoadProducts();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null)
            {
                MessageBox.Show("Выберите товар для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Form3 editForm = new Form3(selectedProductId);
            if (editForm.ShowDialog() == DialogResult.OK) LoadProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null)
            {
                MessageBox.Show("Выберите товар для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE Id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", selectedProductId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Товар удалён!", "Успех");
                        LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            // Передаём роль и userId (предполагаем, что конструктор Form4 принимает два параметра)
            Form4 ordersForm = new Form4(currentRoleId, currentUserId);
            ordersForm.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadProducts();

        // Пустые обработчики (можно удалить, если не используются)
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void Form2_Load(object sender, EventArgs e) { }
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}