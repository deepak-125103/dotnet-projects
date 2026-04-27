using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Repos.Interfaces
{
    public interface IDistrictRepo
    {
        List<District> GetAllDistricts(int s);
        District GetDistrictById(int id);
        void saveDistrict(District district);

        void DeleteDistrict(int id);

        void UpdateDistrict(District district);

        List<District> GetDistrictsByStateId(int stateId);
    }
}
