using Microsoft.AspNetCore.Mvc;
using mvcAPI.Models;
using Newtonsoft.Json;
using System.Text;

namespace mvcAPI.Controllers
{
    public class CourseController : Controller
    {
        private readonly HttpClient _httpClient;

        public CourseController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7219/api/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var response = _httpClient.GetAsync("Course/GetCourses").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;

                var courses = JsonConvert.DeserializeObject<List<Course>>(jsonData);
                return View(courses);
            }
            catch (Exception)
            {
                return View(MockData.Courses);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Course());
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(course),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PostAsync("Course/AddCourse", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var response = _httpClient.GetAsync($"Course/GetCourseById/{id}").Result;
            var jsonData = response.Content.ReadAsStringAsync().Result;

            var course = JsonConvert.DeserializeObject<Course>(jsonData);

            return View(course);
        }

        [HttpPost]
        public IActionResult Edit(Course course)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(course),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PutAsync($"Course/UpdateCourse/{course.CourseId}", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var response = _httpClient.DeleteAsync($"Course/DeleteCourse/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}