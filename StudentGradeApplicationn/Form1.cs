using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplicationn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ave_Click(object sender, EventArgs e)
        {
            double eng = Convert.ToDouble(txtEnglish.Text);
            double math = Convert.ToDouble(txtMath.Text);
            double sci = Convert.ToDouble(txtScience.Text);
            double fil = Convert.ToDouble(txtFilipino.Text);
            double his = Convert.ToDouble(txtHistory.Text);

            double ave = (eng + math + sci + fil + his) /5 ;

            if (ave >= 75)
            {
                lblResult.Text = "The Student Passed. Average of  " + txtName.Text + " is " + ave;
            }
            else
            {
                lblResult.Text = "The Student Failed. Average of " + txtName.Text + " is " + ave;
            }


            }
        }
    }
