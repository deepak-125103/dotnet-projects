using LocationWebApp.Models;
using Microsoft.EntityFrameworkCore;
using LocationWebApp.Repo.Interfaces;

namespace LocationWebApp.Repo
{
    public class LocationRepo : ILocationRepo
    {
        private readonly AppDbContext _contxt;

        public LocationRepo(AppDbContext contxt)
        {
            _contxt = contxt;
        }
        public async Task<List<Country>> GetAllLocationsAsync()
        {
            return await _contxt.Countries.ToListAsync();
        }

        public async Task<List<City>> GetCityAsync(int DistrictId)
        {
            return await _contxt.Cities.Where(c => c.DistrictId == DistrictId).ToListAsync();
        }

        public async Task<List<District>> GetDistrictAsync(int stateId)
        {
            return await _contxt.Districts.Where(d => d.StateId == stateId).ToListAsync();
        }

        public async Task<List<State>> GetStatesAsync(int countryId)
        {
            return await _contxt.States.Where(s => s.CountryId == countryId).ToListAsync();
        }

        public async Task<Country?> GetCountryByIdAsync(int countryId)
        {
            return await _contxt.Countries.FindAsync(countryId);
        }

        public async Task AddCountry(Country country)
        {
            var result = await _contxt.Countries.AddAsync(country);
            await _contxt.SaveChangesAsync();
           
        }

        public async Task UpdateCountry(Country country)
        {
            var result = _contxt.Countries.Update(country);
            await _contxt.SaveChangesAsync();
          
        }

        public async Task DeleteCountry(int countryId)
        {
            var country = await _contxt.Countries.FindAsync(countryId);
            if (country != null)
            {
                _contxt.Countries.Remove(country);
                await _contxt.SaveChangesAsync();
            }

        }

        public async Task<State?> GetStateByIdAsync(int stateId)
        {
            return await _contxt.States.FindAsync(stateId);
        }
        public async Task<State?> AddState(State state)
        {
            var result = await _contxt.States.AddAsync(state);
            await _contxt.SaveChangesAsync();
            return result.Entity;
        }
        public async Task<State?> UpdateState(State state)
        {
            var result = _contxt.States.Update(state);
            await _contxt.SaveChangesAsync();
            return result.Entity;
        }
        public async Task DeleteState(int stateId)
        {
            var state = await _contxt.States.FindAsync(stateId);
            if (state != null)
            {
                _contxt.States.Remove(state);
                await _contxt.SaveChangesAsync();
            }
        }

        public async Task<District?> GetDistrictByIdAsync(int districtId)
        {
            return await _contxt.Districts.FindAsync(districtId);
        }

        public async Task<District?> AddDistrict(District district)
        {
            var result = await _contxt.Districts.AddAsync(district);
            await _contxt.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<District?> UpdateDistrict(District district)
        {
            var result = _contxt.Districts.Update(district);
            await _contxt.SaveChangesAsync();
            return result.Entity;
        }
        public async Task DeleteDistrict(int districtId)
        {
            var district = await _contxt.Districts.FindAsync(districtId);
            if (district != null)
            {
                _contxt.Districts.Remove(district);
                await _contxt.SaveChangesAsync();
            }
        }
        public async Task<City?> GetCityByIdAsync(int cityId)
        {
            return await _contxt.Cities.FindAsync(cityId);
        }
        public async Task<City?> AddCity(City city)
        {
            var result = await _contxt.Cities.AddAsync(city);
            await _contxt.SaveChangesAsync();
            return result.Entity;
        }
        public async Task<City?> UpdateCity(City city)
        {
            var result = _contxt.Cities.Update(city);
            await _contxt.SaveChangesAsync();
            return result.Entity;
        }
        public async Task DeleteCity(int cityId)
        {
            var city = await _contxt.Cities.FindAsync(cityId);
            if (city != null)
            {
                _contxt.Cities.Remove(city);
                await _contxt.SaveChangesAsync();
            }
        }
    }
}
