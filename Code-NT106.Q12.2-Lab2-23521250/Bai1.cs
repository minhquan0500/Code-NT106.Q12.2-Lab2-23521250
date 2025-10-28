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
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private void btn_docfile_Click(object sender, EventArgs e)
        {
            try
            {
                // Đọc toàn bộ nội dung file input1.txt
                string path = "input1.txt";
                if (File.Exists(path))
                {
                    string content = File.ReadAllText(path);
                    richTextBox1.Text = content;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy file input1.txt!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void btn_ghifile_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy nội dung trong RichTextBox và chuyển sang chữ in hoa
                string content = richTextBox1.Text.ToUpper();

                // Ghi xuống file output1.txt
                string path = "output1.txt";
                File.WriteAllText(path, content);

                MessageBox.Show("Đã ghi nội dung xuống output1.txt thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }
    }
}
