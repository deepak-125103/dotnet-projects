using LocationWebApp.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;
using LocationWebApp.Models;

namespace LocationWebApp.Controllers
{
    public class LocationController : Controller
    {
        private readonly ILocationRepo _locationRepo;

        public LocationController(ILocationRepo locationRepo)
        {
            _locationRepo = locationRepo;
        }
        public async Task<IActionResult> Index(int? countryId, int? stateId, int? districtId)
        {
            ViewBag.Countries = await _locationRepo.GetAllLocationsAsync();
            if (countryId != null)
            { 
                ViewBag.States = await _locationRepo.GetStatesAsync(countryId.Value);
            }
            if (stateId != null)
            {
                ViewBag.Districts = await _locationRepo.GetDistrictAsync(stateId.Value);
            }
            if (districtId != null)
            {
                ViewBag.Cities = await _locationRepo.GetCityAsync(districtId.Value);
            }
            return View();

        }
        public async Task<IActionResult> GetStates(int countryId)
        {
            var states = await _locationRepo.GetStatesAsync(countryId);
            return Json(states);
        }
        public async Task<IActionResult> GetDistricts(int stateId)
        {
            var districts = await _locationRepo.GetDistrictAsync(stateId);
            return Json(districts);
        }
        public async Task<IActionResult> GetCities(int districtId)
        {
            var cities = await _locationRepo.GetCityAsync(districtId);
            return Json(cities);
        }

        public IActionResult AddLocation()
        {
            return View();
        }
        public IActionResult CountryCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CountryCreate(Country country)
        {
            if (ModelState.IsValid)
            {
                await _locationRepo.AddCountry(country);
                return RedirectToAction("Index");
            }
            return View(country);
        }
        public async Task<IActionResult> CountryEdit(int id)
        {
            var country = await _locationRepo.GetCountryByIdAsync(id);
            if (country == null)
            {
                return NotFound();
            }
            return View(country);
        }
        [HttpPost]
        public async Task<IActionResult> CountryEdit(Country country)
        {
            if (ModelState.IsValid)
            {
                await _locationRepo.UpdateCountry(country);
                return RedirectToAction("Index");
            }
            return View(country);
        }
        public async Task<IActionResult> CountryDelete(int id)
        {
            var country = await _locationRepo.GetCountryByIdAsync(id);
            if (country == null)
            {
                return NotFound();
            }
            return View(country);
        }

        [HttpPost, ActionName("CountryDelete")]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            await _locationRepo.DeleteCountry(id);
            return RedirectToAction("Index");
        }

    }
}
