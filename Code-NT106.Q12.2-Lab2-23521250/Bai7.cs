using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Text;
using System.Linq;

namespace Code_NT106.Q12._2_Lab2_23521250
{
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
        }

        private void Bai7_Load(object sender, EventArgs e)
        {
            treeViewFiles.Font = new Font("Segoe UI", 10);
            txtFileContent.Font = new Font("Consolas", 10);
        }

        private void LoadDirectoriesAndFiles(string currentPath, TreeNode currentNode)
        {
            currentNode.Nodes.Clear();

            if (!Directory.Exists(currentPath)) return;

            try
            {
                // 1. Duyệt các thư mục con
                string[] directories = Directory.GetDirectories(currentPath);
                foreach (string dir in directories)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);
                    if ((dirInfo.Attributes & FileAttributes.System) != 0 ||
                        (dirInfo.Attributes & FileAttributes.Hidden) != 0)
                    {
                        continue;
                    }

                    TreeNode dirNode = new TreeNode(dirInfo.Name);
                    dirNode.Tag = dir;
                    dirNode.ForeColor = Color.DarkBlue;

                    // Thêm nút giả cho Lazy Loading
                    dirNode.Nodes.Add("...Loading...");

                    currentNode.Nodes.Add(dirNode);
                }

                // 2. Duyệt các file
                string[] files = Directory.GetFiles(currentPath);
                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    TreeNode fileNode = new TreeNode(fileInfo.Name);
                    fileNode.Tag = file;
                    fileNode.ForeColor = Color.Black;
                    currentNode.Nodes.Add(fileNode);
                }
            }
            catch (UnauthorizedAccessException)
            {
                currentNode.Nodes.Add(new TreeNode("<<Không có quyền truy cập>>") { ForeColor = Color.Red });
            }
            catch (Exception ex)
            {
                currentNode.Nodes.Add(new TreeNode($"<<Lỗi: {ex.Message}>>") { ForeColor = Color.OrangeRed });
            }
        }

        private void btnSelectRoot_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Chọn thư mục hoặc ổ đĩa gốc để bắt đầu duyệt.";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    treeViewFiles.Nodes.Clear();
                    txtFileContent.Text = "";
                    string rootPath = fbd.SelectedPath;
                    TreeNode rootNode = new TreeNode(rootPath);
                    treeViewFiles.Nodes.Add(rootNode);

                    LoadDirectoriesAndFiles(rootPath, rootNode);
                    rootNode.Expand();
                }
            }
        }

        // Sự kiện Lazy Loading: Tải nội dung thư mục khi nó được mở rộng
        private void treeViewFiles_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode selectedNode = e.Node;

            if (selectedNode.Nodes.Count == 1 && selectedNode.Nodes[0].Text == "...Loading...")
            {
                string path = selectedNode.Tag as string;
                if (Directory.Exists(path))
                {
                    LoadDirectoriesAndFiles(path, selectedNode);
                }
            }
        }

        // Sự kiện Double Click: Mở nội dung file hoặc mở/đóng thư mục
        private void treeViewFiles_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode selectedNode = e.Node;
            string path = selectedNode.Tag as string;

            if (string.IsNullOrEmpty(path)) return;

            if (File.Exists(path))
            {
                DisplayFileContent(path);
            }
            else if (Directory.Exists(path))
            {
                // Toggle mở rộng/thu gọn (Nếu chưa expand, BeforeExpand sẽ được gọi)
                selectedNode.Toggle();
            }
        }

        private void DisplayFileContent(string filePath)
        {
            try
            {
                // Giới hạn kích thước file 10MB
                long fileSize = new FileInfo(filePath).Length;
                const long MaxFileSize = 10 * 1024 * 1024;

                if (fileSize > MaxFileSize)
                {
                    txtFileContent.Text = $"[Tệp quá lớn ({fileSize / 1024 / 1024:N2} MB). Chỉ hiển thị nội dung tệp nhỏ hơn 10MB.]";
                    return;
                }

                // Cố gắng đọc nội dung file dưới dạng văn bản (UTF-8)
                txtFileContent.Text = File.ReadAllText(filePath, Encoding.UTF8);
                this.Text = $"Bài 7: Duyệt File và Thư mục - Đang xem: {Path.GetFileName(filePath)}";
            }
            catch (Exception ex)
            {
                txtFileContent.Text = $"[Không thể đọc nội dung tệp (Lỗi: {ex.Message}). Tệp có thể không phải là tệp văn bản hoặc có vấn đề về mã hóa.]";
            }
        }
    }
}