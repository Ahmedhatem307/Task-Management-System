using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Task_Management_System.Models;

namespace Task_Management_System.Forms
{
    public partial class EditItemForm : Form
    {
        public TaskItem SelectedItem { get; set; }
        public TaskManagementContext context = new TaskManagementContext();

        public EditItemForm()
        {
            InitializeComponent();
        }

        private void EditItemForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = SelectedItem.Title;
            richTextBox1.Text = SelectedItem.Description;
            dateTimePicker1.Value = SelectedItem.DueDate.Value;
            comboBox1.Items.Add("Pending");
            comboBox1.Items.Add("In Progress");
            comboBox1.Items.Add("Completed");
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            
            switch(SelectedItem.Priority)
            {
                case "Low":
                    radioButton1.Checked = true;
                    break;
                case "Medium":
                    radioButton2.Checked = true;
                    break;
                case "High":
                    radioButton3.Checked = true;
                    break;
            }

            switch(SelectedItem.Status)
            {
                case Models.TaskStatus.Pending:
                    comboBox1.SelectedIndex = 0;
                    break;
                case Models.TaskStatus.InProgress:
                    comboBox1.SelectedIndex = 1;
                    break;
                case Models.TaskStatus.Complete:
                    comboBox1.SelectedIndex = 2;
                    break;
            }

            // Fill the categories combobox
            comboBox2.Items.AddRange(context.Categories.Select(s => s.Name).ToArray());
            var item = context.Categories.Find(SelectedItem.CategoryId);
            comboBox2.SelectedItem = item.Name;

            
        }
    }
}
