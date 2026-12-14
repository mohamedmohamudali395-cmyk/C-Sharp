using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Result_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // reading three marks
                // create a variable to store marks
                double programming, database, networking;

                // convert string into double using Parse method
                programming = double.Parse(txtProgramming.Text);
                database = double.Parse(txtDatabase.Text);
                networking = double.Parse(txtNetworking.Text);

                // Reading student name
                // creating variable to store (fullname)
                string fullName;
                fullName = txtStudentName.Text.Trim();

                // checking fullname is empty
                if (fullName == "")
                {
                    MessageBox.Show("Fadlan soo gali magacaada");
                    return;
                }

                // Check if the student name contains numbers.
                // Reject the name if it contains any numbers.
                if (fullName.Any(char.IsDigit))
                {
                    MessageBox.Show("Fullname is not allowed numbers");
                    return;
                }

                // Check if the first letter is uppercase
                if (!char.IsUpper(fullName[0]))
                {
                    MessageBox.Show("First letter must be uppercase");
                    return;
                }

                // Check if the student name contains at least 12 characters.
                // Reject the name if it contains fewer than 12 characters.
                if (fullName.Length < 12)
                {
                    MessageBox.Show("Please insert fullname");
                    return;
                }

                // Check marks are between 1 and 100
                if (!validatemarks(programming, database, networking))
                {
                    MessageBox.Show("Marks input between (1 ilaa 100)");
                    return;
                }

                // calling the sum function
                double sumsmarks;
                sumsmarks = Sum(programming, database, networking);

                // Display the label
                lblTotal.Text = sumsmarks.ToString();

                // calling the function - average
                double Avg;
                Avg = Average(sumsmarks);

                // display the results using label
                lblAverage.Text = Avg.ToString("F2");

                // calling function grades
                string gradess;
                gradess = grades(Avg);
                lblGrade.Text = gradess;

                // calling function status
                string statusText;
                statusText = status(Avg);
                lblStatus.Text = statusText;
            }
            catch (FormatException)
            {
                MessageBox.Show("Marks-ka geli tiro ahaan.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // create function to calculate average marks
        public double Average(double total)
        {
            // create local variable to store average
            double avg;
            avg = total / 3;
            return avg;
        }

        // Create function used to validate marks
        public bool validatemarks(double p, double d, double n)
        {
            if (p < 1 || p > 100 || d < 1 || d > 100 || n < 1 || n > 100)
            {
                return false;
            }

            return true;
        }

        // create function used to calculate the sum
        public double Sum(double p, double d, double n)
        {
            // create local variable used for marks
            double sum = p + d + n;
            return sum;
        }

        // create function using grades
        public string grades(double grade)
        {
            if (grade >= 90)
            {
                return "A";
            }
            else if (grade >= 80)
            {
                return "B";
            }
            else
            {
                return "Fail";
            }
        }

        // create function to show student status
        public string status(double mark)
        {
            if (mark >= 50)
            {
                return "Pass";
            }
            else
            {
                return "Fail";
            }
        }
    }
}