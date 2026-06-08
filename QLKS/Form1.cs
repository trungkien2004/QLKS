using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLKS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        string nguon = @"Data Source=DESKTOP-F7KUH9R\SQLEXPRESS;Initial Catalog=QLKS;Integrated Security=True";
        string lenh;           // Lưu câu lệnh SQL
        SqlConnection ketnoi;  // Đối tượng kết nối database
        SqlCommand thuchien;   // Đối tượng thực thi câu lệnh SQL
        SqlDataReader doc;     // Đối tượng đọc dữ liệu từ SQL
        int i;                 // Biến đếm dòng trong ListView
        int dongia = 0;        // Lưu đơn giá phòng hiện tại

        // Sự kiện khi Form khởi động - Load danh sách mã phòng lên ComboBox
        private void Form1_Load(object sender, EventArgs e)
        {
            ketnoi = new SqlConnection(nguon);
            lenh = @"SELECT        MAPHONG
                       FROM            PHONG";
            thuchien = new SqlCommand(lenh, ketnoi);
            ketnoi.Open();
            doc = thuchien.ExecuteReader();
            comboBoxmaphong.Items.Clear();
            while (doc.Read())
            {
                comboBoxmaphong.Items.Add(doc[0].ToString());
            }
            ketnoi.Close();
        }

        // Nút Tìm kiếm theo mã phòng - lọc khách hàng theo phòng được chọn
        private void buttontkmaphong_Click(object sender, EventArgs e)
        {
            ketnoi = new SqlConnection(nguon);
            // lay du lieu khach hang theo maphong
            lenh = @"SELECT        MAKH, HOTEN, SOCMND,NGAYDEN, MAPHONG
                     FROM            KHACHHANG
                     WHERE        (MAPHONG = @MAPHONG)";

            thuchien = new SqlCommand(lenh, ketnoi);
            thuchien.Parameters.Add("@MAPHONG", SqlDbType.VarChar);
            thuchien.Parameters["@MAPHONG"].Value = comboBoxmaphong.Text;
            ketnoi.Open();
            doc = thuchien.ExecuteReader();
            listViewkhtt.Items.Clear();
            i = 0;
            while (doc.Read())
            {
                listViewkhtt.Items.Add(doc[0].ToString());
                listViewkhtt.Items[i].SubItems.Add(doc[1].ToString());
                listViewkhtt.Items[i].SubItems.Add(doc[2].ToString());
                listViewkhtt.Items[i].SubItems.Add(doc[3].ToString().Substring(0, 10));
                listViewkhtt.Items[i].SubItems.Add(doc[4].ToString());
                i++;
            }
            ketnoi.Close();
        }

        // Nút Tìm kiếm theo họ tên - hỗ trợ tìm kiếm
        private void buttontkhoten_Click(object sender, EventArgs e)
        {
            ketnoi = new SqlConnection(nguon);
            // lay du lieu khach hang theo tenkh
            lenh = @"SELECT        MAKH, HOTEN, SOCMND, NGAYDEN, MAPHONG
                    FROM            KHACHHANG
                    WHERE        (HOTEN LIKE @HOTEN)";

            thuchien = new SqlCommand(lenh, ketnoi);
            thuchien.Parameters.Add("@HOTEN", SqlDbType.VarChar);
            thuchien.Parameters["@HOTEN"].Value = "%" + textBoxhoten.Text + "%";
            ketnoi.Open();
            doc = thuchien.ExecuteReader();

            listViewkhtt.Items.Clear();
            i = 0;

            // Hiển thị kết quả tìm kiếm lên ListView
            while (doc.Read())
            {
                listViewkhtt.Items.Add(doc[0].ToString());
                listViewkhtt.Items[i].SubItems.Add(doc[1].ToString());
                listViewkhtt.Items[i].SubItems.Add(doc[2].ToString());
                listViewkhtt.Items[i].SubItems.Add(doc[3].ToString().Substring(0, 10));
                listViewkhtt.Items[i].SubItems.Add(doc[4].ToString());
                i++;
            }
            ketnoi.Close();
        }


        // Nút Tính tiền thanh toán - tính số ngày ở và tổng tiền, cập nhật vào database
        private void buttontthanhtoan_Click(object sender, EventArgs e)
        {

            // chuyen doi du lieu ngay dinh dang dd//mm//yy
            DateTime Ngayden = Convert.ToDateTime(listViewkhtt.SelectedItems[0].SubItems[3].Text);

            //  tinh khoang thoi gian 
            TimeSpan Khoanthoigian = DateTime.Now - Ngayden;
            int Songay = Khoanthoigian.Days;
            labelngay.Text = Songay.ToString();
            int tongtien = dongia * Songay;
            labeltongtientt.Text = tongtien.ToString();

            lenh = @"UPDATE KHACHHANG
                SET  SONGAYLUUTRU = @SONGAYLUUTRU, THANHTIEN = @THANHTIEN
                WHERE  (MAKH = @MAKH)";
            thuchien = new SqlCommand(lenh, ketnoi);
            thuchien.Parameters.Add("@MAKH", SqlDbType.VarChar);
            thuchien.Parameters["@MAKH"].Value = listViewkhtt.SelectedItems[0].SubItems[4].ToString();
            thuchien.Parameters.Add("@SONGAYLUUTRU", SqlDbType.Int);
            thuchien.Parameters["@SONGAYLUUTRU"].Value = Songay;
            thuchien.Parameters.Add("@THANHTIEN", SqlDbType.Int);
            thuchien.Parameters["@THANHTIEN"].Value = tongtien;
            ketnoi.Open();
            thuchien.ExecuteNonQuery();
            ketnoi.Close();



        }
        // Sự kiện khi chọn dòng trên ListView - tự động lấy đơn giá phòng
        private void listViewkhtt_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewkhtt.SelectedItems.Count > 0)
            {
                try
                {
                    labelkhacho.Text = listViewkhtt.SelectedItems[0].SubItems[4].Text;
                    // Lấy đơn giá theo mã phòng
                    ketnoi = new SqlConnection(nguon);
                    lenh = @"SELECT DONGIA 
                     FROM PHONG 
                     WHERE (MAPHONG = @MAPHONG)";

                    thuchien = new SqlCommand(lenh, ketnoi);
                    thuchien.Parameters.Add("@MAPHONG", SqlDbType.VarChar);

                    // Đảm bảo không bị lỗi index vì đã nằm trong khối IF check Count > 0
                    thuchien.Parameters["@MAPHONG"].Value = listViewkhtt.SelectedItems[0].SubItems[4].Text;
                    ketnoi.Open();
                    doc = thuchien.ExecuteReader();

                    while (doc.Read())
                    {
                        dongia = int.Parse(doc[0].ToString());
                    }
                    ketnoi.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lấy thông tin: " + ex.Message);
                }
            }
        }


        // Nút In báo cáo - xuất hóa đơn thanh toán qua Crystal Reports
        private void buttoninbaocao_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã click chọn dòng nào dưới bảng ListView chưa
            if (listViewkhtt.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng click chọn một khách hàng ở danh sách phía dưới trước!", "Thông báo");
                return;
            }

            try
            {
                // Lấy chính xác Mã khách hàng ở cột đầu tiên (Index 0 chính là KH04)
                string maKHChon = listViewkhtt.SelectedItems[0].SubItems[0].Text;

                // Câu lệnh SQL truy vấn lấy dữ liệu gốc của khách hàng chọn
                string queryIn = @"SELECT KH.MAKH, KH.HOTEN, KH.NGAYDEN, KH.MAPHONG, P.DONGIA 
                           FROM KHACHHANG KH 
                           JOIN PHONG P ON KH.MAPHONG = P.MAPHONG 
                           WHERE KH.MAKH = @MAKH";

                SqlCommand cmd = new SqlCommand(queryIn, ketnoi);
                cmd.Parameters.AddWithValue("@MAKH", maKHChon);

                // BƯỚC QUAN TRỌNG 1: Đặt tên bảng là "KH" để khớp với thiết kế .rpt
                DataTable dt = new DataTable("KH");

                // BƯỚC QUAN TRỌNG 2: Để kiểu dữ liệu toàn bộ là string để đồng bộ tuyệt đối với DataSet
                dt.Columns.Add("MAKH", typeof(string));
                dt.Columns.Add("HOTEN", typeof(string));
                dt.Columns.Add("NGAYDEN", typeof(string));
                dt.Columns.Add("MAPHONG", typeof(string));
                dt.Columns.Add("DONGIA", typeof(string));
                dt.Columns.Add("SONGAY", typeof(string));
                dt.Columns.Add("TONGTIEN", typeof(string));

                if (ketnoi.State == ConnectionState.Closed)
                {
                    ketnoi.Open();
                }

                SqlDataReader reader = cmd.ExecuteReader();

               while (reader.Read())
                {
                    DataRow row = dt.NewRow();

                    row["MAKH"] = reader["MAKH"].ToString();
                    row["HOTEN"] = reader["HOTEN"].ToString();

                    // Định dạng chuỗi ngày hiển thị ngắn gọn dd/MM/yyyy lên báo cáo
                    if (reader["NGAYDEN"] != DBNull.Value)
                    {
                        row["NGAYDEN"] = Convert.ToDateTime(reader["NGAYDEN"]).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        row["NGAYDEN"] = "";
                    }

                    row["MAPHONG"] = reader["MAPHONG"].ToString();
                    row["DONGIA"] = reader["DONGIA"].ToString();

                    // Lấy trực tiếp chuỗi chữ đang hiển thị trên các Label tính tiền của bạn
                    row["SONGAY"] = labelngay.Text;
                    // Đọc chữ từ label tiền, chuyển về dạng số rồi ép định dạng số có dấu phẩy phân cách
                        if (decimal.TryParse(labeltongtientt.Text.Trim(), out decimal tienLabel))
                        {
                            row["TONGTIEN"] = tienLabel.ToString("#,##0");
                        }
                        else
                        {
                            row["TONGTIEN"] = labeltongtientt.Text; // Nếu lỗi thì giữ nguyên chữ gốc
                        }
                     dt.Rows.Add(row);
                }

                reader.Close();

                // Nếu bảng dt có dữ liệu dòng thì tiến hành nạp xuất báo cáo
                if (dt.Rows.Count > 0)
                {
                    RptHoaDon report = new RptHoaDon();
                    report.SetDataSource(dt); // Đổ dữ liệu DataTable vào tệp báo cáo

                    FormInhoadon frmIn = new FormInhoadon();

                    // Gọi hàm hiển thị thông qua cầu nối công khai đã tạo ở FormInhoadon
                    frmIn.NapBaoCao(report);

                    frmIn.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin hóa đơn phù hợp cho khách hàng này!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối hiển thị báo cáo: " + ex.Message, "Hệ thống");
            }
            finally
            {
                if (ketnoi.State == ConnectionState.Open)
                {
                    ketnoi.Close();
                }
            }
        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
     "Bạn có chắc muốn thoát không?",
     "Xác nhận thoát",
     MessageBoxButtons.YesNo,
     MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
    }
