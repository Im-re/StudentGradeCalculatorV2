namespace StudentGradeCalculatorV2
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
            Calculate = new Button();
            Grade1 = new TextBox();
            Grade2 = new TextBox();
            Grade3 = new TextBox();
            Result = new TextBox();
            Avarage = new TextBox();
            SuspendLayout();
            // 
            // Calculate
            // 
            Calculate.Location = new Point(144, 207);
            Calculate.Name = "Calculate";
            Calculate.Size = new Size(82, 29);
            Calculate.TabIndex = 0;
            Calculate.Text = "Calculate";
            Calculate.UseVisualStyleBackColor = true;
            Calculate.Click += Calculate_Click;
            // 
            // Grade1
            // 
            Grade1.BorderStyle = BorderStyle.FixedSingle;
            Grade1.Location = new Point(32, 27);
            Grade1.Name = "Grade1";
            Grade1.Size = new Size(40, 23);
            Grade1.TabIndex = 1;
            // 
            // Grade2
            // 
            Grade2.BorderStyle = BorderStyle.FixedSingle;
            Grade2.Location = new Point(167, 27);
            Grade2.Name = "Grade2";
            Grade2.Size = new Size(40, 23);
            Grade2.TabIndex = 2;
            // 
            // Grade3
            // 
            Grade3.BorderStyle = BorderStyle.FixedSingle;
            Grade3.Location = new Point(311, 27);
            Grade3.Name = "Grade3";
            Grade3.Size = new Size(40, 23);
            Grade3.TabIndex = 3;
            // 
            // Result
            // 
            Result.BorderStyle = BorderStyle.FixedSingle;
            Result.Location = new Point(135, 97);
            Result.Name = "Result";
            Result.Size = new Size(100, 23);
            Result.TabIndex = 4;
            // 
            // Avarage
            // 
            Avarage.BorderStyle = BorderStyle.FixedSingle;
            Avarage.Location = new Point(135, 126);
            Avarage.Name = "Avarage";
            Avarage.Size = new Size(100, 23);
            Avarage.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(384, 261);
            Controls.Add(Avarage);
            Controls.Add(Result);
            Controls.Add(Grade3);
            Controls.Add(Grade2);
            Controls.Add(Grade1);
            Controls.Add(Calculate);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Calculate;
        private TextBox Grade1;
        private TextBox Grade2;
        private TextBox Grade3;
        private TextBox Result;
        private TextBox Avarage;
    }
}
