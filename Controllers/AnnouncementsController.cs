using Microsoft.AspNetCore.Mvc;
using mvcAPI.Models;
using Newtonsoft.Json;
using System.Text;

namespace mvcAPI.Controllers
{
    public class AnnouncementsController : Controller
    {
        private readonly HttpClient _httpClient;

        public AnnouncementsController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7219/api/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var response = _httpClient.GetAsync("Announcements/GetAnnouncements").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;

                var announcements = JsonConvert.DeserializeObject<List<Announcements>>(jsonData);
                return View(announcements);
            }
            catch (Exception)
            {
                return View(MockData.Announcements);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Announcements());
        }

        [HttpPost]
        public IActionResult Create(Announcements announcement)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(announcement),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PostAsync("Announcements/AddAnnouncement", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var response = _httpClient.GetAsync($"Announcements/GetAnnouncementById/{id}").Result;
            var jsonData = response.Content.ReadAsStringAsync().Result;

            var announcement = JsonConvert.DeserializeObject<Announcements>(jsonData);

            return View(announcement);
        }

        [HttpPost]
        public IActionResult Edit(Announcements announcement)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(announcement),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PutAsync($"Announcements/UpdateAnnouncement/{announcement.AnnouncementId}", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var response = _httpClient.DeleteAsync($"Announcements/DeleteAnnouncement/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}