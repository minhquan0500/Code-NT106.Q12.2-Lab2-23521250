using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Code_NT106.Q12._2_Lab2_23521250
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                ofd.Title = "Chọn file để đọc";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;
                    string fileName = ofd.SafeFileName;

                    // Đọc nội dung file bằng StreamReader
                    using (StreamReader sr = new StreamReader(filePath))
                    {
                        string content = sr.ReadToEnd();
                        richTextBox1.Text = content;

                        // Hiển thị tên file
                        txtFileName.Text = fileName;

                        // Hiển thị kích thước file
                        FileInfo fi = new FileInfo(filePath);
                        txtSize.Text = fi.Length + " bytes";

                        // Đường dẫn URL
                        txtURL.Text = filePath;

                        // Đếm dòng
                        string[] lines = File.ReadAllLines(filePath);
                        txtLineCount.Text = lines.Length.ToString();

                        // Đếm ký tự (bao gồm cả khoảng trắng)
                        txtCharCount.Text = content.Length.ToString();

                        // Đếm từ (tách theo khoảng trắng)
                        string[] words = content
                            .Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        txtWordCount.Text = words.Length.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
