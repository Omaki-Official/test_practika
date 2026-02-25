using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace ooj
{
    public partial class Producties : UserControl
    {
        public Producties()
        {
            InitializeComponent();
            this.Font = new Font("Times New Roman", 9);
            // Убираем подписку на Load, если она не нужна
            // this.Load += Producties_Load_2; // удалено
        }

        public void FillData(string title, string desc, string prod, string prov,
            decimal price, int discount, string unit, int stock, string photo)
        {
            lblTitle.Text = title;
            lblDesc.Text = desc;
            lblProducer.Text = "Производитель: " + prod;
            lblProvider.Text = "Поставщик: " + prov;
            lblUnit.Text = "Ед. измерения: " + unit;
            lblStock.Text = "На складе: " + stock;
            lblDiscount.Text = discount > 0 ? $"{discount}%" : "";
            lblDiscount.Visible = discount > 0;

            // Логика цены
            if (discount > 0)
            {
                decimal newPrice = price * (1 - (decimal)discount / 100);
                lblPrice.Text = $"Цена: {newPrice:N2} руб.";
                lblOldPrice.Text = price.ToString("N2") + " руб.";
                lblOldPrice.Visible = true;
                lblOldPrice.Font = new Font("Times New Roman", 9, FontStyle.Strikeout);
                lblOldPrice.ForeColor = Color.Gray;
            }
            else
            {
                lblPrice.Text = $"Цена: {price:N2} руб.";
                lblOldPrice.Visible = false;
            }

            // Загрузка фото
            LoadImage(photo);

            // Цвет фона по ТЗ
            if (stock == 0)
                this.BackColor = Color.LightBlue;
            else if (discount > 15)
                this.BackColor = ColorTranslator.FromHtml("#2E8B57");
            else
                this.BackColor = Color.White;
        }

        private void LoadImage(string photo)
        {
            try
            {
                if (!string.IsNullOrEmpty(photo))
                {
                    string imageFolder = Path.Combine(Application.StartupPath, "Images", "Products");
                    string photoPath = Path.Combine(imageFolder, photo.Trim());
                    if (!File.Exists(photoPath))
                        photoPath = Path.Combine(Application.StartupPath, photo.Trim());

                    if (File.Exists(photoPath))
                    {
                        using (var fs = new FileStream(photoPath, FileMode.Open, FileAccess.Read))
                            pbPhoto.Image = Image.FromStream(fs);
                        return;
                    }
                }
                LoadDefaultImage();
            }
            catch
            {
                LoadDefaultImage();
            }
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void LoadDefaultImage()
        {
            string defaultImage = Path.Combine(Application.StartupPath, "Images", "no-image.png");
            if (File.Exists(defaultImage))
            {
                using (var fs = new FileStream(defaultImage, FileMode.Open, FileAccess.Read))
                    pbPhoto.Image = Image.FromStream(fs);
            }
            else
            {
                // Создаём простую заглушку
                Bitmap bmp = new Bitmap(150, 150);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                    g.DrawString("Нет фото", new Font("Times New Roman", 12), Brushes.Black, new PointF(25, 65));
                }
                pbPhoto.Image = bmp;
            }
        }
    }
}