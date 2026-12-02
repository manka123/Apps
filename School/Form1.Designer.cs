namespace School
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
            NameTextBox = new TextBox();
            IdTextBox = new TextBox();
            IdLabel = new Label();
            NameLabel = new Label();
            GenderBox = new CheckBox();
            GenderLabel = new Label();
            BirthDateLabel = new Label();
            CountryLabel = new Label();
            StatusLabel = new Label();
            BackButton = new Button();
            ForButton = new Button();
            EndButton = new Button();
            StartButton = new Button();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            panel1 = new Panel();
            NewButton = new Button();
            DeleteButton = new Button();
            SaveButton = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(74, 38);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(134, 23);
            NameTextBox.TabIndex = 0;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(74, 4);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(134, 23);
            IdTextBox.TabIndex = 1;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(12, 9);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(17, 15);
            IdLabel.TabIndex = 2;
            IdLabel.Text = "Id";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(12, 41);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(39, 15);
            NameLabel.TabIndex = 3;
            NameLabel.Text = "Name";
            // 
            // GenderBox
            // 
            GenderBox.AutoSize = true;
            GenderBox.Location = new Point(74, 77);
            GenderBox.Name = "GenderBox";
            GenderBox.Size = new Size(15, 14);
            GenderBox.TabIndex = 4;
            GenderBox.UseVisualStyleBackColor = true;
            // 
            // GenderLabel
            // 
            GenderLabel.AutoSize = true;
            GenderLabel.Location = new Point(12, 76);
            GenderLabel.Name = "GenderLabel";
            GenderLabel.Size = new Size(45, 15);
            GenderLabel.TabIndex = 5;
            GenderLabel.Text = "Gender";
            // 
            // BirthDateLabel
            // 
            BirthDateLabel.AutoSize = true;
            BirthDateLabel.Location = new Point(12, 108);
            BirthDateLabel.Name = "BirthDateLabel";
            BirthDateLabel.Size = new Size(56, 15);
            BirthDateLabel.TabIndex = 7;
            BirthDateLabel.Text = "BirthDate";
            // 
            // CountryLabel
            // 
            CountryLabel.AutoSize = true;
            CountryLabel.Location = new Point(12, 143);
            CountryLabel.Name = "CountryLabel";
            CountryLabel.Size = new Size(50, 15);
            CountryLabel.TabIndex = 9;
            CountryLabel.Text = "Country";
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Location = new Point(72, 16);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(76, 15);
            StatusLabel.TabIndex = 11;
            StatusLabel.Text = "Status/Status";
            // 
            // BackButton
            // 
            BackButton.Location = new Point(38, 12);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(28, 22);
            BackButton.TabIndex = 12;
            BackButton.Text = "B";
            BackButton.UseVisualStyleBackColor = true;
            // 
            // ForButton
            // 
            ForButton.Location = new Point(154, 12);
            ForButton.Name = "ForButton";
            ForButton.Size = new Size(28, 22);
            ForButton.TabIndex = 13;
            ForButton.Text = "F";
            ForButton.UseVisualStyleBackColor = true;
            // 
            // EndButton
            // 
            EndButton.Location = new Point(188, 12);
            EndButton.Name = "EndButton";
            EndButton.Size = new Size(28, 22);
            EndButton.TabIndex = 14;
            EndButton.Text = "E";
            EndButton.UseVisualStyleBackColor = true;
            // 
            // StartButton
            // 
            StartButton.Location = new Point(4, 12);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(28, 22);
            StartButton.TabIndex = 15;
            StartButton.Text = "S";
            StartButton.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(74, 102);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(134, 23);
            dateTimePicker1.TabIndex = 16;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(74, 140);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(134, 23);
            comboBox1.TabIndex = 17;
            // 
            // panel1
            // 
            panel1.Controls.Add(StartButton);
            panel1.Controls.Add(BackButton);
            panel1.Controls.Add(StatusLabel);
            panel1.Controls.Add(EndButton);
            panel1.Controls.Add(ForButton);
            panel1.Location = new Point(12, 182);
            panel1.Name = "panel1";
            panel1.Size = new Size(219, 46);
            panel1.TabIndex = 18;
            panel1.Paint += panel1_Paint;
            // 
            // NewButton
            // 
            NewButton.Location = new Point(12, 246);
            NewButton.Name = "NewButton";
            NewButton.Size = new Size(66, 40);
            NewButton.TabIndex = 19;
            NewButton.Text = "New";
            NewButton.UseVisualStyleBackColor = true;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(84, 246);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(65, 40);
            DeleteButton.TabIndex = 20;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(155, 246);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(73, 40);
            SaveButton.TabIndex = 21;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(491, 298);
            Controls.Add(SaveButton);
            Controls.Add(DeleteButton);
            Controls.Add(NewButton);
            Controls.Add(panel1);
            Controls.Add(comboBox1);
            Controls.Add(dateTimePicker1);
            Controls.Add(CountryLabel);
            Controls.Add(BirthDateLabel);
            Controls.Add(GenderLabel);
            Controls.Add(GenderBox);
            Controls.Add(NameLabel);
            Controls.Add(IdLabel);
            Controls.Add(IdTextBox);
            Controls.Add(NameTextBox);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameTextBox;
        private TextBox IdTextBox;
        private Label IdLabel;
        private Label NameLabel;
        private CheckBox GenderBox;
        private Label GenderLabel;
        private ListBox listBox1;
        private Label BirthDateLabel;
        private Label CountryLabel;
        private Label StatusLabel;
        private Button BackButton;
        private Button ForButton;
        private Button EndButton;
        private Button StartButton;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Panel panel1;
        private Button NewButton;
        private Button DeleteButton;
        private Button SaveButton;
    }
}
