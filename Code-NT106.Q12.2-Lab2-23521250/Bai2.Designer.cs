namespace Code_NT106.Q12._2_Lab2_23521250
{
    partial class Bai2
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
            button1 = new Button();
            txtFileName = new TextBox();
            txtSize = new TextBox();
            txtURL = new TextBox();
            txtLineCount = new TextBox();
            txtWordCount = new TextBox();
            txtCharCount = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button2 = new Button();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(60, 12);
            button1.Name = "button1";
            button1.Size = new Size(252, 53);
            button1.TabIndex = 0;
            button1.Text = "Read From File";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtFileName
            // 
            txtFileName.Location = new Point(154, 106);
            txtFileName.Name = "txtFileName";
            txtFileName.Size = new Size(211, 27);
            txtFileName.TabIndex = 1;
            // 
            // txtSize
            // 
            txtSize.Location = new Point(154, 155);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(211, 27);
            txtSize.TabIndex = 2;
            // 
            // txtURL
            // 
            txtURL.Location = new Point(154, 201);
            txtURL.Name = "txtURL";
            txtURL.Size = new Size(211, 27);
            txtURL.TabIndex = 3;
            // 
            // txtLineCount
            // 
            txtLineCount.Location = new Point(154, 256);
            txtLineCount.Name = "txtLineCount";
            txtLineCount.Size = new Size(211, 27);
            txtLineCount.TabIndex = 4;
            // 
            // txtWordCount
            // 
            txtWordCount.Location = new Point(154, 316);
            txtWordCount.Name = "txtWordCount";
            txtWordCount.Size = new Size(211, 27);
            txtWordCount.TabIndex = 5;
            // 
            // txtCharCount
            // 
            txtCharCount.Location = new Point(154, 368);
            txtCharCount.Name = "txtCharCount";
            txtCharCount.Size = new Size(211, 27);
            txtCharCount.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 113);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 7;
            label1.Text = "File Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 158);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 8;
            label2.Text = "Size";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 208);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 9;
            label3.Text = "URL";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 263);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 10;
            label4.Text = "Line Count";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(39, 323);
            label5.Name = "label5";
            label5.Size = new Size(94, 20);
            label5.TabIndex = 11;
            label5.Text = "Words Count";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(39, 375);
            label6.Name = "label6";
            label6.Size = new Size(105, 20);
            label6.TabIndex = 12;
            label6.Text = "Character cout";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 11F);
            button2.Location = new Point(60, 430);
            button2.Name = "button2";
            button2.Size = new Size(252, 53);
            button2.TabIndex = 13;
            button2.Text = "EXIT";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(395, 106);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(386, 295);
            richTextBox1.TabIndex = 14;
            richTextBox1.Text = "";
            // 
            // Bai2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(827, 508);
            Controls.Add(richTextBox1);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCharCount);
            Controls.Add(txtWordCount);
            Controls.Add(txtLineCount);
            Controls.Add(txtURL);
            Controls.Add(txtSize);
            Controls.Add(txtFileName);
            Controls.Add(button1);
            Name = "Bai2";
            Text = "Bai2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox txtFileName;
        private TextBox txtSize;
        private TextBox txtURL;
        private TextBox txtLineCount;
        private TextBox txtWordCount;
        private TextBox txtCharCount;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button2;
        private RichTextBox richTextBox1;
    }
}