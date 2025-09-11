using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Linq;
using Task_Management_System.Forms;
using Task_Management_System.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Task_Management_System
{
    public partial class Form1 : Form
    {
        TaskManagementContext context = new TaskManagementContext();
        bool sortedAscending = true; // Flag for sorting the due date column
        int numberOfTasks;
        int currentPage = 1;
        int pageSize;
        int totalPages;

        public Form1()
        {
            InitializeComponent();

        }

        private void PaginateBtns()
        {
            if (numberOfTasks <= int.Parse(PageCount.Text))
            {
                NextBtn.Visible = false;
                PreviousBtn.Visible = false;
                currentPage = 1;
            }
            else
            {
                NextBtn.Visible = true;
                PreviousBtn.Visible = true;
            }
        }
        private void DataRefresh()
        {
            var data = context.TaskItems.Select(t => new
            {
                t.Id,
                t.Title,
                t.DueDate,
                t.Description,
                t.Priority,
                t.Status,
                Category = t.Category.Name,
            }).ToList();
            numberOfTasks = data.Count;
            toolStripStatusLabel1.Text = $"Number of Tasks: {numberOfTasks}";
            dataGridView1.DataSource = data;
            dataGridView1.Columns[0].Visible = false;
        }
        private void FilteredData(int StatusNumber)
        {
            var data = context.TaskItems.Select(s => new
            {
                s.Id,
                s.Title,
                s.DueDate,
                s.Description,
                s.Priority,
                s.Status,
                Category = s.Category.Name,
            }).Where(t => (int)t.Status == StatusNumber).ToList();
            dataGridView1.DataSource = data;
        }
        private void PrioritesData(string priority)
        {
            var data = context.TaskItems.Select(s => new
            {
                s.Id,
                s.Title,
                s.DueDate,
                s.Description,
                s.Priority,
                s.Status,
                Category = s.Category.Name,
            }).Where(t => t.Priority == priority).ToList();
            dataGridView1.DataSource = data;
        }
        private void LoadTasks()
        {
            PaginateBtns();
            pageSize = int.Parse(PageCount.SelectedItem.ToString());
            decimal result = (decimal)numberOfTasks / (decimal)pageSize;
            totalPages = (int)Math.Ceiling(result);
            var tasks = context.TaskItems.Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.Priority,
                    t.Status,
                    Category = t.Category.Name,
                }).ToList();

            dataGridView1.DataSource = tasks;
            toolStripStatusLabel1.Text = $"Number of Tasks: {numberOfTasks}";
            dataGridView1.ClearSelection();
        }
        private void CheckOverdueTasks()
        {
            using (var context = new TaskManagementContext())
            {
                var overdueTasks = context.TaskItems
                    .Where(t => t.DueDate < DateTime.Now && t.Status.Value != Models.TaskStatus.Complete)
                    .ToList();

                if (overdueTasks.Any())
                {
                    string message = "Overdue tasks:\n";
                    foreach (var task in overdueTasks)
                    {
                        message += $"- {task.Title} (Due: {task.DueDate?.ToShortDateString()})\n";
                    }

                    MessageBox.Show(message, "Overdue Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void ExportReportToExcel()
        {
            using (var context = new TaskManagementContext())
            {

                var completedTasks = context.TaskItems
                    .Where(t => t.Status == Models.TaskStatus.Complete)
                    .Select(t => new
                    {
                        t.Title,
                        t.Description,
                        t.DueDate,
                        t.Priority,
                        t.Status
                    })
                    .ToList();

                var pendingTasks = context.TaskItems
                    .Where(t => t.Status == Models.TaskStatus.Pending)
                    .Select(t => new
                    {
                        t.Title,
                        t.Description,
                        t.DueDate,
                        t.Priority,
                        t.Status
                    })
                    .ToList();

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Save Task Report";
                saveFileDialog.FileName = "TaskReport.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Task Report");

                        int currentRow = 1;


                        worksheet.Cell(currentRow, 1).Value = $"Completed Tasks (Count: {completedTasks.Count})";
                        worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                        currentRow += 2;

                        // Header
                        worksheet.Cell(currentRow, 1).Value = "Title";
                        worksheet.Cell(currentRow, 2).Value = "Description";
                        worksheet.Cell(currentRow, 3).Value = "Due Date";
                        worksheet.Cell(currentRow, 4).Value = "Priority";
                        worksheet.Cell(currentRow, 5).Value = "Status";

                        worksheet.Range(currentRow, 1, currentRow, 5).Style.Font.Bold = true;
                        worksheet.Range(currentRow, 1, currentRow, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

                        currentRow++;

                        // Rows
                        foreach (var task in completedTasks)
                        {
                            worksheet.Cell(currentRow, 1).Value = task.Title;
                            worksheet.Cell(currentRow, 2).Value = task.Description;
                            worksheet.Cell(currentRow, 3).Value = task.DueDate?.ToString("yyyy-MM-dd");
                            worksheet.Cell(currentRow, 4).Value = task.Priority;
                            worksheet.Cell(currentRow, 5).Value = task.Status.Value.ToString();
                            currentRow++;
                        }

                        currentRow += 2;

                        // --- Pending Tasks Section ---
                        worksheet.Cell(currentRow, 1).Value = $"Pending Tasks (Count: {pendingTasks.Count})";
                        worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                        currentRow += 2;

                        // Header
                        worksheet.Cell(currentRow, 1).Value = "Title";
                        worksheet.Cell(currentRow, 2).Value = "Description";
                        worksheet.Cell(currentRow, 3).Value = "Due Date";
                        worksheet.Cell(currentRow, 4).Value = "Priority";
                        worksheet.Cell(currentRow, 5).Value = "Status";

                        worksheet.Range(currentRow, 1, currentRow, 5).Style.Font.Bold = true;
                        worksheet.Range(currentRow, 1, currentRow, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

                        currentRow++;

                        // Rows
                        foreach (var task in pendingTasks)
                        {
                            worksheet.Cell(currentRow, 1).Value = task.Title;
                            worksheet.Cell(currentRow, 2).Value = task.Description;
                            worksheet.Cell(currentRow, 3).Value = task.DueDate?.ToString("yyyy-MM-dd");
                            worksheet.Cell(currentRow, 4).Value = task.Priority;
                            worksheet.Cell(currentRow, 5).Value = task.Status.Value.ToString();
                            currentRow++;
                        }

                        worksheet.Columns().AdjustToContents();

                        workbook.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Excel report saved successfully!", "Export",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            AddItemForm addItemForm = new AddItemForm();
            addItemForm.ShowDialog();
            LoadTasks();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // prevents resizing
            this.MaximizeBox = false;  // removes maximize button
            this.MinimizeBox = true;   // you can keep minimize if you like
            this.Size = new Size(1400, 600); // your fixed size

            comboBox1.Items.AddRange(["All", "Pending", "In Progress", "Completed"]);
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            PrioritesBox.Items.AddRange(["All Priorites", "Low", "Medium", "High"]);
            PrioritesBox.SelectedIndex = 0;
            PrioritesBox.DropDownStyle = ComboBoxStyle.DropDownList;

            PageCount.Items.AddRange(["1", "3", "5", "10"]);
            PageCount.SelectedIndex = 3;
            PageCount.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadTasks();
            PaginateBtns();

            this.BackColor = ColorTranslator.FromHtml("#F4F6F7");
            AddTask.BackColor = ColorTranslator.FromHtml("#27AE60");
            Update.BackColor = ColorTranslator.FromHtml("#3498DB");
            DeleteBtn.BackColor = ColorTranslator.FromHtml("#E74C3C");

            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            this.FormClosing += Form1_FormClosing;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                int id = Convert.ToInt32(selectedRow.Cells[0].Value);

                // Ask for confirmation
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this record?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    var ItemToDelete = context.TaskItems.Find(id);
                    context.TaskItems.Remove(ItemToDelete);
                    context.SaveChanges();
                    LoadTasks();
                }
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                int id = Convert.ToInt32(selectedRow.Cells[0].Value);

                EditItemForm editItemForm = new EditItemForm();
                editItemForm.SelectedItem = context.TaskItems.Find(id);
                editItemForm.ShowDialog();
                LoadTasks();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    DataRefresh(); break;
                case 1:
                    FilteredData(1); break;
                case 2:
                    FilteredData(2); break;
                case 3:
                    FilteredData(3); break;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var text = textBox1.Text;
            var searchResult = context.TaskItems.Select(s => new
            {
                s.Id,
                s.Title,
                s.DueDate,
                s.Description,
                s.Priority,
                s.Status,
                Category = s.Category.Name,
            }).Where(t => t.Title.ToLower().StartsWith(text.ToLower())).ToList();
            dataGridView1.DataSource = searchResult;
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewColumn clickedColumn = dataGridView1.Columns[e.ColumnIndex];
            string columnName = clickedColumn.DataPropertyName;

            var query = context.TaskItems.Select(s => new
            {
                s.Id,
                s.Title,
                s.DueDate,
                s.Description,
                s.Priority,
                s.Status,
                Category = s.Category.Name,
            });

            if (columnName == "DueDate")
            {
                if (sortedAscending)
                {
                    query = query.OrderBy(t => t.DueDate.Value.Year)
                                 .ThenBy(t => t.DueDate.Value.Month)
                                 .ThenBy(t => t.DueDate.Value.Day);
                    sortedAscending = false;
                }
                else
                {
                    query = query.OrderByDescending(t => t.DueDate.Value)
                                 .ThenByDescending(t => t.DueDate.Value.Month)
                                 .ThenByDescending(t => t.DueDate.Value.Day);
                    sortedAscending = true;
                }
            }

            dataGridView1.DataSource = query.ToList();
        }

        private void PrioritesBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (PrioritesBox.SelectedIndex)
            {
                case 0:
                    DataRefresh(); break;
                case 1:
                    PrioritesData("Low"); break;
                case 2:
                    PrioritesData("Medium"); break;
                case 3:
                    PrioritesData("High"); break;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTasks();
        }

        private void NextBtn_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadTasks();
            }
        }

        private void PreviousBtn_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadTasks();
            }
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            // Highlight the overdue tasks status in the datagrid view table
            var row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["DueDate"].Value != null && row.Cells["Status"].Value.ToString() != "Complete")
            {
                DateTime dueDate = Convert.ToDateTime(row.Cells["DueDate"].Value);
                if (dueDate < DateTime.Now)
                {
                    row.Cells["Status"].Style.BackColor = Color.LightCoral;
                }
            }
            // Highlight Completed tasks status before the due date in the datagrid view table
            if (row.Cells["DueDate"].Value != null && row.Cells["Status"].Value.ToString() == "Complete")
            {
                DateTime dueDate = Convert.ToDateTime(row.Cells["DueDate"].Value);
                if (dueDate >= DateTime.Now)
                {
                    row.Cells["Status"].Style.BackColor = ColorTranslator.FromHtml("#27AE60");
                }
            }
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportReportToExcel();
        }

        private void overdueTasksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckOverdueTasks();
        }

        private void averageTaskCompletionTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var context = new TaskManagementContext())
            {
                var completedTasks = context.TaskItems
                    .Where(t => t.Status == Models.TaskStatus.Complete && t.CompletedAt != null)
                    .ToList();

                if (completedTasks.Any())
                {
                    var averageTime = completedTasks.Average(t =>
                        (t.CompletedAt.Value - t.CreatedAt).TotalHours);

                    MessageBox.Show($"Average task completion time: {averageTime:F2} hours");
                }
                else
                {
                    MessageBox.Show("No completed tasks found.");
                }
            }
        }
        
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
