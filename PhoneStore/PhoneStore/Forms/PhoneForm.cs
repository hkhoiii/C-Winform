using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PhoneStore.Forms
{
    public class PhoneForm : System.Windows.Forms.Form
    {
        TextBox txtId = new TextBox();
        TextBox txtName = new TextBox();
        TextBox txtBrand = new TextBox();
        TextBox txtPrice = new TextBox();
        TextBox txtQty = new TextBox();

        Button btnAdd = new Button();
        Button btnDel = new Button();

        DataGridView grid = new DataGridView();

        public PhoneForm()
        {
            this.Text = "Quản lý điện thoại";
            this.Width = 800;
            this.Height = 500;

            txtId.SetBounds(120, 20, 150, 25);
            txtName.SetBounds(120, 60, 150, 25);
            txtBrand.SetBounds(120, 100, 150, 25);
            txtPrice.SetBounds(120, 140, 150, 25);
            txtQty.SetBounds(120, 180, 150, 25);

            btnAdd.Text = "Thêm";
            btnAdd.SetBounds(120, 220, 80, 30);
            btnAdd.Click += AddPhone;

            btnDel.Text = "Xóa";
            btnDel.SetBounds(210, 220, 80, 30);
            btnDel.Click += DeletePhone;

            grid.SetBounds(320, 20, 450, 420);

            this.Controls.AddRange(new Control[] {
                txtId, txtName, txtBrand, txtPrice, txtQty,
                btnAdd, btnDel, grid
            });

            LoadData();
        }

        void LoadData()
        {
            grid.DataSource =
                DataProvider.Query("SELECT * FROM Phones");
        }

        void AddPhone(object s, EventArgs e)
        {
            string sql = @"INSERT INTO Phones VALUES
                (@id,@name,@brand,@price,@qty)";

            DataProvider.Execute(sql,
                new SqlParameter("@id", txtId.Text),
                new SqlParameter("@name", txtName.Text),
                new SqlParameter("@brand", txtBrand.Text),
                new SqlParameter("@price", txtPrice.Text),
                new SqlParameter("@qty", txtQty.Text)
            );

            LoadData();
            MessageBox.Show("Đã thêm!");
        }

        void DeletePhone(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            string id = grid.CurrentRow.Cells["Id"].Value.ToString();

            DataProvider.Execute(
                "DELETE FROM Phones WHERE Id=@id",
                new SqlParameter("@id", id)
            );

            LoadData();
        }
    }
}
