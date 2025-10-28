namespace Code_NT106.Q12._2_Lab2_23521250
{
    partial class Bai6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_nguoigop = new TextBox();
            txt_monan = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btn_chonanh = new Button();
            pictureBox1 = new PictureBox();
            btn_them = new Button();
            button1 = new Button();
            lvDanhSach = new ListView();
            lvKetQua = new ListView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txt_nguoigop
            // 
            txt_nguoigop.Location = new Point(200, 71);
            txt_nguoigop.Name = "txt_nguoigop";
            txt_nguoigop.Size = new Size(164, 27);
            txt_nguoigop.TabIndex = 0;
            // 
            // txt_monan
            // 
            txt_monan.Location = new Point(200, 123);
            txt_monan.Name = "txt_monan";
            txt_monan.Size = new Size(164, 27);
            txt_monan.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(12, 73);
            label1.Name = "label1";
            label1.Size = new Size(151, 25);
            label1.TabIndex = 2;
            label1.Text = "Người đóng góp";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(48, 125);
            label2.Name = "label2";
            label2.Size = new Size(115, 25);
            label2.TabIndex = 3;
            label2.Text = "Tên món ăn ";
            // 
            // btn_chonanh
            // 
            btn_chonanh.Location = new Point(53, 174);
            btn_chonanh.Name = "btn_chonanh";
            btn_chonanh.Size = new Size(110, 48);
            btn_chonanh.TabIndex = 4;
            btn_chonanh.Text = "Chọn ảnh";
            btn_chonanh.UseVisualStyleBackColor = true;
            
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(32, 243);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(332, 153);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btn_them
            // 
            btn_them.Location = new Point(398, 102);
            btn_them.Name = "btn_them";
            btn_them.Size = new Size(110, 48);
            btn_them.TabIndex = 6;
            btn_them.Text = "Thêm món ";
            btn_them.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(398, 283);
            button1.Name = "button1";
            button1.Size = new Size(110, 48);
            button1.TabIndex = 8;
            button1.Text = "Random món";
            button1.UseVisualStyleBackColor = true;
            // 
            // lvDanhSach
            // 
            lvDanhSach.Location = new Point(553, 35);
            lvDanhSach.Name = "lvDanhSach";
            lvDanhSach.Size = new Size(401, 203);
            lvDanhSach.TabIndex = 9;
            lvDanhSach.UseCompatibleStateImageBehavior = false;
            // 
            // lvKetQua
            // 
            lvKetQua.Location = new Point(553, 264);
            lvKetQua.Name = "lvKetQua";
            lvKetQua.Size = new Size(401, 203);
            lvKetQua.TabIndex = 10;
            lvKetQua.UseCompatibleStateImageBehavior = false;
            // 
            // Bai6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1007, 503);
            Controls.Add(lvKetQua);
            Controls.Add(lvDanhSach);
            Controls.Add(button1);
            Controls.Add(btn_them);
            Controls.Add(pictureBox1);
            Controls.Add(btn_chonanh);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_monan);
            Controls.Add(txt_nguoigop);
            Name = "Bai6";
            Text = "Bai6";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_nguoigop;
        private TextBox txt_monan;
        private Label label1;
        private Label label2;
        private Button btn_chonanh;
        private PictureBox pictureBox1;
        private Button btn_them;
        private Button button1;
        private ListView lvDanhSach;
        private ListView lvKetQua;
    }
}