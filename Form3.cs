using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Air_Traffic
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Close_the_Guide1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Next_page1_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
            this.Close();
        }

        private void Exam_Throttle_Scroll(object sender, EventArgs e)
        {
            TrackBar trackBar = (TrackBar)sender;

            if (trackBar == Exam_Throttle)
            {
                double throttle_value = Exam_Throttle.Value;
                Value_Throttle.Text = throttle_value + "%";
            }
            else if (trackBar == Exam_Elecator_Pitch)
            {

                double pitch_value = Exam_Elecator_Pitch.Value;
                Value_Pitch.Text = pitch_value + "%";
            }
        }
    }
}
