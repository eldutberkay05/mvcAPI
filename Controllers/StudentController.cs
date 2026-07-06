using Microsoft.AspNetCore.Mvc;
using mvcAPI.Models;
using Newtonsoft.Json;
using System.Text;

namespace mvcAPI.Controllers
{
    public class StudentController : Controller
    {
        private readonly HttpClient _httpClient;

        public StudentController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7219/api/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var response = _httpClient.GetAsync("Student/GetStudents").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;

                var students = JsonConvert.DeserializeObject<List<Student>>(jsonData);
                return View(students);
            }
            catch (Exception)
            {
                return View(MockData.Students);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Student());
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(student),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PostAsync("Student/AddStudent", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var response = _httpClient.GetAsync($"Student/GetStudentById/{id}").Result;
            var jsonData = response.Content.ReadAsStringAsync().Result;

            var student = JsonConvert.DeserializeObject<Student>(jsonData);

            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            StringContent content = new StringContent(
                JsonConvert.SerializeObject(student),
                Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PutAsync($"Student/UpdateStudent/{student.StudentId}", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var response = _httpClient.DeleteAsync($"Student/DeleteStudent/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}