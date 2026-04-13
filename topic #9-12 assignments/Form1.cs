using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace topic__9_12_assignments
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        private void txtTemp_TextChanged(object sender, EventArgs e)
        {
            int temperature;
            temperature = int.(txtTemp.Text);
            if (temperature < 0)
            {
                imgIcon.Image = Properties.Resources.freezing;
            }

        }

        private void imgIcon_Click(object sender, EventArgs e)
        {

        }
    }
}
