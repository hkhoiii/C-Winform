using System.Data.SqlClient;
using System.Windows.Forms;

namespace PhoneStore.Forms
{
    public class CustomerForm : System.Windows.Forms.Form
    {
        TextBox txtId = new TextBox();
        TextBox txtName = new TextBox();
        TextBox txtPhone = new TextBox();

        Button btnAdd = new Button();
        DataGridView grid = new DataGridView();

        public CustomerForm()
        {
            this.Width = 600;
            this.Height = 400;

            txtId.SetBounds(100, 20, 150, 25);
            txtName.SetBounds(100, 60, 150, 25);
            txtPhone.SetBounds(100, 100, 150, 25);

            btnAdd.Text = "Thêm";
            btnAdd.SetBounds(100, 140, 100, 30);
            btnAdd.Click += AddCustomer;

            grid.SetBounds(280, 20, 280, 300);

            this.Controls.AddRange(new Control[] {
                txtId, txtName, txtPhone,
                btnAdd, grid
            });

            LoadData();
        }

        void LoadData()
        {
            grid.DataSource =
                DataProvider.Query("SELECT * FROM Customers");
        }

        void AddCustomer(object s, System.EventArgs e)
        {
            string sql = @"INSERT INTO Customers VALUES
                (@id,@name,@phone)";

            DataProvider.Execute(sql,
                new SqlParameter("@id", txtId.Text),
                new SqlParameter("@name", txtName.Text),
                new SqlParameter("@phone", txtPhone.Text)
            );

            LoadData();
        }
    }
}
