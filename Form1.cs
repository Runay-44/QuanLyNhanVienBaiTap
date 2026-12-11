using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace BaiTapWinCode
{
    public partial class Form1 : Form
    {
        List<NhanVien> listNV = new List<NhanVien>();
        decimal luong;
        decimal kiemtraepkieu()
        {
            try
            {
                decimal soLuong = Convert.ToDecimal(luongtxt.Text.Trim());
                if (soLuong < 0)
                {
                    MessageBox.Show("Lương không được nhỏ hơn 0!");
                    luongtxt.Focus();
                    return -1;
                }
                return soLuong;
            }
            catch
            {
                MessageBox.Show("Nhập sai định dạng!");
                luongtxt.Focus();
                return -1;
            }
        }
        bool kiemtratrung(string maNV1)
        {
            foreach (NhanVien nv in listNV)
            {
                if (nv.MaNV.Trim().ToLower() == maNV1.Trim().ToLower())
                {
                    return true;
                }
            }
            return false;
        }

        public Form1()
        {
            InitializeComponent();
        }
        private void lammoi()
        {
            matxt.Clear();
            tentxt.Clear();
            diachitxt.Clear();
            sdtxt.Clear();
            chucvutxt.Clear();
            luongtxt.Clear();
            hienthidanhsach();
            matxt.Focus();
        }
        private void hienthidanhsach()
        {
            dgvNhanVien.DataSource = null;
            dgvNhanVien.DataSource = listNV;
        }
        private void themNV()
        {

            string maNV = matxt.Text.Trim();
            string tenNV = tentxt.Text.Trim();
            string diaChi = diachitxt.Text.Trim();
            string sdt = sdtxt.Text.Trim();
            string chucVu = chucvutxt.Text.Trim();

            if (maNV == "" || tenNV == "" || diaChi == "" || sdt == "" || chucVu == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            luong = kiemtraepkieu();
            if (luong == -1)
            {
                return;
            }
            if (kiemtratrung(maNV) == true)
            {
                MessageBox.Show("Mã nhân viên đã tồn tại!");
                matxt.Focus();
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có muốn thêm nhân viên không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                NhanVien nv = new NhanVien();
                nv.MaNV = maNV;
                nv.TenNV = tenNV;
                nv.DiaChi = diaChi;
                nv.SDT = sdt;
                nv.ChucVu = chucVu;
                nv.Luong = luong;
                listNV.Add(nv);
                MessageBox.Show("Thêm nhân viên thành công!");
                hienthidanhsach();
                lammoi();
            }
        }
        private void suaNV()
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để sửa!");
                return;
            }
            NhanVien nv = dgvNhanVien.CurrentRow.DataBoundItem as NhanVien;
            if (nv == null) return;
            if (tentxt.Text.Trim()==""||diachitxt.Text.Trim()==""||sdtxt.Text.Trim()==""||luongtxt.Text.Trim()==""||chucvutxt.Text.Trim()=="")
            {
                MessageBox.Show("Vui  lòng không để trống thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            luong = kiemtraepkieu();
            if (luong == -1)
            {
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có muốn sửa nhân viên không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                nv.TenNV = tentxt.Text.Trim();
                nv.DiaChi = diachitxt.Text.Trim();
                nv.SDT = sdtxt.Text.Trim();
                nv.ChucVu = chucvutxt.Text.Trim();
                nv.Luong = luong;
                dgvNhanVien.Refresh();
                MessageBox.Show("Sửa nhân viên thành công!");
                hienthidanhsach();
                lammoi();
            }
        }
        private void xoaNV()
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa!");
                return;
            }
            NhanVien nv = dgvNhanVien.CurrentRow.DataBoundItem as NhanVien;
            if (nv == null) return;
            DialogResult result = MessageBox.Show("Bạn có muốn xóa nhân viên không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                listNV.Remove(nv);
                MessageBox.Show("Xóa nhân viên thành công!");
                hienthidanhsach();
                lammoi();
            }
        }
        private void timNV()
        {
            string tuKhoa = timtxt.Text.Trim().ToLower();
            if (tuKhoa == "")
            {
                hienthidanhsach();
                return;
            }
             Decimal luongTim;
             bool laSo = Decimal.TryParse(tuKhoa, out luongTim);
            List<NhanVien> ketQua = new List<NhanVien>();
            foreach (NhanVien nv in listNV)
            {
                if (nv.MaNV.ToLower().Contains(tuKhoa) || nv.TenNV.ToLower().Contains(tuKhoa) || nv.DiaChi.ToLower().Contains(tuKhoa) || nv.SDT.ToLower().Contains(tuKhoa) || nv.ChucVu.ToLower().Contains(tuKhoa) || (laSo && nv.Luong.Equals(luongTim)))
                {
                    ketQua.Add(nv);
                }
            }
            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sinh viên phù hợp với: " + timtxt.Text.Trim(), "Thông báo");
                hienthidanhsach();
            }
            else
            {
                dgvNhanVien.DataSource = null;
                dgvNhanVien.DataSource = ketQua;
            }
        }
        private void thembtn_Click(object sender, EventArgs e)
        {
            themNV();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            hienthidanhsach();
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            NhanVien nv = dgvNhanVien.Rows[e.RowIndex].DataBoundItem as NhanVien;
            if (nv != null)
            {
                matxt.Text = nv.MaNV;
                tentxt.Text = nv.TenNV;
                diachitxt.Text = nv.DiaChi;
                sdtxt.Text = nv.SDT;
                chucvutxt.Text = nv.ChucVu;
                luongtxt.Text = nv.Luong.ToString();
            }
        }

        private void suabtn_Click(object sender, EventArgs e)
        {
            suaNV();
        }

        private void lmmoibtn_Click(object sender, EventArgs e)
        {
            lammoi();
        }

        private void xoabtn_Click(object sender, EventArgs e)
        {
            xoaNV();
        }

        private void timkiem_Click(object sender, EventArgs e)
        {
            timNV();
        }

        private void thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
