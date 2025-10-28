namespace Code_NT106.Q12._2_Lab2_23521250
{
    partial class Bai1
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
            btn_docfile = new Button();
            btn_ghifile = new Button();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // btn_docfile
            // 
            btn_docfile.Location = new Point(70, 82);
            btn_docfile.Name = "btn_docfile";
            btn_docfile.Size = new Size(168, 49);
            btn_docfile.TabIndex = 0;
            btn_docfile.Text = "DOC FILE";
            btn_docfile.UseVisualStyleBackColor = true;
            btn_docfile.Click += btn_docfile_Click;
            // 
            // btn_ghifile
            // 
            btn_ghifile.Location = new Point(70, 185);
            btn_ghifile.Name = "btn_ghifile";
            btn_ghifile.Size = new Size(168, 49);
            btn_ghifile.TabIndex = 1;
            btn_ghifile.Text = "GHI FILE";
            btn_ghifile.UseVisualStyleBackColor = true;
            btn_ghifile.Click += btn_ghifile_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(307, 46);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(400, 217);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // Bai1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(btn_ghifile);
            Controls.Add(btn_docfile);
            Name = "Bai1";
            Text = "Bai1cs";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_docfile;
        private Button btn_ghifile;
        private RichTextBox richTextBox1;
    }
}