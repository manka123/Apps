
namespace Apps
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.input = new System.Windows.Forms.TextBox();
            this.clear = new System.Windows.Forms.Button();
            this.one = new System.Windows.Forms.Button();
            this.two = new System.Windows.Forms.Button();
            this.three = new System.Windows.Forms.Button();
            this.four = new System.Windows.Forms.Button();
            this.five = new System.Windows.Forms.Button();
            this.six = new System.Windows.Forms.Button();
            this.seven = new System.Windows.Forms.Button();
            this.eight = new System.Windows.Forms.Button();
            this.nine = new System.Windows.Forms.Button();
            this.zero = new System.Windows.Forms.Button();
            this.multiply = new System.Windows.Forms.Button();
            this.divide = new System.Windows.Forms.Button();
            this.minus = new System.Windows.Forms.Button();
            this.plus = new System.Windows.Forms.Button();
            this.result = new System.Windows.Forms.Button();
            this.coma = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // input
            // 
            this.input.Location = new System.Drawing.Point(12, 12);
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(199, 20);
            this.input.TabIndex = 0;
            // 
            // clear
            // 
            this.clear.Location = new System.Drawing.Point(12, 49);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(35, 23);
            this.clear.TabIndex = 1;
            this.clear.Text = "C";
            this.clear.UseVisualStyleBackColor = true;
            this.clear.MouseClick += new System.Windows.Forms.MouseEventHandler(this.clearclick);
            // 
            // one
            // 
            this.one.Location = new System.Drawing.Point(12, 78);
            this.one.Name = "one";
            this.one.Size = new System.Drawing.Size(35, 23);
            this.one.TabIndex = 2;
            this.one.Text = "1";
            this.one.UseVisualStyleBackColor = true;
            this.one.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // two
            // 
            this.two.Location = new System.Drawing.Point(53, 78);
            this.two.Name = "two";
            this.two.Size = new System.Drawing.Size(35, 23);
            this.two.TabIndex = 3;
            this.two.Text = "2";
            this.two.UseVisualStyleBackColor = true;
            this.two.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // three
            // 
            this.three.Location = new System.Drawing.Point(94, 78);
            this.three.Name = "three";
            this.three.Size = new System.Drawing.Size(35, 23);
            this.three.TabIndex = 4;
            this.three.Text = "3";
            this.three.UseVisualStyleBackColor = true;
            this.three.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // four
            // 
            this.four.Location = new System.Drawing.Point(135, 78);
            this.four.Name = "four";
            this.four.Size = new System.Drawing.Size(35, 23);
            this.four.TabIndex = 5;
            this.four.Text = "4";
            this.four.UseVisualStyleBackColor = true;
            this.four.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // five
            // 
            this.five.Location = new System.Drawing.Point(12, 107);
            this.five.Name = "five";
            this.five.Size = new System.Drawing.Size(35, 23);
            this.five.TabIndex = 6;
            this.five.Text = "5";
            this.five.UseVisualStyleBackColor = true;
            this.five.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // six
            // 
            this.six.Location = new System.Drawing.Point(53, 107);
            this.six.Name = "six";
            this.six.Size = new System.Drawing.Size(35, 23);
            this.six.TabIndex = 7;
            this.six.Text = "6";
            this.six.UseVisualStyleBackColor = true;
            this.six.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // seven
            // 
            this.seven.Location = new System.Drawing.Point(94, 107);
            this.seven.Name = "seven";
            this.seven.Size = new System.Drawing.Size(35, 23);
            this.seven.TabIndex = 8;
            this.seven.Text = "7";
            this.seven.UseVisualStyleBackColor = true;
            this.seven.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // eight
            // 
            this.eight.Location = new System.Drawing.Point(135, 107);
            this.eight.Name = "eight";
            this.eight.Size = new System.Drawing.Size(35, 23);
            this.eight.TabIndex = 9;
            this.eight.Text = "8";
            this.eight.UseVisualStyleBackColor = true;
            this.eight.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // nine
            // 
            this.nine.Location = new System.Drawing.Point(12, 136);
            this.nine.Name = "nine";
            this.nine.Size = new System.Drawing.Size(35, 23);
            this.nine.TabIndex = 10;
            this.nine.Text = "9";
            this.nine.UseVisualStyleBackColor = true;
            this.nine.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // zero
            // 
            this.zero.Location = new System.Drawing.Point(53, 136);
            this.zero.Name = "zero";
            this.zero.Size = new System.Drawing.Size(35, 23);
            this.zero.TabIndex = 11;
            this.zero.Text = "0";
            this.zero.UseVisualStyleBackColor = true;
            this.zero.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // multiply
            // 
            this.multiply.Location = new System.Drawing.Point(176, 78);
            this.multiply.Name = "multiply";
            this.multiply.Size = new System.Drawing.Size(35, 23);
            this.multiply.TabIndex = 12;
            this.multiply.Text = "*";
            this.multiply.UseVisualStyleBackColor = true;
            this.multiply.MouseClick += new System.Windows.Forms.MouseEventHandler(this.operatorclick);
            // 
            // divide
            // 
            this.divide.Location = new System.Drawing.Point(176, 49);
            this.divide.Name = "divide";
            this.divide.Size = new System.Drawing.Size(35, 23);
            this.divide.TabIndex = 13;
            this.divide.Text = "/";
            this.divide.UseVisualStyleBackColor = true;
            this.divide.MouseClick += new System.Windows.Forms.MouseEventHandler(this.operatorclick);
            // 
            // minus
            // 
            this.minus.Location = new System.Drawing.Point(176, 107);
            this.minus.Name = "minus";
            this.minus.Size = new System.Drawing.Size(35, 23);
            this.minus.TabIndex = 14;
            this.minus.Text = "-";
            this.minus.UseVisualStyleBackColor = true;
            this.minus.MouseClick += new System.Windows.Forms.MouseEventHandler(this.operatorclick);
            // 
            // plus
            // 
            this.plus.Location = new System.Drawing.Point(176, 136);
            this.plus.Name = "plus";
            this.plus.Size = new System.Drawing.Size(35, 23);
            this.plus.TabIndex = 15;
            this.plus.Text = "+";
            this.plus.UseVisualStyleBackColor = true;
            this.plus.MouseClick += new System.Windows.Forms.MouseEventHandler(this.operatorclick);
            // 
            // result
            // 
            this.result.Location = new System.Drawing.Point(217, 12);
            this.result.Name = "result";
            this.result.Size = new System.Drawing.Size(54, 147);
            this.result.TabIndex = 16;
            this.result.Text = "=";
            this.result.UseVisualStyleBackColor = true;
            this.result.MouseClick += new System.Windows.Forms.MouseEventHandler(this.equal);
            // 
            // coma
            // 
            this.coma.Location = new System.Drawing.Point(94, 136);
            this.coma.Name = "coma";
            this.coma.Size = new System.Drawing.Size(35, 23);
            this.coma.TabIndex = 17;
            this.coma.Text = ",";
            this.coma.UseVisualStyleBackColor = true;
            this.coma.MouseClick += new System.Windows.Forms.MouseEventHandler(this.digitclick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(276, 173);
            this.Controls.Add(this.coma);
            this.Controls.Add(this.result);
            this.Controls.Add(this.plus);
            this.Controls.Add(this.minus);
            this.Controls.Add(this.divide);
            this.Controls.Add(this.multiply);
            this.Controls.Add(this.zero);
            this.Controls.Add(this.nine);
            this.Controls.Add(this.eight);
            this.Controls.Add(this.seven);
            this.Controls.Add(this.six);
            this.Controls.Add(this.five);
            this.Controls.Add(this.four);
            this.Controls.Add(this.three);
            this.Controls.Add(this.two);
            this.Controls.Add(this.one);
            this.Controls.Add(this.clear);
            this.Controls.Add(this.input);
            this.Name = "Form1";
            this.Text = "Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox input;
        private System.Windows.Forms.Button clear;
        private System.Windows.Forms.Button one;
        private System.Windows.Forms.Button two;
        private System.Windows.Forms.Button three;
        private System.Windows.Forms.Button four;
        private System.Windows.Forms.Button five;
        private System.Windows.Forms.Button six;
        private System.Windows.Forms.Button seven;
        private System.Windows.Forms.Button eight;
        private System.Windows.Forms.Button nine;
        private System.Windows.Forms.Button zero;
        private System.Windows.Forms.Button multiply;
        private System.Windows.Forms.Button divide;
        private System.Windows.Forms.Button minus;
        private System.Windows.Forms.Button plus;
        private System.Windows.Forms.Button result;
        private System.Windows.Forms.Button coma;
    }
}

