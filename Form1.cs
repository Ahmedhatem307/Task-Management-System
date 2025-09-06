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
            if (numberOfTasks <= 10)
            {
                NextBtn.Visible = false;
                PreviousBtn.Visible = false;
            }
            else
            {
                NextBtn.Visible = true;
                PreviousBtn.Visible = true;
            }
        }
        private void DataRefresh()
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
            }).ToList();
            numberOfTasks = data.Count;
            toolStripStatusLabel1.Text = $"Number of Tasks: {numberOfTasks}";
            dataGridView1.DataSource = data;
            dataGridView1.Columns[0].Visible = false;
            PaginateBtns();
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
            pageSize = int.Parse(PageCount.Text);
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
                    Category = t.Category.Name
                }).ToList();

            dataGridView1.DataSource = tasks;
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
        private void button1_Click(object sender, EventArgs e)
        {
            AddItemForm addItemForm = new AddItemForm();
            addItemForm.ShowDialog();
            DataRefresh();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(["All", "Pending", "In Progress", "Completed"]);
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            PrioritesBox.Items.AddRange(["All Priorites", "Low", "Medium", "High"]);
            PrioritesBox.SelectedIndex = 0;
            PrioritesBox.DropDownStyle = ComboBoxStyle.DropDownList;

            PageCount.Items.AddRange([1, 3, 5, 10]);
            PageCount.SelectedIndex = 3;
            PageCount.DropDownStyle = ComboBoxStyle.DropDownList;


            DataRefresh();


            LoadTasks();
            PaginateBtns();
            CheckOverdueTasks();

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
                    DataRefresh();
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
                DataRefresh();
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

        private void button1_Click_1(object sender, EventArgs e)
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
            // Highlight the overdue tasks in the datagrid view table
            var row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["DueDate"].Value != null && row.Cells["Status"].Value.ToString() != "Complete")
            {
                DateTime dueDate = Convert.ToDateTime(row.Cells["DueDate"].Value);
                if (dueDate < DateTime.Now)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
        }
    }
}
