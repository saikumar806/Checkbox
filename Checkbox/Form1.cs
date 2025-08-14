using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Checkbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void chkReading_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReading.Checked == true)
            {
                MessageBox.Show(textBox1.Text + " Hobbies is" + chkReading.Text);
            }
        }

        private void chkBrowsing_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBrowsing.Checked == true)
            {
                MessageBox.Show(textBox1.Text + " Hobbies is " + chkBrowsing.Text);
            }
        }

        private void chkGardening_CheckedChanged(object sender, EventArgs e)
        {
            if(chkGardening.Checked == true)
            {
                MessageBox.Show(textBox1.Text+" HObbies is "+ chkGardening.Text);
            }
        }
    }
}
