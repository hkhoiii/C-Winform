using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lap04_02
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            dgvKhoa.AllowUserToAddRows = false;

            if (dgvKhoa.ColumnCount == 0)
            {
                dgvKhoa.Columns.Add("MaKhoa", "Mã Khoa");
                dgvKhoa.Columns.Add("TenKhoa", "Tên Khoa");
                dgvKhoa.Columns.Add("TongSoGS", "Tổng số GS");
            }

            txtTongSoGS.Text = "0";
            txtTongSoGS.ReadOnly = true;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaKhoa.Text) || string.IsNullOrWhiteSpace(txtTenKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }
            // Kiểm tra ký tự đặc biệt Mã Khoa (Regex)
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtMaKhoa.Text, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Mã khoa không hợp lệ.");
                return false;
            }
            // Kiểm tra Tên Khoa (3-100 ký tự, không ký tự đặc biệt)
            if (txtTenKhoa.Text.Length < 3 || txtTenKhoa.Text.Length > 100)
            {
                MessageBox.Show("Tên khoa phải từ 3 đến 100 ký tự.");
                return false;
            }
            // Kiểm tra Tổng số GS (0-15)
            if (int.TryParse(txtTongSoGS.Text, out int gs))
            {
                if (gs < 0 || gs > 15)
                {
                    MessageBox.Show("Tổng số giáo sư không hợp lệ");
                    return false;
                }
            }
            return true;
        }

        private void dgvKhoa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhoa.Rows[e.RowIndex];
                txtMaKhoa.Text = row.Cells[0].Value?.ToString();
                txtTenKhoa.Text = row.Cells[1].Value?.ToString();
                txtTongSoGS.Text = row.Cells[2].Value?.ToString();
            }
        }

        private void UpdateTotalProfessorsDisplay()
        {
            int totalSystemGS = 0;
            foreach (DataGridViewRow row in dgvKhoa.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    totalSystemGS += int.Parse(row.Cells[2].Value.ToString());
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int rowIndex = -1;
            for (int i = 0; i < dgvKhoa.Rows.Count; i++)
            {
                if (dgvKhoa.Rows[i].Cells[0].Value?.ToString() == txtMaKhoa.Text)
                {
                    rowIndex = i;
                    break;
                }
            }

            string soGSValue = txtTongSoGS.Text;

            if (rowIndex == -1)
            {
                dgvKhoa.Rows.Add(txtMaKhoa.Text, txtTenKhoa.Text, soGSValue);
                MessageBox.Show("Thêm mới dữ liệu thành công!");
            }
            else
            {
                dgvKhoa.Rows[rowIndex].Cells[1].Value = txtTenKhoa.Text;
                dgvKhoa.Rows[rowIndex].Cells[2].Value = soGSValue;
                MessageBox.Show("Cập nhật dữ liệu thành công!");
            }

            dgvKhoa.Sort(dgvKhoa.Columns[2], ListSortDirection.Ascending);

            UpdateTotalProfessorsDisplay();
            ResetForm();
        }

        private void ResetForm()
        {
            txtMaKhoa.Clear();
            txtTenKhoa.Clear();
            txtTongSoGS.Text = "0";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int rowIndex = -1;
            foreach (DataGridViewRow row in dgvKhoa.Rows)
            {
                if (row.Cells[0].Value?.ToString() == txtMaKhoa.Text)
                {
                    rowIndex = row.Index;
                    break;
                }
            }

            if (rowIndex != -1)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dgvKhoa.Rows.RemoveAt(rowIndex);
                    MessageBox.Show("Xóa khoa thành công!");

                    if (dgvKhoa.Rows.Count > 0)
                        dgvKhoa.Sort(dgvKhoa.Columns[2], ListSortDirection.Ascending);

                    UpdateTotalProfessorsDisplay();
                    ResetForm();
                }
            }
            else
            {
                MessageBox.Show("Mã khoa không tồn tại trong hệ thống");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?",
        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
