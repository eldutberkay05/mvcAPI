using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
using mvcAPI.Models;
using Newtonsoft.Json;

namespace mvcAPI.Controllers
{
    public class ReportsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ReportsController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7219/api/");
        }

        // Raporlama Paneli Ana Sayfası
        public IActionResult Index()
        {
            return View();
        }

        // Genel Özet İstatistikleri (JSON)
        [HttpGet]
        public JsonResult GetSummaryStats()
        {
            var students = FetchStudents();
            var teachers = FetchTeachers();
            var courses = FetchCourses();
            var announcements = FetchAnnouncements();

            double averageAge = students.Any() ? Math.Round(students.Average(s => s.Age), 1) : 0;

            return Json(new
            {
                totalStudents = students.Count,
                totalTeachers = teachers.Count,
                totalCourses = courses.Count,
                totalAnnouncements = announcements.Count,
                averageAge = averageAge
            });
        }

        // JOIN Tablo Raporu: Bölüm Bazlı Öğrenci-Öğretmen Eşleştirmesi (JSON)
        [HttpGet]
        public JsonResult GetDetailedReport()
        {
            var students = FetchStudents();
            var teachers = FetchTeachers();

            // Öğrenci bölümü ile öğretmen branşını birleştiren LINQ JOIN sorgusu
            var joinedQuery = from student in students
                              join teacher in teachers on student.Department equals teacher.Branch
                              select new
                              {
                                  studentName = student.FullName,
                                  department = student.Department,
                                  studentEmail = student.Email,
                                  teacherName = teacher.FullName,
                                  teacherEmail = teacher.Email,
                                  teacherPhone = teacher.Phone
                              };

            return Json(joinedQuery.ToList());
        }

        // Grafik Verileri (JSON)
        [HttpGet]
        public JsonResult GetChartData()
        {
            var students = FetchStudents();
            var teachers = FetchTeachers();

            // Bölümlere göre öğrenci sayıları
            var studentDeptData = students
                .GroupBy(s => s.Department)
                .Select(g => new { Department = g.Key ?? "Diğer", Count = g.Count() })
                .ToList();

            // Branşlara göre öğretmen sayıları
            var teacherBranchData = teachers
                .GroupBy(t => t.Branch)
                .Select(g => new { Branch = g.Key ?? "Diğer", Count = g.Count() })
                .ToList();

            return Json(new
            {
                studentLabels = studentDeptData.Select(d => d.Department).ToList(),
                studentCounts = studentDeptData.Select(d => d.Count).ToList(),
                teacherLabels = teacherBranchData.Select(b => b.Branch).ToList(),
                teacherCounts = teacherBranchData.Select(b => b.Count).ToList()
            });
        }

        #region API Fetch Helpers with fallback to MockData
        private List<Student> FetchStudents()
        {
            try
            {
                var response = _httpClient.GetAsync("Student/GetStudents").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<List<Student>>(jsonData) ?? MockData.Students;
            }
            catch (Exception)
            {
                return MockData.Students;
            }
        }

        private List<Teacher> FetchTeachers()
        {
            try
            {
                var response = _httpClient.GetAsync("Teacher/GetTeachers").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<List<Teacher>>(jsonData) ?? MockData.Teachers;
            }
            catch (Exception)
            {
                return MockData.Teachers;
            }
        }

        private List<Course> FetchCourses()
        {
            try
            {
                var response = _httpClient.GetAsync("Course/GetCourses").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<List<Course>>(jsonData) ?? MockData.Courses;
            }
            catch (Exception)
            {
                return MockData.Courses;
            }
        }

        private List<Announcements> FetchAnnouncements()
        {
            try
            {
                var response = _httpClient.GetAsync("Announcements/GetAnnouncements").Result;
                var jsonData = response.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<List<Announcements>>(jsonData) ?? MockData.Announcements;
            }
            catch (Exception)
            {
                return MockData.Announcements;
            }
        }
        #endregion
    }
}
