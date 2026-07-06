using System;
using System.Collections.Generic;

namespace mvcAPI.Models
{
    public static class MockData
    {
        public static List<Student> Students = new List<Student>
        {
            new Student { StudentId = 1, FullName = "Ahmet Yılmaz", Department = "Bilgisayar Mühendisliği", Age = 21, Email = "ahmet@okul.edu.tr" },
            new Student { StudentId = 2, FullName = "Elif Kaya", Department = "Elektrik-Elektronik Mühendisliği", Age = 22, Email = "elif@okul.edu.tr" },
            new Student { StudentId = 3, FullName = "Can Demir", Department = "Bilgisayar Mühendisliği", Age = 20, Email = "can@okul.edu.tr" },
            new Student { StudentId = 4, FullName = "Ayşe Şahin", Department = "Makine Mühendisliği", Age = 23, Email = "ayse@okul.edu.tr" },
            new Student { StudentId = 5, FullName = "Murat Öztürk", Department = "İnşaat Mühendisliği", Age = 22, Email = "murat@okul.edu.tr" },
            new Student { StudentId = 6, FullName = "Zeynep Çelik", Department = "Bilgisayar Mühendisliği", Age = 21, Email = "zeynep@okul.edu.tr" },
            new Student { StudentId = 7, FullName = "Burak Aslan", Department = "Endüstri Mühendisliği", Age = 20, Email = "burak@okul.edu.tr" },
            new Student { StudentId = 8, FullName = "Selin Demirci", Department = "Elektrik-Elektronik Mühendisliği", Age = 21, Email = "selin@okul.edu.tr" }
        };

        public static List<Teacher> Teachers = new List<Teacher>
        {
            new Teacher { TeacherId = 1, FullName = "Prof. Dr. Mehmet Kaya", Branch = "Bilgisayar Mühendisliği", Phone = "0532 555 4433", Email = "mehmet@okul.edu.tr" },
            new Teacher { TeacherId = 2, FullName = "Doç. Dr. Selin Öztürk", Branch = "Elektrik-Elektronik Mühendisliği", Phone = "0543 444 3322", Email = "selin.o@okul.edu.tr" },
            new Teacher { TeacherId = 3, FullName = "Dr. Öğr. Üyesi Can Yılmaz", Branch = "Makine Mühendisliği", Phone = "0555 333 2211", Email = "can.y@okul.edu.tr" },
            new Teacher { TeacherId = 4, FullName = "Prof. Dr. Ayşe Demir", Branch = "Endüstri Mühendisliği", Phone = "0505 222 1100", Email = "ayse.d@okul.edu.tr" }
        };

        public static List<Course> Courses = new List<Course>
        {
            new Course { CourseId = 1, CourseName = "Programlamaya Giriş", Credit = 4, Semester = "Güz" },
            new Course { CourseId = 2, CourseName = "Veri Yapıları", Credit = 3, Semester = "Bahar" },
            new Course { CourseId = 3, CourseName = "Devre Analizi", Credit = 4, Semester = "Güz" },
            new Course { CourseId = 4, CourseName = "Termodinamik", Credit = 3, Semester = "Bahar" },
            new Course { CourseId = 5, CourseName = "Yöneylem Araştırması", Credit = 3, Semester = "Güz" }
        };

        public static List<Announcements> Announcements = new List<Announcements>
        {
            new Announcements { AnnouncementId = 1, Title = "Bahar Dönemi Kayıtları", Content = "Bahar dönemi ders kayıtları 15 Şubat'ta başlayacaktır.", PublishDate = DateTime.Now.AddDays(-10) },
            new Announcements { AnnouncementId = 2, Title = "Vize Sınav Programı", Content = "Ara sınav programı web sitemizde yayınlanmıştır.", PublishDate = DateTime.Now.AddDays(-5) },
            new Announcements { AnnouncementId = 3, Title = "Kütüphane Çalışma Saatleri", Content = "Kütüphanemiz sınav haftası boyunca 24 saat açık olacaktır.", PublishDate = DateTime.Now.AddDays(-2) }
        };
    }
}
