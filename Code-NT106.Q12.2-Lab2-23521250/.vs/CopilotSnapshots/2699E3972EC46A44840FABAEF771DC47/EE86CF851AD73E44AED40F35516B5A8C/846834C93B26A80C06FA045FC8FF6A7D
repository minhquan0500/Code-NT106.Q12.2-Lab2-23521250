using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Code_NT106.Q12._2_Lab2_23521250
{
    public class Student
    {
        public string Name;
        public string ID;
        public string Phone;
        public float D1, D2, D3;
        public float Avg;

        // Backward-compatible property names used elsewhere in code
        public float Diem1 { get => D1; set => D1 = value; }
        public float Diem2 { get => D2; set => D2 = value; }
        public float Diem3 { get => D3; set => D3 = value; }

        public Student() { }

        public Student(string name, string id, string phone, float d1, float d2, float d3, float avg)
        {
            Name = name;
            ID = id;
            Phone = phone;
            D1 = d1;
            D2 = d2;
            D3 = d3;
            Avg = avg;
        }
    }

    public partial class Bai4 : Form
    {
        List<string> students = new List<string>();
        public Bai4()
        {
            InitializeComponent();
        }
        private bool ValidateInput(string id, string phone, float d1, float d2, float d3)
        {
            if (id.Length != 8 || !long.TryParse(id, out _))
            {
                MessageBox.Show("Mã sinh viên phải có 8 chữ số");
                return false;
            }
            if (phone.Length != 10 || !phone.StartsWith("0") || !long.TryParse(phone, out _))
            {
                MessageBox.Show("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0");
                return false;
            }
            if (d1 < 0 || d1 > 10 || d2 < 0 || d2 > 10 || d3 < 0 || d3 > 10)
            {
                MessageBox.Show("Điểm mỗi môn phải từ 0 đến 10");
                return false;
            }
            return true;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                string id = txtID.Text;
                string phone = txtPhone.Text;
                float d1 = float.Parse(txtCourse1.Text);
                float d2 = float.Parse(txtCourse2.Text);
                float d3 = float.Parse(txtCourse3.Text);

                if (!ValidateInput(id, phone, d1, d2, d3)) return;

                Student s = new Student { Name = name, ID = id, Phone = phone, D1 = d1, D2 = d2, D3 = d3 };
                s.Avg = (s.D1 + s.D2 + s.D3) / 3f;

                // store as CSV string so File.WriteAllLines works with List<string>
                students.Add($"{s.Name},{s.ID},{s.Phone},{s.D1},{s.D2},{s.D3},{s.Avg:F2}");

                rtbDisplay.AppendText($"Đã thêm: {s.Name} - {s.ID}\n");
            }
            catch
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ");
            }
        }

        private void btn_write_Click(object sender, EventArgs e)
        {
            File.WriteAllLines("input4.txt", students);
            MessageBox.Show("Đã ghi danh sách xuống file");
        }

        private void btn_read_Click(object sender, EventArgs e)
        {
            if (!File.Exists("input4.txt"))
            {
                MessageBox.Show("File không tồn tại");
                return;
            }

            rtbDisplay.Clear();
            students.Clear();

            string[] lines = File.ReadAllLines("input4.txt");
            foreach (string line in lines)
            {
                string[] p = line.Split(',');
                if (p.Length == 7)
                {
                    float d1 = float.Parse(p[3]);
                    float d2 = float.Parse(p[4]);
                    float d3 = float.Parse(p[5]);
                    float avg = float.Parse(p[6]);

                    Student s = new Student(p[0], p[1], p[2], d1, d2, d3, avg);

                    // add back as CSV string (normalized format)
                    students.Add($"{s.Name},{s.ID},{s.Phone},{s.Diem1},{s.Diem2},{s.Diem3},{s.Avg:F2}");

                    rtbDisplay.AppendText(
                        $"Họ tên: {s.Name}\n" +
                        $"MSSV: {s.ID}\n" +
                        $"Điện thoại: {s.Phone}\n" +
                        $"Điểm 1: {s.Diem1}\n" +
                        $"Điểm 2: {s.Diem2}\n" +
                        $"Điểm 3: {s.Diem3}\n" +
                        $"Điểm TB: {s.Avg:F2}\n\n"
                    );
                }
            }

            if (students.Count > 0)
            {
                string[] last = students[students.Count - 1].Split(',');
                txtName_Read.Text = last[0];
                txtID_Read.Text = last[1];
                txtPhone_Read.Text = last[2];
                txtCourse1_Read.Text = last[3];
                txtCourse2_Read.Text = last[4];
                txtCourse3_Read.Text = last[5];
                txtAverage_Read.Text = last[6];
            }
        }
     
    }

}




