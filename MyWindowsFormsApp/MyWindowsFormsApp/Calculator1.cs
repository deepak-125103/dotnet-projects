using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyWindowsFormsApp
{
    public partial class Calculator1 : Form
    {
        public Calculator1()
        {
            InitializeComponent();
        }

        private void Calculator1_Load(object sender, EventArgs e)
        {
            int n1, n2;
            Button btn = (Button)sender;

            string output = btn.Text;

            n1 = Convert.ToInt32(OutPutBox.Text);
            n2 = Convert.ToInt32(OutPutBox.Text);
        }
    }
}
