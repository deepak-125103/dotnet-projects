using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Repos.Interfaces
{
    public interface ICityRepo
    {
        List<City> GetAllCities(); 

        City GetCityById(int id);

        List<City> GetCitiesIdByDistrictId(int districtId);

        void SaveCity(City city);

        void UpdateCity(City city);

        void DeleteCity(int id);

    }
}
