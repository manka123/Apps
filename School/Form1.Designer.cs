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
            BirthDateBox = new DateTimePicker();
            CountryBox = new ComboBox();
            Navigation = new Panel();
            StatusBox = new RichTextBox();
            SaveButton = new Button();
            NewButton = new Button();
            DeleteButton = new Button();
            dataGridView1 = new DataGridView();
            FemaleBox = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            Photo = new PictureBox();
            label3 = new Label();
            openFileDialog1 = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveFileDialog1 = new SaveFileDialog();
            Navigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Photo).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(71, 72);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(134, 23);
            NameTextBox.TabIndex = 0;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(71, 38);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(134, 23);
            IdTextBox.TabIndex = 1;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(9, 43);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(17, 15);
            IdLabel.TabIndex = 2;
            IdLabel.Text = "Id";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(9, 75);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(39, 15);
            NameLabel.TabIndex = 3;
            NameLabel.Text = "Name";
            // 
            // MaleBox
            // 
            MaleBox.AutoSize = true;
            MaleBox.Location = new Point(95, 110);
            MaleBox.Name = "MaleBox";
            MaleBox.Size = new Size(15, 14);
            MaleBox.TabIndex = 4;
            MaleBox.UseVisualStyleBackColor = true;
            // 
            // GenderLabel
            // 
            GenderLabel.AutoSize = true;
            GenderLabel.Location = new Point(9, 110);
            GenderLabel.Name = "GenderLabel";
            GenderLabel.Size = new Size(45, 15);
            GenderLabel.TabIndex = 5;
            GenderLabel.Text = "Gender";
            // 
            // BirthDateLabel
            // 
            BirthDateLabel.AutoSize = true;
            BirthDateLabel.Location = new Point(9, 142);
            BirthDateLabel.Name = "BirthDateLabel";
            BirthDateLabel.Size = new Size(56, 15);
            BirthDateLabel.TabIndex = 7;
            BirthDateLabel.Text = "BirthDate";
            // 
            // CountryLabel
            // 
            CountryLabel.AutoSize = true;
            CountryLabel.Location = new Point(9, 177);
            CountryLabel.Name = "CountryLabel";
            CountryLabel.Size = new Size(50, 15);
            CountryLabel.TabIndex = 9;
            CountryLabel.Text = "Country";
            // 
            // BackButton
            // 
            BackButton.Location = new Point(14, 12);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(42, 39);
            BackButton.TabIndex = 12;
            BackButton.Text = "B";
            BackButton.UseVisualStyleBackColor = true;
            // 
            // ForButton
            // 
            ForButton.Location = new Point(270, 11);
            ForButton.Name = "ForButton";
            ForButton.Size = new Size(42, 39);
            ForButton.TabIndex = 13;
            ForButton.Text = "F";
            ForButton.UseVisualStyleBackColor = true;
            // 
            // EndButton
            // 
            EndButton.Location = new Point(318, 11);
            EndButton.Name = "EndButton";
            EndButton.Size = new Size(42, 39);
            EndButton.TabIndex = 14;
            EndButton.Text = "E";
            EndButton.UseVisualStyleBackColor = true;
            // 
            // StartButton
            // 
            StartButton.Location = new Point(72, 11);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(42, 39);
            StartButton.TabIndex = 15;
            StartButton.Text = "S";
            StartButton.UseVisualStyleBackColor = true;
            // 
            // BirthDateBox
            // 
            BirthDateBox.Location = new Point(71, 136);
            BirthDateBox.Name = "BirthDateBox";
            BirthDateBox.Size = new Size(134, 23);
            BirthDateBox.TabIndex = 16;
            // 
            // CountryBox
            // 
            CountryBox.FormattingEnabled = true;
            CountryBox.Location = new Point(71, 174);
            CountryBox.Name = "CountryBox";
            CountryBox.Size = new Size(134, 23);
            CountryBox.TabIndex = 17;
            // 
            // Navigation
            // 
            Navigation.Controls.Add(StatusBox);
            Navigation.Controls.Add(StartButton);
            Navigation.Controls.Add(BackButton);
            Navigation.Controls.Add(EndButton);
            Navigation.Controls.Add(ForButton);
            Navigation.Controls.Add(SaveButton);
            Navigation.Controls.Add(NewButton);
            Navigation.Controls.Add(DeleteButton);
            Navigation.Location = new Point(9, 213);
            Navigation.Name = "Navigation";
            Navigation.Size = new Size(375, 117);
            Navigation.TabIndex = 18;
            Navigation.Paint += panel1_Paint;
            // 
            // StatusBox
            // 
            StatusBox.Location = new Point(135, 12);
            StatusBox.Name = "StatusBox";
            StatusBox.Size = new Size(124, 35);
            StatusBox.TabIndex = 17;
            StatusBox.Text = "";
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
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(390, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(226, 303);
            dataGridView1.TabIndex = 22;
            // 
            // FemaleBox
            // 
            FemaleBox.AutoSize = true;
            FemaleBox.Location = new Point(152, 109);
            FemaleBox.Name = "FemaleBox";
            FemaleBox.Size = new Size(15, 14);
            FemaleBox.TabIndex = 23;
            FemaleBox.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 109);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 24;
            label1.Text = "M";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(173, 109);
            label2.Name = "label2";
            label2.Size = new Size(13, 15);
            label2.TabIndex = 25;
            label2.Text = "F";
            // 
            // Photo
            // 
            Photo.Location = new Point(223, 57);
            Photo.Name = "Photo";
            Photo.Size = new Size(155, 143);
            Photo.TabIndex = 26;
            Photo.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(223, 38);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 27;
            label3.Text = "Photo";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(622, 24);
            menuStrip1.TabIndex = 28;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(103, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // School
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(622, 341);
            Controls.Add(label3);
            Controls.Add(Photo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(FemaleBox);
            Controls.Add(dataGridView1);
            Controls.Add(Navigation);
            Controls.Add(CountryBox);
            Controls.Add(BirthDateBox);
            Controls.Add(CountryLabel);
            Controls.Add(BirthDateLabel);
            Controls.Add(GenderLabel);
            Controls.Add(MaleBox);
            Controls.Add(NameLabel);
            Controls.Add(IdLabel);
            Controls.Add(IdTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "School";
            Text = "School";
            Load += Form1_Load;
            Navigation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Photo).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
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
        private DateTimePicker BirthDateBox;
        private ComboBox CountryBox;
        private Panel Navigation;
        private Button NewButton;
        private Button DeleteButton;
        private Button SaveButton;
        private DataGridView dataGridView1;
        private CheckBox FemaleBox;
        private Label label1;
        private Label label2;
        private RichTextBox StatusBox;
        private PictureBox Photo;
        private Label label3;
        private OpenFileDialog openFileDialog1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private SaveFileDialog saveFileDialog1;
    }
}
