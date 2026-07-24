using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lap04_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e) {}

        private void LoadKhoa()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("FacultyID");
            dt.Columns.Add("FacultyName");

            dt.Rows.Add("CNTT", "Công Nghệ Thông Tin");
            dt.Rows.Add("KT", "Kế Toán");
            dt.Rows.Add("QTKD", "Quản Trị Kinh Doanh");

            cboKhoa.DataSource = dt;
            cboKhoa.DisplayMember = "FacultyName";
            cboKhoa.ValueMember = "FacultyID";

            cboKhoa.SelectedValue = "CNTT"; // khoa mặc định
        }


        private void LoadGrid()
        {
            dgvSinhVien.Columns.Clear();

            dgvSinhVien.Columns.Add("colMSSV", "Mã SV");
            dgvSinhVien.Columns.Add("colHoTen", "Họ tên");
            dgvSinhVien.Columns.Add("colKhoa", "Khoa");
            dgvSinhVien.Columns.Add("colDiemTB", "Điểm TB");

            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
        }

        private bool KiemTraRong()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }
            return true;
        }

        private bool KiemTraMSSV()
        {
            return Regex.IsMatch(txtMSSV.Text, @"^\d{10}$");
        }

        private bool KiemTraDiemTB()
        {
            if (double.TryParse(txtDiemTB.Text, out double diem))
            {
                return diem >= 0 && diem <= 10;
            }
            return false;
        }

        private bool KiemTraHoTen()
        {
            return Regex.IsMatch(txtHoTen.Text,
                @"^[A-Za-zÀ-ỹ\s]{3,100}$");
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                txtMSSV.Text = row.Cells[0].Value.ToString();
                txtHoTen.Text = row.Cells[1].Value.ToString();
                cboKhoa.Text = row.Cells[2].Value.ToString();
                txtDiemTB.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraRong()) return;
            if (!KiemTraMSSV())
            {
                MessageBox.Show("Mã số sinh viên không hợp lệ.");
                return;
            }
            if (!KiemTraHoTen())
            {
                MessageBox.Show("Tên sinh viên không hợp lệ.");
                return;
            }
            if (!KiemTraDiemTB())
            {
                MessageBox.Show("Điểm trung bình sinh viên không hợp lệ");
                return;
            }

            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value.ToString() == txtMSSV.Text)
                {
                    row.Cells[1].Value = txtHoTen.Text;
                    row.Cells[2].Value = cboKhoa.Text;
                    row.Cells[3].Value = txtDiemTB.Text;

                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                    ResetForm();
                    return;
                }
            }

            dgvSinhVien.Rows.Add(
                txtMSSV.Text,
                txtHoTen.Text,
                cboKhoa.Text,
                txtDiemTB.Text);

            MessageBox.Show("Thêm mới dữ liệu thành công!");
            ResetForm();
        }

        private void ResetForm()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            cboKhoa.SelectedValue = "CNTT";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                // Skip the new row (empty row at bottom)
                if (row.IsNewRow) continue;

                // Check if the cell value is not null before calling ToString()
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == txtMSSV.Text)
                {
                    if (MessageBox.Show("Bạn có chắc muốn xóa?",
                        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        dgvSinhVien.Rows.Remove(row);
                        MessageBox.Show("Xóa sinh viên thành công!");
                        ResetForm();
                    }
                    return;
                }
            }

            MessageBox.Show("Mã sinh viên không tồn tại trong hệ thống");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?",
        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGrid();
            LoadKhoa();
        }
    }
}
