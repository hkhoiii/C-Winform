using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PhoneStore.Forms
{
    public class InvoiceForm : System.Windows.Forms.Form
    {
        ComboBox cbPhone = new ComboBox();
        ComboBox cbCustomer = new ComboBox();
        TextBox txtQty = new TextBox();
        Button btnSell = new Button();

        public InvoiceForm()
        {
            this.Width = 400;
            this.Height = 300;

            cbPhone.SetBounds(100, 30, 150, 25);
            cbCustomer.SetBounds(100, 70, 150, 25);
            txtQty.SetBounds(100, 110, 150, 25);

            btnSell.Text = "Thanh toán";
            btnSell.SetBounds(100, 150, 120, 30);
            btnSell.Click += Sell;

            this.Controls.AddRange(new Control[] {
                cbPhone, cbCustomer, txtQty, btnSell
            });

            LoadData();
        }

        // ==============================
        // HÀM LOAD DỮ LIỆU LÊN COMBOBOX
        // ==============================
        void LoadData()
        {
            cbPhone.DataSource =
                DataProvider.Query("SELECT * FROM Phones");
            cbPhone.DisplayMember = "Name";
            cbPhone.ValueMember = "Id";

            cbCustomer.DataSource =
                DataProvider.Query("SELECT * FROM Customers");
            cbCustomer.DisplayMember = "Name";
            cbCustomer.ValueMember = "Id";
        }

        // ==============================
        // HÀM BÁN HÀNG
        // ==============================
        void Sell(object s, EventArgs e)
        {
            if (cbPhone.SelectedItem == null)
            {
                MessageBox.Show("Chưa chọn điện thoại");
                return;
            }

            DataRowView phone = cbPhone.SelectedItem as DataRowView;

            int qty = int.Parse(txtQty.Text);
            int stock = Convert.ToInt32(phone["Quantity"]);
            decimal price = Convert.ToDecimal(phone["Price"]);

            if (qty > stock)
            {
                MessageBox.Show("Không đủ hàng!");
                return;
            }

            decimal total = qty * price;

            // Thêm hóa đơn
            DataProvider.Execute(
                @"INSERT INTO Invoices(PhoneId,CustomerId,Quantity,Total)
                  VALUES(@p,@c,@q,@t)",
                new SqlParameter("@p", phone["Id"]),
                new SqlParameter("@c", cbCustomer.SelectedValue),
                new SqlParameter("@q", qty),
                new SqlParameter("@t", total)
            );

            // Trừ tồn kho
            DataProvider.Execute(
                @"UPDATE Phones
                  SET Quantity = Quantity - @q
                  WHERE Id=@id",
                new SqlParameter("@q", qty),
                new SqlParameter("@id", phone["Id"])
            );

            MessageBox.Show("Thành tiền: " + total);

            LoadData();
        }
    }
}
