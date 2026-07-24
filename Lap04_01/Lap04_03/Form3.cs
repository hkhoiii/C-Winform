using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lap04_03
{
    public partial class Form3 : Form
    {
        private List<SinhVien> listSinhVien = new List<SinhVien>();
        public Form3()
        {
            InitializeComponent();
        }

        public class SinhVien
        {
            public string MaSoSV { get; set; }
            public string HoTen { get; set; }
            public string TenKhoa { get; set; }
            public double DiemTB { get; set; }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            txtCount.ReadOnly = true;
            txtCount.Text = "0";

            cmbKhoa.Items.Clear();
            cmbKhoa.Items.Add("Công Nghệ Thông Tin"); 
            cmbKhoa.Items.Add("Ngôn Ngữ Anh");
            cmbKhoa.Items.Add("Quản trị kinh doanh");

            if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa.SelectedIndex = 0;
            }

            LoadDataGrid(listSinhVien);
        }

        private void LoadDataGrid(List<SinhVien> list)
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = list;
            txtCount.Text = list.Count.ToString(); // Cập nhật số lượng hiển thị
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim().ToLower();
            string hoTen = txtHoTen.Text.Trim().ToLower();
            string khoa = cmbKhoa.Text;

            var ketQua = listSinhVien.Where(sv =>
                (string.IsNullOrEmpty(maSV) || sv.MaSoSV.ToLower().Contains(maSV)) &&
                (string.IsNullOrEmpty(hoTen) || sv.HoTen.ToLower().Contains(hoTen)) &&
                (string.IsNullOrEmpty(khoa) || sv.TenKhoa == khoa)
            ).ToList();

            LoadDataGrid(ketQua);

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy kết quả nào thỏa mãn tiêu chí!", "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtMaSV.Clear(); 
            txtHoTen.Clear(); 

            cmbKhoa.SelectedIndex = 0;

            LoadDataGrid(listSinhVien);
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?",
        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
