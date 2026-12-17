using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentRegistration
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            string studentId = studentIdTextBox.Text.Trim();
            string name = nameTextBox.Text.Trim();

            // Validate the input before creating a student.
            if (string.IsNullOrWhiteSpace(studentId))
            {
                ShowError("Please enter a student ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Please enter a student name.");
                return;
            }

            if (courseComboBox.SelectedIndex == -1)
            {
                ShowError("Please select a course.");
                return;
            }

            // The data is kept in memory only.
            Student student = new Student(studentId, name, courseComboBox.Text);
            feedbackLabel.ForeColor = Color.DarkGreen;
            feedbackLabel.Text = "Saved: " + student.GetSummary();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            studentIdTextBox.Clear();
            nameTextBox.Clear();
            courseComboBox.SelectedIndex = -1;
            feedbackLabel.Text = string.Empty;
            studentIdTextBox.Focus();
        }

        private void ShowError(string message)
        {
            feedbackLabel.ForeColor = Color.Firebrick;
            feedbackLabel.Text = message;
        }
    }
}
