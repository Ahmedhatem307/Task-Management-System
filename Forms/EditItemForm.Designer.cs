namespace Task_Management_System.Forms
{
    partial class EditItemForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditItemForm));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            comboBox2 = new ComboBox();
            label7 = new Label();
            comboBox1 = new ComboBox();
            label6 = new Label();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label5 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label4 = new Label();
            richTextBox1 = new RichTextBox();
            label3 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            SaveItem = new Button();
            panel2 = new Panel();
            label8 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(radioButton3);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(richTextBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(SaveItem);
            panel1.Location = new Point(38, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(902, 466);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(243, 466);
            pictureBox1.TabIndex = 35;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(618, 424);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 34;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(649, 355);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(570, 360);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 32;
            label7.Text = "Category";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(370, 352);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 31;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(305, 355);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 30;
            label6.Text = "Status";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(738, 287);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(62, 24);
            radioButton3.TabIndex = 29;
            radioButton3.TabStop = true;
            radioButton3.Text = "High";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(570, 285);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(85, 24);
            radioButton2.TabIndex = 28;
            radioButton2.TabStop = true;
            radioButton2.Text = "Medium";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(438, 287);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(57, 24);
            radioButton1.TabIndex = 27;
            radioButton1.TabStop = true;
            radioButton1.Text = "Low";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(305, 287);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 26;
            label5.Text = "Priority";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(486, 221);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(238, 27);
            dateTimePicker1.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(305, 226);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 24;
            label4.Text = "Due Date";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(438, 145);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(362, 51);
            richTextBox1.TabIndex = 23;
            richTextBox1.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(305, 148);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 22;
            label3.Text = "Description";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(305, 98);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 21;
            label2.Text = "Task Name";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(438, 91);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(362, 27);
            textBox1.TabIndex = 19;
            // 
            // SaveItem
            // 
            SaveItem.Location = new Point(427, 424);
            SaveItem.Name = "SaveItem";
            SaveItem.Size = new Size(94, 29);
            SaveItem.TabIndex = 18;
            SaveItem.Text = "Save";
            SaveItem.UseVisualStyleBackColor = true;
            SaveItem.Click += SaveItem_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Navy;
            panel2.Controls.Add(label8);
            panel2.Location = new Point(283, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(654, 59);
            panel2.TabIndex = 35;
            // 
            // label8
            // 
            label8.Font = new Font("Calibri", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.Control;
            label8.Location = new Point(80, 0);
            label8.Name = "label8";
            label8.Size = new Size(544, 59);
            label8.TabIndex = 0;
            label8.Text = "Edit Task";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // EditItemForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 538);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "EditItemForm";
            Text = "EditItemForm";
            Load += EditItemForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private ComboBox comboBox2;
        private Label label7;
        private ComboBox comboBox1;
        private Label label6;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private Label label4;
        private RichTextBox richTextBox1;
        private Label label3;
        private Label label2;
        private TextBox textBox1;
        private Button SaveItem;
        private Panel panel2;
        private Label label8;
        private PictureBox pictureBox1;
    }
}