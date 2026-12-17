namespace StudentRegistration
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.studentIdLabel = new System.Windows.Forms.Label();
            this.studentIdTextBox = new System.Windows.Forms.TextBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.courseLabel = new System.Windows.Forms.Label();
            this.courseComboBox = new System.Windows.Forms.ComboBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.feedbackLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.studentIdLabel.Name = "studentIdLabel";
            this.studentIdLabel.Location = new System.Drawing.Point(20, 23);
            this.studentIdLabel.Size = new System.Drawing.Size(100, 23);
            this.studentIdLabel.TabIndex = 0;
            this.studentIdLabel.Text = "Student ID:";
            this.studentIdTextBox.Name = "studentIdTextBox";
            this.studentIdTextBox.Location = new System.Drawing.Point(130, 20);
            this.studentIdTextBox.Size = new System.Drawing.Size(300, 23);
            this.studentIdTextBox.TabIndex = 1;
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Location = new System.Drawing.Point(20, 58);
            this.nameLabel.Size = new System.Drawing.Size(100, 23);
            this.nameLabel.TabIndex = 2;
            this.nameLabel.Text = "Student Name:";
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Location = new System.Drawing.Point(130, 55);
            this.nameTextBox.Size = new System.Drawing.Size(300, 23);
            this.nameTextBox.TabIndex = 3;
            this.courseLabel.Name = "courseLabel";
            this.courseLabel.Location = new System.Drawing.Point(20, 93);
            this.courseLabel.Size = new System.Drawing.Size(100, 23);
            this.courseLabel.TabIndex = 4;
            this.courseLabel.Text = "Course:";
            this.courseComboBox.Name = "courseComboBox";
            this.courseComboBox.Location = new System.Drawing.Point(130, 90);
            this.courseComboBox.Size = new System.Drawing.Size(300, 23);
            this.courseComboBox.TabIndex = 5;
            this.courseComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.courseComboBox.Items.AddRange(new object[] { "BSIT", "BSCS", "BSIS" });
            this.saveButton.Name = "saveButton";
            this.saveButton.Location = new System.Drawing.Point(130, 130);
            this.saveButton.Size = new System.Drawing.Size(90, 32);
            this.saveButton.TabIndex = 6;
            this.saveButton.Text = "Save";
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            this.clearButton.Name = "clearButton";
            this.clearButton.Location = new System.Drawing.Point(230, 130);
            this.clearButton.Size = new System.Drawing.Size(90, 32);
            this.clearButton.TabIndex = 9;
            this.clearButton.Text = "Clear";
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            this.feedbackLabel.Name = "feedbackLabel";
            this.feedbackLabel.Location = new System.Drawing.Point(20, 180);
            this.feedbackLabel.Size = new System.Drawing.Size(420, 50);
            this.feedbackLabel.TabIndex = 10;
            this.feedbackLabel.Text = "";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 250);
            this.Controls.Add(this.studentIdLabel);
            this.Controls.Add(this.studentIdTextBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.courseLabel);
            this.Controls.Add(this.courseComboBox);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.feedbackLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Registration";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label studentIdLabel;
        private System.Windows.Forms.TextBox studentIdTextBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label courseLabel;
        private System.Windows.Forms.ComboBox courseComboBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Label feedbackLabel;
    }
}
