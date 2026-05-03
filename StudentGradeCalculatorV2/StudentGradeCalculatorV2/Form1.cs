namespace StudentGradeCalculatorV2
{
    public partial class Form1 : Form
    {
        TextBox Grade4, Grade5, Grade6;

        public Form1()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Text = "Student Grade Calculator";
            this.Size = new Size(400, 300);

            Grade4 = new TextBox();
            Grade4.Location = new Point(32, 60);
            Grade4.Size = new Size(40, 23);
            Grade4.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(Grade4);
            Grade5 = new TextBox();
            Grade5.Location = new Point(167, 60);
            Grade5.Size = new Size(40, 23);
            Grade5.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(Grade5);
            Grade6 = new TextBox();
            Grade6.Location = new Point(311, 60);
            Grade6.Size = new Size(40, 23);
            Grade6.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(Grade6);
        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            if(double.TryParse(Grade1.Text, out double grade1) && 
                double.TryParse(Grade2.Text,out double grade2) && 
                double.TryParse(Grade3.Text, out double grade3) && 
                double.TryParse(Grade4.Text, out double grade4) && 
                double.TryParse(Grade5.Text, out double grade5) && 
                double.TryParse(Grade6.Text, out double grade6)&& 
                 grade1 >= 0 && grade1 <= 100 &&
                 grade2 >= 0 && grade2 <= 100 &&
                 grade3 >= 0 && grade3 <= 100 &&
                 grade4 >= 0 && grade4 <= 100 &&
                 grade5 >= 0 && grade5 <= 100 &&
                 grade6 >= 0 && grade6 <= 100)
            {
                double average = (grade1 + grade2 + grade3 + grade4 + grade5 + grade6) / 6;
                Avarage.Text = average.ToString("F2");
                if (average >= 90)
                {
                    Result.Text = "A";
                }
                else if (average >= 80)
                {
                    Result.Text = "B";
                }
                else if (average >= 70)
                {
                    Result.Text = "C";
                }
                else if (average >= 60)
                {
                    Result.Text = "D";
                }
                else
                {
                    Result.Text = "F";
                }
            }
            else
            {
                MessageBox.Show("Please enter valid numeric grades in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
