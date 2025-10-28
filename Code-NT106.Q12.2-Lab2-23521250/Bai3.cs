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
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                ofd.Title = "Chọn file input3.txt";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string inputPath = ofd.FileName;
                    string outputPath = Path.Combine(Path.GetDirectoryName(inputPath), "output3.txt");

                    string[] lines = File.ReadAllLines(inputPath);
                    List<string> results = new List<string>();

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        try
                        {
                            double result = EvaluateExpression(line);
                            results.Add($"{line} = {result}");
                        }
                        catch (Exception ex)
                        {
                            results.Add($"{line} = Lỗi ({ex.Message})");
                        }
                    }

                    // Ghi ra file output3.txt
                    File.WriteAllLines(outputPath, results);

                    // Hiển thị trong RichTextBox
                    richTextBox1.Lines = results.ToArray();

                    MessageBox.Show("Đã xử lý và ghi kết quả xuống file output3.txt thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Hàm tính toán biểu thức (tự cài, không dùng DataTable)
        private double EvaluateExpression(string expression)
        {
            Stack<double> values = new Stack<double>();
            Stack<char> ops = new Stack<char>();
            int i = 0;

            expression = expression.Replace("–", "-"); // thay dấu gạch Unicode

            while (i < expression.Length)
            {
                if (expression[i] == ' ')
                {
                    i++;
                    continue;
                }

                // Nếu là số
                if (char.IsDigit(expression[i]))
                {
                    string num = "";
                    while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.'))
                    {
                        num += expression[i];
                        i++;
                    }
                    values.Push(double.Parse(num));
                    continue;
                }

                // Nếu là '('
                if (expression[i] == '(')
                {
                    ops.Push(expression[i]);
                }
                // Nếu là ')'
                else if (expression[i] == ')')
                {
                    while (ops.Count > 0 && ops.Peek() != '(')
                    {
                        double val2 = values.Pop();
                        double val1 = values.Pop();
                        char op = ops.Pop();
                        values.Push(ApplyOp(val1, val2, op));
                    }
                    ops.Pop(); // bỏ '('
                }
                // Nếu là toán tử
                else if (IsOperator(expression[i]))
                {
                    while (ops.Count > 0 && Precedence(ops.Peek()) >= Precedence(expression[i]))
                    {
                        double val2 = values.Pop();
                        double val1 = values.Pop();
                        char op = ops.Pop();
                        values.Push(ApplyOp(val1, val2, op));
                    }
                    ops.Push(expression[i]);
                }

                i++;
            }

            while (ops.Count > 0)
            {
                double val2 = values.Pop();
                double val1 = values.Pop();
                char op = ops.Pop();
                values.Push(ApplyOp(val1, val2, op));
            }

            return values.Pop();
        }

        private bool IsOperator(char c) => c == '+' || c == '-' || c == '*' || c == '/';

        private int Precedence(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/') return 2;
            return 0;
        }

        private double ApplyOp(double a, double b, char op)
        {
            switch (op)
            {
                case '+': return a + b;
                case '-': return a - b;
                case '*': return a * b;
                case '/':
                    if (b == 0) throw new DivideByZeroException("Chia cho 0!");
                    return a / b;
                default: return 0;
            }
        }
    }
}
