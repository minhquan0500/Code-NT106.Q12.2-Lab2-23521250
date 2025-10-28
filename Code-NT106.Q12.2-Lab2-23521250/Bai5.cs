using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Code_NT106.Q12._2_Lab2_23521250
{
    public partial class Bai5 : Form
    {
        public class Phim
        {
            public string TenPhim { get; set; }
            public int TongVe { get; set; }
            public int VeBan { get; set; }
            public double GiaVe { get; set; }
            public string PhongChieu { get; set; }

            public int VeTon => TongVe - VeBan;
            public double TiLeBan => TongVe == 0 ? 0 : (double)VeBan / TongVe * 100;
            public double DoanhThu => VeBan * GiaVe;
        }

        List<Phim> dsPhim = new List<Phim>();

        public Bai5()
        {
            InitializeComponent();
        }

        // =========================================
        // THÊM PHIM VÀ KIỂM TRA RÀNG BUỘC
        // =========================================
        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
                string ten = txtTenPhim.Text.Trim();
                string tongVeStr = txtTongVe.Text.Trim();
                string veBanStr = txtVeBanRa.Text.Trim();
                string giaVeStr = txtGiaVe.Text.Trim();
                string phong = txtPhongChieu.Text.Trim();

                if (string.IsNullOrWhiteSpace(ten) ||
                    string.IsNullOrWhiteSpace(tongVeStr) ||
                    string.IsNullOrWhiteSpace(veBanStr) ||
                    string.IsNullOrWhiteSpace(giaVeStr) ||
                    string.IsNullOrWhiteSpace(phong))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                // Kiểm tra số vé
                if (!int.TryParse(tongVeStr, out int tongVe) || tongVe <= 0)
                {
                    MessageBox.Show("Tổng vé phải là số nguyên dương!");
                    return;
                }

                if (!int.TryParse(veBanStr, out int veBan) || veBan < 0)
                {
                    MessageBox.Show("Số vé bán ra phải là số nguyên không âm!");
                    return;
                }

                if (veBan > tongVe)
                {
                    MessageBox.Show("Số vé bán ra không được lớn hơn tổng số vé!");
                    return;
                }

               
                string pattern = @"^([1-9]\d*)(?:\.000)\s?VNĐ$";
                if (!Regex.IsMatch(giaVeStr, pattern))
                {
                    MessageBox.Show("⚠Giá vé phải có định dạng: X.000 VNĐ (ví dụ: 50.000 VNĐ)");
                    return;
                }

              
                string giaSo = giaVeStr.Replace(".000 VNĐ", "000").Replace(".", "");
                if (!double.TryParse(giaSo, out double giaVe) || giaVe <= 0)
                {
                    MessageBox.Show("Giá vé phải là số dương!");
                    return;
                }

                Phim p = new Phim()
                {
                    TenPhim = ten,
                    TongVe = tongVe,
                    VeBan = veBan,
                    GiaVe = giaVe,
                    PhongChieu = phong
                };

                dsPhim.Add(p);
                dgvPhim.DataSource = null;
                dgvPhim.DataSource = dsPhim;

                MessageBox.Show("Đã thêm phim thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌Lỗi khi thêm phim: {ex.Message}");
            }
        }

       
        private void btn_ghi_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(dsPhim, options);
                File.WriteAllText("input5.txt", json);
                MessageBox.Show("✅ Đã ghi danh sách xuống file input5.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi khi ghi file: {ex.Message}");
            }
        }

        private async void btn_doc_Click(object sender, EventArgs e)
        {
            if (!File.Exists("input5.txt"))
            {
                MessageBox.Show("⚠️ Chưa có file input5.txt. Hãy ghi file trước!");
                return;
            }

            List<Phim> danhSach;
            try
            {
                string json = await File.ReadAllTextAsync("input5.txt");
                danhSach = JsonSerializer.Deserialize<List<Phim>>(json) ?? new List<Phim>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi khi đọc file: {ex.Message}");
                return;
            }

            var sapXep = danhSach.OrderByDescending(p => p.DoanhThu).ToList();

            progressBar1.Minimum = 0;
            progressBar1.Maximum = Math.Max(1, sapXep.Count);
            progressBar1.Value = 0;
            progressBar1.Style = ProgressBarStyle.Continuous;

            using (StreamWriter sw = new StreamWriter("output5.txt"))
            {
              

                for (int i = 0; i < sapXep.Count; i++)
                {
                    var p = sapXep[i];
                    sw.WriteLine($"Tên phim: {p.TenPhim}");
                    sw.WriteLine($"Phòng chiếu: {p.PhongChieu}");
                    sw.WriteLine($"Tổng vé: {p.TongVe}");
                    sw.WriteLine($"Vé bán ra: {p.VeBan}");
                    sw.WriteLine($"Vé tồn: {p.VeTon}");
                    sw.WriteLine($"Tỉ lệ vé bán ra: {p.TiLeBan:F2}%");
                    sw.WriteLine($"Doanh thu: {p.DoanhThu:N0} VND");
                    sw.WriteLine($"Xếp hạng doanh thu: {i + 1}");
                   

                    progressBar1.Value = i + 1;
                    await Task.Delay(200);
                }
            }

            MessageBox.Show("🎉 Đã xuất file output5.txt thành công!");
        }
    }
}
