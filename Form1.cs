using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace BaiTapWinCode
{
    public partial class Form1 : Form
    {
        List<NhanVien> listNV = new List<NhanVien>();
        decimal luong;
        decimal kiemtraepkieu() //ép kiểu là thao tác bắt buộc với các dữ liệu cần tính toán, vì các hộp text nhận giá trị chuỗi nên ta pk thực hiện ép khi lưu;
        {
            try  // decimal soluong = convert.ToDecimal(luongtxt); 
            //mô tả công thức chung là <kdl> [tên biến nhận lưu giá trị ép] = Convert.To<kdl(thuộc ngôn ngữ .Net)>.([tên biến cần ép])
            // C# -> .Net;vd: float -> Single; decimal->Decimal; byte ->Byte; short ->Int16; int -> Int32; double ->Double; char->Char; bool->Boolean;
            
            {   
                decimal soLuong = Convert.ToDecimal(luongtxt.Text.Trim()); // thử ép kiểu lương từ string thành deimal;
                if (soLuong < 0)// check phạm vi thỏa mãn;
                {
                    MessageBox.Show("Lương không được nhỏ hơn 0!");
                    luongtxt.Focus();
                    return -1;
                }
                return soLuong;
            }
            catch   // đưa ra thông báo nếu ép thất bại!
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
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);// chức năng hỏi xác nhận trc khi thực hiện lưu;
            if (result == DialogResult.Yes)
            {
                NhanVien nv = new NhanVien(); //tạo 1 đường dẫn mới;
                nv.MaNV = maNV;
                nv.TenNV = tenNV;
                nv.DiaChi = diaChi;   //gán các giá trị của các biến lưu giá trị nhập vào thông tin Nhân viên, đồng thời cập nhật thêm danh sách;
                nv.SDT = sdt;
                nv.ChucVu = chucVu;   // đường đi dữ liệu là user nhập thông tin vd manv vào TextBox -lưu-> maNV -xác nhận->-Yes-> -lưu->nv.manv;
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
            //đây là dk kiểm tra tính đầy dủ dữ liệu trc khi xác nhận sửa thông tin; 
            //tránh trg hợp lúc thêm mới thì ko thể thiếu 1 số thông tin; nhưng khi sửa lại lại có thể khiến 1 số thông tin cập nhật thành trống;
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
            if (dgvNhanVien.CurrentRow == null) //A
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa!"); //A và B là công thức chung để bn click vào 1 nv bất kì để thực hiện xóa thay vì nhập thủ công mã nv;
                // yêu cầu, lĩnh hội đc cái dgvNhanVien_CellClick ở dưới;
                // nếu không đoạn code này sẽ bị tê liệt!
                return;
            }
            NhanVien nv = dgvNhanVien.CurrentRow.DataBoundItem as NhanVien; // B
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
             bool laSo = Decimal.TryParse(tuKhoa, out luongTim); //cái này tôi chịu=))
            List<NhanVien> ketQua = new List<NhanVien>();// vì thứ ta cần show là nv mà ta tìm đc nên ta pk đưa nó vào 1 danh sách chuyên hiện kết quả tìm kiếm thay vì là danh sách tổng
            
            foreach (NhanVien nv in listNV) 
            {
               // tuKhoa, với  lệnh đk nv.manv.ToLower().Contains(tuKhoa)
               // miễn là trong mã nv tồn tại  kí tự  mà ta tìm thì nó sẽ show ra cho ae-))!
               // đoạn cuối (laso&&nv.luong.Equas(luongTim); đây là đk so sánh giá trị nhập vào với các giá trị có trong ds (để tách biệt đẳng cấp giữa đứa có 1 triệu và đứa có 1 ngàn-)))
                if (nv.MaNV.ToLower().Contains(tuKhoa) || nv.TenNV.ToLower().Contains(tuKhoa) || nv.DiaChi.ToLower().Contains(tuKhoa) || nv.SDT.ToLower().Contains(tuKhoa) || nv.ChucVu.ToLower().Contains(tuKhoa) || (laSo && nv.Luong.Equals(luongTim)))
                {
                
                    ketQua.Add(nv);
                }
            }
            if (ketQua.Count == 0) //đếm trong ds kết quả; nếu ko có thg nào phù hợp với thông tin mik tìm thì báo ko thấy;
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

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e) //cửa ải đặc biệt giúp ta mở giới hạn số điểm bài thi mà ta đạt đc!
        //lưu ý; tại phần designer; tại bảng GridView, nơi chứa bảng dsnv, ta bấm vô biểu tượng sấm sét; tìm CellClick và chọn cái hàm này -))
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            NhanVien nv = dgvNhanVien.Rows[e.RowIndex].DataBoundItem as NhanVien; // đoạn này bắt chước giảng viên;
            if (nv != null)
            {
                matxt.Text = nv.MaNV;
                tentxt.Text = nv.TenNV;
                diachitxt.Text = nv.DiaChi; // đoạn này có thể hiểu sơ sơ là lấy cái thông tin mà mình chọn vào; đưa ra hết lên textbox
                sdtxt.Text = nv.SDT;
                chucvutxt.Text = nv.ChucVu;
                luongtxt.Text = nv.Luong.ToString(); // giá trị cần chuyển thành chuỗi, mới có thể đưa lên textbox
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
