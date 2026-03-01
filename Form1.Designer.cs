namespace Process1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            label1 = new Label();
            numericUpdate = new NumericUpDown();
            btnKill = new Button();
            txtAppName = new TextBox();
            btnStart = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpdate).BeginInit();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 12);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(219, 404);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(736, 74);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "label1";
            label1.Click += label1_Click;
            // 
            // numericUpdate
            // 
            numericUpdate.Location = new Point(711, 6);
            numericUpdate.Name = "numericUpdate";
            numericUpdate.Size = new Size(88, 27);
            numericUpdate.TabIndex = 2;
            numericUpdate.ValueChanged += numericUpdate_ValueChanged;
            // 
            // btnKill
            // 
            btnKill.Location = new Point(355, 172);
            btnKill.Name = "btnKill";
            btnKill.Size = new Size(166, 99);
            btnKill.TabIndex = 3;
            btnKill.Text = "Завершить";
            btnKill.UseVisualStyleBackColor = true;
            btnKill.Click += button1_Click;
            // 
            // txtAppName
            // 
            txtAppName.Location = new Point(574, 202);
            txtAppName.Name = "txtAppName";
            txtAppName.Size = new Size(214, 27);
            txtAppName.TabIndex = 4;
            txtAppName.TextChanged += txtAppName_TextChanged;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(360, 44);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(161, 112);
            btnStart.TabIndex = 5;
            btnStart.Text = "Начать";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStart);
            Controls.Add(txtAppName);
            Controls.Add(btnKill);
            Controls.Add(numericUpdate);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpdate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Label label1;
        private NumericUpDown numericUpdate;
        private Button btnKill;
        private TextBox txtAppName;
        private Button btnStart;
    }
}
