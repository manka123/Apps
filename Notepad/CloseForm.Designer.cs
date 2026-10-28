namespace Notepad
{
    partial class CloseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Savebtn = new System.Windows.Forms.Button();
            this.Closebtn = new System.Windows.Forms.Button();
            this.Cancelbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(90, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(330, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "У вас остались неизмененные сохранения";
            // 
            // Savebtn
            // 
            this.Savebtn.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.Savebtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Savebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Savebtn.Location = new System.Drawing.Point(12, 50);
            this.Savebtn.Name = "Savebtn";
            this.Savebtn.Size = new System.Drawing.Size(100, 44);
            this.Savebtn.TabIndex = 1;
            this.Savebtn.Text = "Сохранить";
            this.Savebtn.UseVisualStyleBackColor = true;
            // 
            // Closebtn
            // 
            this.Closebtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Closebtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Closebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Closebtn.Location = new System.Drawing.Point(188, 50);
            this.Closebtn.Name = "Closebtn";
            this.Closebtn.Size = new System.Drawing.Size(100, 44);
            this.Closebtn.TabIndex = 2;
            this.Closebtn.Text = "Закрыть";
            this.Closebtn.UseVisualStyleBackColor = true;
            // 
            // Cancelbtn
            // 
            this.Cancelbtn.DialogResult = System.Windows.Forms.DialogResult.No;
            this.Cancelbtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Cancelbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Cancelbtn.Location = new System.Drawing.Point(369, 50);
            this.Cancelbtn.Name = "Cancelbtn";
            this.Cancelbtn.Size = new System.Drawing.Size(100, 44);
            this.Cancelbtn.TabIndex = 3;
            this.Cancelbtn.Text = "Отмена";
            this.Cancelbtn.UseVisualStyleBackColor = true;
            // 
            // CloseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(500, 106);
            this.Controls.Add(this.Cancelbtn);
            this.Controls.Add(this.Closebtn);
            this.Controls.Add(this.Savebtn);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "CloseForm";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Savebtn;
        private System.Windows.Forms.Button Closebtn;
        private System.Windows.Forms.Button Cancelbtn;
    }
}