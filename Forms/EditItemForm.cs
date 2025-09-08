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
        public DateTime SelectedItemCreationTime { get; set; }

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
            SelectedItemCreationTime = SelectedItem.CreatedAt;

            switch (SelectedItem.Priority)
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

            switch (SelectedItem.Status)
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

        private void SaveItem_Click(object sender, EventArgs e)
        {
            TaskItem EditedItem = new TaskItem();
            EditedItem.Id = SelectedItem.Id;
            EditedItem.Title = textBox1.Text;
            EditedItem.Description = richTextBox1.Text;
            EditedItem.UserId = 1;
            EditedItem.DueDate = dateTimePicker1.Value.Date;
            EditedItem.CreatedAt = SelectedItemCreationTime;

            if (radioButton1.Checked)
                EditedItem.Priority = "Low";
            if (radioButton2.Checked)
                EditedItem.Priority = "Medium";
            if (radioButton3.Checked)
                EditedItem.Priority = "High";

            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    EditedItem.Status = Models.TaskStatus.Pending; break;
                case 1:
                    EditedItem.Status = Models.TaskStatus.InProgress; break;
                case 2:
                    EditedItem.Status = Models.TaskStatus.Complete;
                    EditedItem.CompletedAt = DateTime.Now;
                    break;
            }

            var category = context.Categories.FirstOrDefault(c => c.Name == comboBox2.SelectedItem);
            EditedItem.CategoryId = category.Id;

            context.TaskItems.Update(EditedItem);
            context.SaveChanges();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
