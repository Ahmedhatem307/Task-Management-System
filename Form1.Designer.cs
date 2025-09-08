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
            dataGridView1 = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            deleteToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            AddTask = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            Update = new Button();
            DeleteBtn = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            splitContainer1 = new SplitContainer();
            PreviousBtn = new Button();
            NextBtn = new Button();
            label4 = new Label();
            PageCount = new ComboBox();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            reportToolStripMenuItem = new ToolStripMenuItem();
            overdueTasksToolStripMenuItem = new ToolStripMenuItem();
            averageTaskCompletionTimeToolStripMenuItem = new ToolStripMenuItem();
            label3 = new Label();
            PrioritesBox = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Location = new Point(16, 161);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1042, 287);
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
            // AddTask
            // 
            AddTask.Location = new Point(16, 125);
            AddTask.Name = "AddTask";
            AddTask.Size = new Size(112, 30);
            AddTask.TabIndex = 1;
            AddTask.Text = "Add Task";
            AddTask.UseVisualStyleBackColor = true;
            AddTask.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(907, 127);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(907, 104);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 3;
            label1.Text = "Filter By Status";
            // 
            // Update
            // 
            Update.Location = new Point(134, 125);
            Update.Name = "Update";
            Update.Size = new Size(112, 30);
            Update.TabIndex = 4;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += editToolStripMenuItem_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.Location = new Point(252, 125);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(112, 30);
            DeleteBtn.TabIndex = 5;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += deleteToolStripMenuItem_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(388, 127);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(199, 27);
            textBox1.TabIndex = 6;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(388, 104);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 7;
            label2.Text = "Search";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(PreviousBtn);
            splitContainer1.Panel2.Controls.Add(NextBtn);
            splitContainer1.Panel2.Controls.Add(label4);
            splitContainer1.Panel2.Controls.Add(PageCount);
            splitContainer1.Panel2.Controls.Add(statusStrip1);
            splitContainer1.Panel2.Controls.Add(menuStrip1);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Panel2.Controls.Add(PrioritesBox);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Panel2.Controls.Add(Update);
            splitContainer1.Panel2.Controls.Add(comboBox1);
            splitContainer1.Panel2.Controls.Add(textBox1);
            splitContainer1.Panel2.Controls.Add(AddTask);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Panel2.Controls.Add(DeleteBtn);
            splitContainer1.Size = new Size(1343, 516);
            splitContainer1.SplitterDistance = 165;
            splitContainer1.TabIndex = 8;
            // 
            // PreviousBtn
            // 
            PreviousBtn.Location = new Point(864, 454);
            PreviousBtn.Name = "PreviousBtn";
            PreviousBtn.Size = new Size(94, 29);
            PreviousBtn.TabIndex = 14;
            PreviousBtn.Text = "Previous";
            PreviousBtn.UseVisualStyleBackColor = true;
            PreviousBtn.Click += PreviousBtn_Click;
            // 
            // NextBtn
            // 
            NextBtn.Location = new Point(964, 454);
            NextBtn.Name = "NextBtn";
            NextBtn.Size = new Size(94, 29);
            NextBtn.TabIndex = 13;
            NextBtn.Text = "Next";
            NextBtn.UseVisualStyleBackColor = true;
            NextBtn.Click += NextBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(593, 102);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 12;
            label4.Text = "Page Count";
            // 
            // PageCount
            // 
            PageCount.FormattingEnabled = true;
            PageCount.Location = new Point(593, 127);
            PageCount.Name = "PageCount";
            PageCount.Size = new Size(151, 28);
            PageCount.TabIndex = 11;
            PageCount.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 490);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1174, 26);
            statusStrip1.TabIndex = 10;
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
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { reportToolStripMenuItem, overdueTasksToolStripMenuItem, averageTaskCompletionTimeToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1174, 28);
            menuStrip1.TabIndex = 15;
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(750, 102);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 9;
            label3.Text = "Priorites";
            // 
            // PrioritesBox
            // 
            PrioritesBox.FormattingEnabled = true;
            PrioritesBox.Location = new Point(750, 125);
            PrioritesBox.Name = "PrioritesBox";
            PrioritesBox.Size = new Size(151, 28);
            PrioritesBox.TabIndex = 8;
            PrioritesBox.SelectedIndexChanged += PrioritesBox_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1343, 516);
            Controls.Add(splitContainer1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button AddTask;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ComboBox comboBox1;
        private Label label1;
        private Button Update;
        private Button DeleteBtn;
        private TextBox textBox1;
        private Label label2;
        private SplitContainer splitContainer1;
        private Label label3;
        private ComboBox PrioritesBox;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ComboBox PageCount;
        private Label label4;
        private Button NextBtn;
        private Button PreviousBtn;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem reportToolStripMenuItem;
        private ToolStripMenuItem overdueTasksToolStripMenuItem;
        private ToolStripMenuItem averageTaskCompletionTimeToolStripMenuItem;
    }
}
