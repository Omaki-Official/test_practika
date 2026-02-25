using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ooj
{
    public partial class Form3 : Form
    {
        string cn = @"Data Source=DESKTOP-NF04CJQ\SQLEXPRESS;Initial Catalog=pipka;Integrated Security=True;TrustServerCertificate=True";
        int? _id;
        string _img = ""; // полный путь к выбранному файлу

        public Form3(int? id)
        {
            InitializeComponent();
            _id = id;

            LoadUnits();
            LoadProviders();
            LoadProducers();
            LoadCategories();

            if (_id != null)
            {
                this.Text = "Редактирование товара";
                LoadProductData();
                btnDelete.Visible = true;
            }
            else
            {
                this.Text = "Добавление товара";
                btnDelete.Visible = false;
            }
        }

        private void LoadUnits()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Name FROM Unit", c);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbUnit.DataSource = dt;
                cmbUnit.DisplayMember = "Name";
                cmbUnit.ValueMember = "Id";
                cmbUnit.SelectedIndex = -1;
            }
        }

        private void LoadProviders()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Name FROM Provider", c);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbProvider.DataSource = dt;
                cmbProvider.DisplayMember = "Name";
                cmbProvider.ValueMember = "Id";
                cmbProvider.SelectedIndex = -1;
            }
        }

        private void LoadProducers()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Name FROM Producer", c);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbProducer.DataSource = dt;
                cmbProducer.DisplayMember = "Name";
                cmbProducer.ValueMember = "Id";
                cmbProducer.SelectedIndex = -1;
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Name FROM Category", c);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
                cmbCategory.SelectedIndex = -1;
            }
        }

        private void LoadProductData()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Product WHERE Id = @id", c);
                cmd.Parameters.AddWithValue("@id", _id);
                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtArticle.Text = r["article"].ToString();
                    txtTitle.Text = r["name"].ToString();
                    txtPrice.Text = r["price"].ToString();
                    txtStock.Text = r["amountinstock"].ToString();
                    txtDescription.Text = r["description"].ToString();
                    txtDiscount.Text = r["discount"].ToString();

                    if (r["unitid"] != DBNull.Value)
                        cmbUnit.SelectedValue = r["unitid"];
                    if (r["providerid"] != DBNull.Value)
                        cmbProvider.SelectedValue = r["providerid"];
                    if (r["producerid"] != DBNull.Value)
                        cmbProducer.SelectedValue = r["producerid"];
                    if (r["categoryid"] != DBNull.Value)
                        cmbCategory.SelectedValue = r["categoryid"];

                    _img = r["photo"]?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(_img))
                    {
                        string fullPath = Path.Combine(Application.StartupPath, _img);
                        if (File.Exists(fullPath))
                        {
                            // Загружаем изображение через FileStream, чтобы не блокировать файл
                            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                            {
                                pbPhoto.Image = Image.FromStream(fs);
                            }
                        }
                    }
                }
            }
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Images|*.png;*.jpg;*.jpeg;*.gif;*.bmp",
                Title = "Выберите изображение товара"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _img = ofd.FileName;
                // Загружаем через FileStream, чтобы не блокировать файл
                using (var fs = new FileStream(_img, FileMode.Open, FileAccess.Read))
                {
                    pbPhoto.Image = Image.FromStream(fs);
                }
            }
        }

        private int GetNextProductId(SqlConnection connection)
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Id), 0) + 1 FROM Product", connection);
            return (int)cmd.ExecuteScalar();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtArticle.Text))
                {
                    MessageBox.Show("Введите артикул товара!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Введите наименование товара!");
                    return;
                }
                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Введите корректную цену (неотрицательное число)!");
                    return;
                }
                if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
                {
                    MessageBox.Show("Введите корректное количество на складе (целое неотрицательное число)!");
                    return;
                }
                if (cmbUnit.SelectedValue == null)
                {
                    MessageBox.Show("Выберите единицу измерения!");
                    return;
                }
                if (cmbProvider.SelectedValue == null)
                {
                    MessageBox.Show("Выберите поставщика!");
                    return;
                }
                if (cmbProducer.SelectedValue == null)
                {
                    MessageBox.Show("Выберите производителя!");
                    return;
                }
                if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Выберите категорию!");
                    return;
                }

                using (SqlConnection c = new SqlConnection(cn))
                {
                    c.Open();

                    // Обработка фото
                    string savedPhotoPath = "";
                    if (!string.IsNullOrEmpty(_img) && File.Exists(_img))
                    {
                        string targetFolder = Path.Combine(Application.StartupPath, "Res");
                        if (!Directory.Exists(targetFolder))
                            Directory.CreateDirectory(targetFolder);

                        string fileName = Path.GetFileName(_img);
                        string targetPath = Path.Combine(targetFolder, fileName);

                        // Важно: перед копирование освобождаем изображение из pbPhoto
                        if (pbPhoto.Image != null)
                        {
                            pbPhoto.Image.Dispose();
                            pbPhoto.Image = null;
                        }

                        // Копируем файл
                        File.Copy(_img, targetPath, true);
                        savedPhotoPath = Path.Combine("Res", fileName);
                    }

                    if (_id == null) // новый товар
                    {
                        int newId = GetNextProductId(c);
                        string sql = @"
                            INSERT INTO Product 
                            (Id, article, name, price, amountinstock, description, discount, 
                             unitid, providerid, producerid, categoryid, photo)
                            VALUES 
                            (@id, @art, @name, @price, @stock, @desc, @disc, 
                             @unit, @prov, @prod, @cat, @photo)";

                        SqlCommand cmd = new SqlCommand(sql, c);
                        cmd.Parameters.AddWithValue("@id", newId);
                        cmd.Parameters.AddWithValue("@art", txtArticle.Text);
                        cmd.Parameters.AddWithValue("@name", txtTitle.Text);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                        cmd.Parameters.AddWithValue("@disc", string.IsNullOrEmpty(txtDiscount.Text) ? 0 : int.Parse(txtDiscount.Text));
                        cmd.Parameters.AddWithValue("@unit", cmbUnit.SelectedValue);
                        cmd.Parameters.AddWithValue("@prov", cmbProvider.SelectedValue);
                        cmd.Parameters.AddWithValue("@prod", cmbProducer.SelectedValue);
                        cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(savedPhotoPath) ? DBNull.Value : (object)savedPhotoPath);

                        cmd.ExecuteNonQuery();
                    }
                    else // обновление
                    {
                        string sql = @"
                            UPDATE Product SET
                                article = @art,
                                name = @name,
                                price = @price,
                                amountinstock = @stock,
                                description = @desc,
                                discount = @disc,
                                unitid = @unit,
                                providerid = @prov,
                                producerid = @prod,
                                categoryid = @cat,
                                photo = @photo
                            WHERE Id = @id";

                        SqlCommand cmd = new SqlCommand(sql, c);
                        cmd.Parameters.AddWithValue("@id", _id);
                        cmd.Parameters.AddWithValue("@art", txtArticle.Text);
                        cmd.Parameters.AddWithValue("@name", txtTitle.Text);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                        cmd.Parameters.AddWithValue("@disc", string.IsNullOrEmpty(txtDiscount.Text) ? 0 : int.Parse(txtDiscount.Text));
                        cmd.Parameters.AddWithValue("@unit", cmbUnit.SelectedValue);
                        cmd.Parameters.AddWithValue("@prov", cmbProvider.SelectedValue);
                        cmd.Parameters.AddWithValue("@prod", cmbProducer.SelectedValue);
                        cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(savedPhotoPath) ? DBNull.Value : (object)savedPhotoPath);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Данные успешно сохранены!", "Успех");
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_id == null) return;
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection c = new SqlConnection(cn))
                {
                    c.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE Id = @id", c);
                    cmd.Parameters.AddWithValue("@id", _id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Товар удалён!", "Успех");
                    this.DialogResult = DialogResult.OK;
                }
            }
        }
    }
}