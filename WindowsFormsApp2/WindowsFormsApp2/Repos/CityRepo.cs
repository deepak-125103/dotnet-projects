using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.Models;
using WindowsFormsApp2.Repos.Interfaces;

namespace WindowsFormsApp2.Repos
{
    public class CityRepo : ICityRepo
    {
        private List<City> _cities;
        public CityRepo()
        {
            _cities = new List<City>();
            _cities.Add(new City { id = 1, Name = "Ambala City", DistrictId = 1 });
            _cities.Add(new City { id = 2, Name = " Kuruksherta City", DistrictId = 2 });
            _cities.Add(new City { id = 3, Name = " Ludhiyana City", DistrictId =3 });
            _cities.Add(new City { id = 4, Name = "Abohar City", DistrictId = 4 });
            _cities.Add(new City { id = 5, Name = "Bathinda City", DistrictId = 5 });
            _cities.Add(new City { id = 6, Name = "Chandigarh City", DistrictId = 6 });
        }

        public void DeleteCity(int id)
        {
            var cityToDelete = _cities.FirstOrDefault(c => c.id == id);
            if(cityToDelete != null)
            {
                _cities.Remove(cityToDelete);
            }
            else
            {
                throw new Exception("City not found");
            }
        }

        public List<City> GetAllCities()
        {
            return _cities;
        }

        public List<City> GetCitiesIdByDistrictId(int districtId)
        {
            return _cities.Where(c => c.DistrictId == districtId).ToList();
        }

        public City GetCityById(int id)
        {
            return _cities.FirstOrDefault(c => c.id == id);
        }

        public void SaveCity(City city)
        {
            _cities.Add(city);
        }

        public void UpdateCity(City city)
        {
            var cityToUpdate = _cities.FirstOrDefault(c => c.id == city.id);
            if (cityToUpdate != null)
            {
                cityToUpdate.Name = city.Name;
                cityToUpdate.DistrictId = city.DistrictId;
            }
            else
            {
                throw new Exception("City not found");
            }
        }
    }
}
