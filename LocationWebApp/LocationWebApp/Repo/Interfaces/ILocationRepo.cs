using LocationWebApp.Models;
namespace LocationWebApp.Repo.Interfaces
{
    public interface ILocationRepo
    {
        Task<List<Country>> GetAllLocationsAsync();
        Task<List<State>> GetStatesAsync(int countryId);
        Task<List<District>> GetDistrictAsync(int stateId);
        Task<List<City>> GetCityAsync(int DistrictId);

        Task<Country?> GetCountryByIdAsync(int countryId);
        Task AddCountry(Country country);
        Task UpdateCountry(Country country);
        Task DeleteCountry(int countryId);

        Task<State?> GetStateByIdAsync(int stateId);
        Task<State?> AddState(State state);
        Task<State?> UpdateState(State state);
        Task DeleteState(int stateId);

        Task<District?> GetDistrictByIdAsync(int districtId);
        Task<District?> AddDistrict(District district);
        Task<District?> UpdateDistrict(District district);
        Task DeleteDistrict(int districtId);

        Task<City?> GetCityByIdAsync(int cityId);
        Task<City?> AddCity(City city);
        Task<City?> UpdateCity(City city);
        Task DeleteCity(int cityId);


    }
}
