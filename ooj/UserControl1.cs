using System;
using System.Windows.Forms;

namespace ooj
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        public void Fill(int id, string status, string address, DateTime date, DateTime delivery)
        {
            lblID.Text = "Артикул заказа: " + id;
            lblStatus.Text = "Статус заказа: " + status;
            lblAdress.Text = "Адрес пункта выдачи: " + address;
            lblDate.Text = "Дата заказа: " + date.ToShortDateString();
            lblDelivery.Text = "Дата доставки:\n" + delivery.ToShortDateString();
        }

        private void UserControl1_Load(object sender, EventArgs e) { }
    }
}