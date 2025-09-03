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
                s.Title,
                s.DueDate,
                s.Description,
                s.Priority,
                s.Status,
                s.Category.Name,
            }).ToList();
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
        }
    }
}
