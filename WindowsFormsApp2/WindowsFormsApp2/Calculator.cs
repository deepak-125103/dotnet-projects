using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.Repos;
using WindowsFormsApp2.Repos.Interfaces;

namespace WindowsFormsApp2
{
    public partial class Calculator : Form
    {

        private readonly IDistrictRepo districtRepo;
        private readonly DistrictRepo city;
        public Calculator()
        {
            InitializeComponent();
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            
            string output = btn.Text;
            var distrits = districtRepo.GetAllDistricts(5);
            var distr = city.GetAllDistricts(5);
            if (output == "=")
            {
                var result = new DataTable().Compute(OutPutBox.Text, null);
                OutPutBox.Text = result.ToString();
            }
            else if (output == "C")
            {
                OutPutBox.Text = "";
            }
            else if (output == "CE")
            {
                if (OutPutBox.Text.Length > 0)
                { 
                    OutPutBox.Text = OutPutBox.Text.Remove(OutPutBox.Text.Length - 1);
                }
            }
            else if(output == ".")
            {
                 if(!OutPutBox.Text.EndsWith("."))
                 {
                     OutPutBox.Text += output;
                }
            }
            else
            {
                OutPutBox.Text += output;
            }
        }

        private void Calculator_Load(object sender, EventArgs e)
        {

        }
    }
}
