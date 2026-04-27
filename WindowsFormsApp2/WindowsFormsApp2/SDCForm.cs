using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.Models;
using WindowsFormsApp2.Repos;
using WindowsFormsApp2.Repos.Interfaces;

namespace WindowsFormsApp2
{
    public partial class SDCForm : Form
    {
        private ICityRepo cityRepo;//_stateRepo and _districtRepo are fields that hold repository objects used to fetch data (likely from DB or in-memory lists).
        private IStateRepo stateRepo;
        private IDistrictRepo districtRepo;
        bool isStateLoaded = false;//isStateLoaded, isdistrictLoaded, isCityLoaded — flags used to avoid running selection-changed logic while the combos are being populated. (Important: events like SelectedIndexChanged fire when you set DataSource.)
        bool isdistrictLoaded = false;
        bool iscityLoaded = false;  
        public SDCForm()
        {
            InitializeComponent();
            stateRepo = new StateRepo();
            cityRepo = new CityRepo ();
            districtRepo = new DistrictRepo();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void city_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void findcity(object sender, EventArgs e)
        {
            List<City> cities = cityRepo.GetAllCities();
            cmbCity.DataSource = cities;
            cmbCity.DisplayMember = "Name";
            cmbCity.ValueMember = "id";
        }

        private void SDCForm_Load(object sender, EventArgs e)
        {
            List<State> states = stateRepo.GetAllStates();

            cmbState.DataSource = states;
            cmbState.DisplayMember = "Name";
            cmbState.ValueMember = "id";
            if (states.Count > 0)
            {
                cmbState.SelectedIndex = 0;
            }
            isStateLoaded = true;
            if(isStateLoaded)
            {
                LoadDistricts();
            }
        }

        void LoadDistricts()
        {
            List<District> district = districtRepo.GetDistrictsByStateId(Convert.ToInt32(cmbState.SelectedValue));

            cmbDistrict.DataSource = district;
            cmbDistrict .DisplayMember = "Name";
            cmbDistrict .ValueMember = "id";
            if (district.Count > 0)
            {
                cmbDistrict.SelectedIndex = 0;
            }
            isdistrictLoaded = true;
            if (isdistrictLoaded)
            {
                LoadCities(Convert.ToInt32(cmbDistrict.SelectedValue));
            }

        }

        void LoadCities(int dis_id)
        {
            List<City> Cities = new CityRepo().GetCitiesIdByDistrictId(dis_id);
            cmbCity.DataSource = Cities;
            cmbCity .DisplayMember = "Name";
            cmbCity .ValueMember = "id";
        }
        private void cmbDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isdistrictLoaded)
            {
                LoadCities(Convert.ToInt32(cmbDistrict.SelectedValue));
            }
        }

        private void finddistrict(object sender, EventArgs e)
        {

        }

        private void cmbStates(object sender, EventArgs e)
        {
            if (isStateLoaded) 
            {
                LoadDistricts();
            }
        }
        //void LoadDistrictsByStateId(int stateId)
        //{
        //    List<District> districts = districtRepo.GetDistrictsByStateId(Convert.ToInt32(cmbState.SelectedValue));
        //    cmbDistrict.DataSource = districts;
        //    cmbDistrict.DisplayMember = "Name";
        //    cmbDistrict.ValueMember = "id";
        //    if (districts.Count > 0)
        //    {
        //        cmbDistrict.SelectedIndex = 0;
        //    }
        //}
    }
}
