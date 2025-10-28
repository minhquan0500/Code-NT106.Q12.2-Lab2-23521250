using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Code_NT106.Q12._2_Lab2_23521250
{
    public partial class Bai6 : Form
    {
        private string dbPath = "Data Source=monan.db";
        private string selectedImagePath = string.Empty;
        ImageList imageListMain = new ImageList();
        ImageList imageListResult = new ImageList();

        public Bai6()
        {
            InitializeComponent();
            CreateDatabase();
            SetupListViews();
            LoadMonAnToListView();
        }

        void CreateDatabase()
        {
            if (!File.Exists("monan.db"))
            {
                using (var conn = new SqliteConnection(dbPath))
                {
                    conn.Open();
                    string sqlNguoiDung = "CREATE TABLE NguoiDung (IDNCC INTEGER PRIMARY KEY AUTOINCREMENT, HoVaTen TEXT, QuyenHan TEXT)";
                    string sqlMonAn = "CREATE TABLE MonAn (IDMA INTEGER PRIMARY KEY AUTOINCREMENT, TenMonAn TEXT, HinhAnh TEXT, IDNCC INTEGER, FOREIGN KEY(IDNCC) REFERENCES NguoiDung(IDNCC))";
                    new SqliteCommand(sqlNguoiDung, conn).ExecuteNonQuery();
                    new SqliteCommand(sqlMonAn, conn).ExecuteNonQuery();
                }
            }
        }

        void SetupListViews()
        {
            imageListMain.ImageSize = new Size(100, 100);
            imageListResult.ImageSize = new Size(200, 200);

            lvDanhSach.View = View.LargeIcon;
            lvDanhSach.LargeImageList = imageListMain;
            lvDanhSach.Columns.Add("Tên món ăn", 150);
            lvDanhSach.Columns.Add("Người góp", 150);

            lvKetQua.View = View.LargeIcon;
            lvKetQua.LargeImageList = imageListResult;
            lvKetQua.Columns.Add("Kết quả", 200);
        }

        private void btn_chonanh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
            if (open.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = open.FileName;
                pictureBox1.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            string tenMon = txt_monan.Text.Trim();
            string nguoiGop = txt_nguoigop.Text.Trim();

            if (string.IsNullOrEmpty(tenMon) || string.IsNullOrEmpty(nguoiGop))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin!");
                return;
            }

            using (var conn = new SqliteConnection(dbPath))
            {
                conn.Open();

                int idNguoi;
                string checkSql = "SELECT IDNCC FROM NguoiDung WHERE HoVaTen=@name";
                using (var cmd = new SqliteCommand(checkSql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", nguoiGop);
                    var result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        string insertNguoi = "INSERT INTO NguoiDung(HoVaTen, QuyenHan) VALUES(@name,'user')";
                        using (var insertCmd = new SqliteCommand(insertNguoi, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@name", nguoiGop);
                            insertCmd.ExecuteNonQuery();
                        }

                        using (var lastCmd = new SqliteCommand("SELECT last_insert_rowid()", conn))
                        {
                            var last = lastCmd.ExecuteScalar();
                            idNguoi = Convert.ToInt32((long)last);
                        }
                    }
                    else
                    {
                        idNguoi = Convert.ToInt32(result);
                    }
                }

                string insertMon = "INSERT INTO MonAn(TenMonAn,HinhAnh,IDNCC) VALUES(@ten,@anh,@id)";
                using (SqliteCommand insertCmd = new SqliteCommand(insertMon, conn))
                {
                    insertCmd.Parameters.AddWithValue("@ten", tenMon);
                    insertCmd.Parameters.AddWithValue("@anh", string.IsNullOrEmpty(selectedImagePath) ? "" : selectedImagePath);
                    insertCmd.Parameters.AddWithValue("@id", idNguoi);
                    insertCmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Đã thêm món ăn!");
            txt_monan.Clear();
            txt_nguoigop.Clear();
            pictureBox1.Image = null;
            selectedImagePath = string.Empty;

            LoadMonAnToListView();
        }

        private Image GetPlaceholderImage()
        {
            // Tạo ảnh tạm nếu món không có ảnh
            Bitmap bmp = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var font = new Font(FontFamily.GenericSansSerif, 10))
                {
                    g.DrawString("No Image", font, Brushes.DarkGray, new RectangleF(0, 0, 100, 100), sf);
                }
            }
            return bmp;
        }

        private void LoadMonAnToListView()
        {
            lvDanhSach.Items.Clear();
            imageListMain.Images.Clear();

            using (var conn = new SqliteConnection(dbPath))
            {
                conn.Open();
                string sql = @"SELECT M.TenMonAn, M.HinhAnh, N.HoVaTen 
                               FROM MonAn M JOIN NguoiDung N ON M.IDNCC = N.IDNCC";
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ten = reader["TenMonAn"].ToString();
                        string nguoi = reader["HoVaTen"].ToString();
                        string imgPath = reader["HinhAnh"].ToString();

                        if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                            imageListMain.Images.Add(Image.FromFile(imgPath));
                        else
                            imageListMain.Images.Add(GetPlaceholderImage());
                        int index = imageListMain.Images.Count - 1;

                        ListViewItem item = new ListViewItem($"{ten} ({nguoi})", index);
                        item.Tag = imgPath;
                        lvDanhSach.Items.Add(item);
                    }
                }
            }
        }

        private void btn_random_Click(object sender, EventArgs e)
        {
            using (var conn = new SqliteConnection(dbPath))
            {
                conn.Open();
                string sql = @"SELECT M.TenMonAn, M.HinhAnh, N.HoVaTen 
                               FROM MonAn M JOIN NguoiDung N ON M.IDNCC = N.IDNCC 
                               ORDER BY RANDOM() LIMIT 1";
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lvKetQua.Items.Clear();
                        imageListResult.Images.Clear();

                        string ten = reader["TenMonAn"].ToString();
                        string nguoi = reader["HoVaTen"].ToString();
                        string imgPath = reader["HinhAnh"].ToString();

                        Image img;
                        if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                            img = Image.FromFile(imgPath);
                        else
                            img = GetPlaceholderImage();

                        imageListResult.Images.Add(img);
                        ListViewItem item = new ListViewItem($"{ten} ({nguoi})", 0);
                        lvKetQua.Items.Add(item);

                        pictureBox1.Image = img;
                    }
                    else
                    {
                        MessageBox.Show("Chưa có món ăn nào!");
                    }
                }
            }
        }
       
    }
}
