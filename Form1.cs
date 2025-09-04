using Task_Management_System.Forms;
using Task_Management_System.Models;

namespace Task_Management_System
{
    public partial class Form1 : Form
    {
        TaskManagementContext context = new TaskManagementContext();
        public Form1()
        {
            InitializeComponent();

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
            dataGridView1.DataSource = data;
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
        private void button1_Click(object sender, EventArgs e)
        {
            AddItemForm addItemForm = new AddItemForm();
            addItemForm.ShowDialog();
            DataRefresh();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataRefresh();
            comboBox1.Items.AddRange(["All", "Pending", "In Progress", "Completed"]);
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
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
    }
}
