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
    public partial class AddItemForm : Form
    {
        TaskManagementContext context = new TaskManagementContext();
        public AddItemForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddItemForm_Load(object sender, EventArgs e)
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Add("Pending");
            comboBox1.Items.Add("In Progress");

            var categories = context.Categories.Select(s => s.Name).ToArray();
            comboBox2.Items.AddRange(categories);
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            

            panel1.Location = new Point(
                (this.ClientSize.Width - panel1.Width) / 2,
                (this.ClientSize.Height - panel1.Height) / 2
            );
            panel1.Anchor = AnchorStyles.None;
            
        }

        private void SaveItem_Click(object sender, EventArgs e)
        {
            TaskItem newTask = new TaskItem();

            newTask.Title = textBox1.Text;
            newTask.Description = richTextBox1.Text;
            newTask.DueDate = dateTimePicker1.Value.Date;

            if (radioButton1.Checked)
                newTask.Priority = "Low";
            if (radioButton2.Checked)
                newTask.Priority = "Medium";
            if (radioButton3.Checked)
                newTask.Priority = "High";

            switch(comboBox1.SelectedIndex)
            {
                case 0:
                    newTask.Status = Models.TaskStatus.Pending;
                    break;
                case 1:
                    newTask.Status = Models.TaskStatus.InProgress;
                    break;
                case 2:
                    newTask.Status = Models.TaskStatus.Complete;
                    break;
            }
            newTask.UserId = 1;

            var category = context.Categories.FirstOrDefault(c => c.Name == comboBox2.SelectedItem);
            newTask.CategoryId = category.Id;

            context.TaskItems.Add(newTask);
            context.SaveChanges();
            this.Close();
        }


    }
}
