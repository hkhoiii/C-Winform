using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace PhoneStore.Forms
{
    public class MainForm : System.Windows.Forms.Form
    {
        Button btnPhone = new Button();

        public MainForm()
        {
            Text = "Trang chính";

            btnPhone.Text = "Quản lý điện thoại";
            btnPhone.SetBounds(20, 20, 200, 40);

            btnPhone.Click += (s, e) =>
            {
                new PhoneForm().ShowDialog();
            };

            Controls.Add(btnPhone);
        }
    }
}
