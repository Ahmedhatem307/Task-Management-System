namespace Task_Management_System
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DeleteBtn = new Button();
            dataGridView1 = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            deleteToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            label2 = new Label();
            AddTask = new Button();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            Update = new Button();
            label1 = new Label();
            PrioritesBox = new ComboBox();
            label3 = new Label();
            PageCount = new ComboBox();
            label4 = new Label();
            NextBtn = new Button();
            PreviousBtn = new Button();
            label5 = new Label();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            reportToolStripMenuItem = new ToolStripMenuItem();
            overdueTasksToolStripMenuItem = new ToolStripMenuItem();
            averageTaskCompletionTimeToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // DeleteBtn
            // 
            DeleteBtn.BackColor = Color.Red;
            DeleteBtn.ForeColor = SystemColors.Control;
            DeleteBtn.Location = new Point(419, 417);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(112, 30);
            DeleteBtn.TabIndex = 5;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += deleteToolStripMenuItem_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Location = new Point(153, 149);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1033, 263);
            dataGridView1.TabIndex = 0;
            dataGridView1.ColumnHeaderMouseClick += dataGridView1_ColumnHeaderMouseClick;
            dataGridView1.RowPrePaint += dataGridView1_RowPrePaint;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { deleteToolStripMenuItem, editToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(123, 52);
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(122, 24);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(122, 24);
            editToolStripMenuItem.Text = "Edit";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(183, 93);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 7;
            label2.Text = "Search";
            // 
            // AddTask
            // 
            AddTask.BackColor = Color.Green;
            AddTask.ForeColor = SystemColors.Control;
            AddTask.Location = new Point(183, 417);
            AddTask.Name = "AddTask";
            AddTask.Size = new Size(112, 30);
            AddTask.TabIndex = 1;
            AddTask.Text = "Add";
            AddTask.UseVisualStyleBackColor = false;
            AddTask.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(183, 116);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(318, 27);
            textBox1.TabIndex = 6;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(1011, 115);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Update
            // 
            Update.BackColor = SystemColors.Highlight;
            Update.ForeColor = SystemColors.Control;
            Update.Location = new Point(301, 417);
            Update.Name = "Update";
            Update.Size = new Size(112, 30);
            Update.TabIndex = 4;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += editToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1011, 92);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 3;
            label1.Text = "Filter By Status";
            // 
            // PrioritesBox
            // 
            PrioritesBox.FormattingEnabled = true;
            PrioritesBox.Location = new Point(854, 115);
            PrioritesBox.Name = "PrioritesBox";
            PrioritesBox.Size = new Size(151, 28);
            PrioritesBox.TabIndex = 8;
            PrioritesBox.SelectedIndexChanged += PrioritesBox_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(854, 92);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 9;
            label3.Text = "Priorites";
            // 
            // PageCount
            // 
            PageCount.FormattingEnabled = true;
            PageCount.Location = new Point(691, 115);
            PageCount.Name = "PageCount";
            PageCount.Size = new Size(151, 28);
            PageCount.TabIndex = 11;
            PageCount.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(691, 90);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 12;
            label4.Text = "Page Count";
            // 
            // NextBtn
            // 
            NextBtn.BackColor = SystemColors.Control;
            NextBtn.Location = new Point(1068, 417);
            NextBtn.Name = "NextBtn";
            NextBtn.Size = new Size(94, 29);
            NextBtn.TabIndex = 13;
            NextBtn.Text = "Next";
            NextBtn.UseVisualStyleBackColor = false;
            NextBtn.Click += NextBtn_Click;
            // 
            // PreviousBtn
            // 
            PreviousBtn.Location = new Point(968, 417);
            PreviousBtn.Name = "PreviousBtn";
            PreviousBtn.Size = new Size(94, 29);
            PreviousBtn.TabIndex = 14;
            PreviousBtn.Text = "Previous";
            PreviousBtn.UseVisualStyleBackColor = true;
            PreviousBtn.Click += PreviousBtn_Click;
            // 
            // label5
            // 
            label5.Font = new Font("Calibri", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(255, 0);
            label5.Name = "label5";
            label5.Size = new Size(544, 59);
            label5.TabIndex = 0;
            label5.Text = "Task Management Sytem";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.Click += label5_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 492);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1388, 26);
            statusStrip1.TabIndex = 17;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(151, 20);
            toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.Control;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { reportToolStripMenuItem, overdueTasksToolStripMenuItem, averageTaskCompletionTimeToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1388, 28);
            menuStrip1.TabIndex = 18;
            menuStrip1.Text = "menuStrip1";
            // 
            // reportToolStripMenuItem
            // 
            reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            reportToolStripMenuItem.Size = new Size(68, 24);
            reportToolStripMenuItem.Text = "Report";
            reportToolStripMenuItem.Click += reportToolStripMenuItem_Click;
            // 
            // overdueTasksToolStripMenuItem
            // 
            overdueTasksToolStripMenuItem.Name = "overdueTasksToolStripMenuItem";
            overdueTasksToolStripMenuItem.Size = new Size(116, 24);
            overdueTasksToolStripMenuItem.Text = "Overdue Tasks";
            overdueTasksToolStripMenuItem.Click += overdueTasksToolStripMenuItem_Click;
            // 
            // averageTaskCompletionTimeToolStripMenuItem
            // 
            averageTaskCompletionTimeToolStripMenuItem.Name = "averageTaskCompletionTimeToolStripMenuItem";
            averageTaskCompletionTimeToolStripMenuItem.Size = new Size(228, 24);
            averageTaskCompletionTimeToolStripMenuItem.Text = "Average Task Completion Time";
            averageTaskCompletionTimeToolStripMenuItem.Click += averageTaskCompletionTimeToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(label5);
            panel1.Location = new Point(153, 31);
            panel1.Name = "panel1";
            panel1.Size = new Size(1033, 59);
            panel1.TabIndex = 19;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.conny_schneider_pREq0ns_p_E_unsplash;
            pictureBox1.Location = new Point(0, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(147, 461);
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.conny_schneider_pREq0ns_p_E_unsplash;
            pictureBox2.Location = new Point(1192, 28);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(147, 461);
            pictureBox2.TabIndex = 21;
            pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1388, 518);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            Controls.Add(PreviousBtn);
            Controls.Add(Update);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(AddTask);
            Controls.Add(PageCount);
            Controls.Add(label2);
            Controls.Add(DeleteBtn);
            Controls.Add(NextBtn);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(PrioritesBox);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            SizeChanged += Form1_SizeChanged;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button DeleteBtn;
        private DataGridView dataGridView1;
        private Label label2;
        private Button AddTask;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Button Update;
        private Label label1;
        private ComboBox PrioritesBox;
        private Label label3;
        private ComboBox PageCount;
        private Label label4;
        private Button NextBtn;
        private Button PreviousBtn;
        private Label label5;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem reportToolStripMenuItem;
        private ToolStripMenuItem overdueTasksToolStripMenuItem;
        private ToolStripMenuItem averageTaskCompletionTimeToolStripMenuItem;
        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}
