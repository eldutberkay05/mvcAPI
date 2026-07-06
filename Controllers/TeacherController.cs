using Microsoft.AspNetCore.Mvc;
using mvcAPI.Models;
using Newtonsoft.Json;
using System.Text;

namespace mvcAPI.Controllers
{
    public class TeacherController : Controller
    {
        private readonly HttpClient _httpClient;

        public TeacherController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7219/api/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var response = _httpClient.GetAsync("Teacher/GetTeachers").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;

                var teachers = JsonConvert.DeserializeObject<List<Teacher>>(jsonData);
                return View(teachers);
            }
            catch (Exception)
            {
                return View(MockData.Teachers);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Teacher());
        }

        [HttpPost]
        public IActionResult Create(Teacher teacher)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(teacher),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PostAsync("Teacher/AddTeacher", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var response = _httpClient.GetAsync($"Teacher/GetTeacherById/{id}").Result;
            var jsonData = response.Content.ReadAsStringAsync().Result;

            var teacher = JsonConvert.DeserializeObject<Teacher>(jsonData);

            return View(teacher);
        }

        [HttpPost]
        public IActionResult Edit(Teacher teacher)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(teacher),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PutAsync($"Teacher/UpdateTeacher/{teacher.TeacherId}", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var response = _httpClient.DeleteAsync($"Teacher/DeleteTeacher/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}