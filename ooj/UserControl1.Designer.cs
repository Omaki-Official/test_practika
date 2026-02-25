namespace ooj
{
    partial class UserControl1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblID = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblAdress = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.lblID.Location = new System.Drawing.Point(10, 10);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(90, 15);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "Артикул заказа:";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.lblStatus.Location = new System.Drawing.Point(10, 30);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(87, 15);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Статус заказа:";

            this.lblAdress.AutoSize = true;
            this.lblAdress.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.lblAdress.Location = new System.Drawing.Point(200, 10);
            this.lblAdress.Name = "lblAdress";
            this.lblAdress.Size = new System.Drawing.Size(128, 15);
            this.lblAdress.TabIndex = 2;
            this.lblAdress.Text = "Адрес пункта выдачи:";

            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.lblDate.Location = new System.Drawing.Point(200, 30);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(74, 15);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Дата заказа:";

            this.lblDelivery.AutoSize = true;
            this.lblDelivery.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.lblDelivery.Location = new System.Drawing.Point(400, 10);
            this.lblDelivery.Name = "lblDelivery";
            this.lblDelivery.Size = new System.Drawing.Size(95, 15);
            this.lblDelivery.TabIndex = 4;
            this.lblDelivery.Text = "Дата доставки:";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblDelivery);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblAdress);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblID);
            this.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(550, 55);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblAdress;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblDelivery;
    }
}