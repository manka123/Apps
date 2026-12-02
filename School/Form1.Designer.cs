namespace School
{
    partial class School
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
            MaleBox = new CheckBox();
            GenderLabel = new Label();
            BirthDateLabel = new Label();
            CountryLabel = new Label();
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
            dataGridView1 = new DataGridView();
            FemaleBox = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            richTextBox1 = new RichTextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            // MaleBox
            // 
            MaleBox.AutoSize = true;
            MaleBox.Location = new Point(98, 76);
            MaleBox.Name = "MaleBox";
            MaleBox.Size = new Size(15, 14);
            MaleBox.TabIndex = 4;
            MaleBox.UseVisualStyleBackColor = true;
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
            // BackButton
            // 
            BackButton.Location = new Point(72, 10);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(42, 36);
            BackButton.TabIndex = 12;
            BackButton.Text = "B";
            BackButton.UseVisualStyleBackColor = true;
            // 
            // ForButton
            // 
            ForButton.Location = new Point(270, 11);
            ForButton.Name = "ForButton";
            ForButton.Size = new Size(42, 38);
            ForButton.TabIndex = 13;
            ForButton.Text = "F";
            ForButton.UseVisualStyleBackColor = true;
            // 
            // EndButton
            // 
            EndButton.Location = new Point(318, 10);
            EndButton.Name = "EndButton";
            EndButton.Size = new Size(42, 39);
            EndButton.TabIndex = 14;
            EndButton.Text = "E";
            EndButton.UseVisualStyleBackColor = true;
            // 
            // StartButton
            // 
            StartButton.Location = new Point(14, 10);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(42, 36);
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
            panel1.Controls.Add(richTextBox1);
            panel1.Controls.Add(StartButton);
            panel1.Controls.Add(BackButton);
            panel1.Controls.Add(EndButton);
            panel1.Controls.Add(ForButton);
            panel1.Controls.Add(SaveButton);
            panel1.Controls.Add(NewButton);
            panel1.Controls.Add(DeleteButton);
            panel1.Location = new Point(12, 179);
            panel1.Name = "panel1";
            panel1.Size = new Size(375, 117);
            panel1.TabIndex = 18;
            panel1.Paint += panel1_Paint;
            // 
            // NewButton
            // 
            NewButton.Location = new Point(14, 67);
            NewButton.Name = "NewButton";
            NewButton.Size = new Size(100, 40);
            NewButton.TabIndex = 19;
            NewButton.Text = "New";
            NewButton.UseVisualStyleBackColor = true;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(135, 67);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(124, 40);
            DeleteButton.TabIndex = 20;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(270, 67);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(90, 40);
            SaveButton.TabIndex = 21;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(404, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(215, 292);
            dataGridView1.TabIndex = 22;
            // 
            // FemaleBox
            // 
            FemaleBox.AutoSize = true;
            FemaleBox.Location = new Point(155, 75);
            FemaleBox.Name = "FemaleBox";
            FemaleBox.Size = new Size(15, 14);
            FemaleBox.TabIndex = 23;
            FemaleBox.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(74, 75);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 24;
            label1.Text = "M";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(176, 75);
            label2.Name = "label2";
            label2.Size = new Size(13, 15);
            label2.TabIndex = 25;
            label2.Text = "F";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(232, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(155, 138);
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(232, 7);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 27;
            label3.Text = "Photo";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(135, 10);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(124, 39);
            richTextBox1.TabIndex = 17;
            richTextBox1.Text = "";
            // 
            // School
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 304);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(FemaleBox);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(comboBox1);
            Controls.Add(dateTimePicker1);
            Controls.Add(CountryLabel);
            Controls.Add(BirthDateLabel);
            Controls.Add(GenderLabel);
            Controls.Add(MaleBox);
            Controls.Add(NameLabel);
            Controls.Add(IdLabel);
            Controls.Add(IdTextBox);
            Controls.Add(NameTextBox);
            Name = "School";
            Text = "School";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameTextBox;
        private TextBox IdTextBox;
        private Label IdLabel;
        private Label NameLabel;
        private CheckBox MaleBox;
        private Label GenderLabel;
        private ListBox listBox1;
        private Label BirthDateLabel;
        private Label CountryLabel;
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
        private DataGridView dataGridView1;
        private CheckBox FemaleBox;
        private Label label1;
        private Label label2;
        private RichTextBox richTextBox1;
        private PictureBox pictureBox1;
        private Label label3;
    }
}
