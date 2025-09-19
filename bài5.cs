using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Semester { get; set; }
    public string CourseName { get; set; }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, Semester: {Semester}, Course: {CourseName}";
    }
}

class StudentManagement
{
    private List<Student> students = new List<Student>();
    private readonly string[] validCourses = { "Java", ".Net", "C/C++" };

    // 1. Nhập danh sách sinh viên
    public void AddStudent()
    {
        Console.Write("Nhập ID sinh viên: ");
        string id = Console.ReadLine();

        Console.Write("Nhập tên sinh viên: ");
        string name = Console.ReadLine();

        Console.Write("Nhập học kỳ: ");
        int semester;
        while (!int.TryParse(Console.ReadLine(), out semester))
        {
            Console.Write("Học kỳ phải là số, nhập lại: ");
        }

        Console.Write("Nhập tên môn học (Java, .Net, C/C++): ");
        string course = Console.ReadLine();
        while (!validCourses.Contains(course))
        {
            Console.Write("Môn học không hợp lệ, chỉ cho phép (Java, .Net, C/C++). Nhập lại: ");
            course = Console.ReadLine();
        }

        students.Add(new Student { Id = id, Name = name, Semester = semester, CourseName = course });
        Console.WriteLine("✅ Thêm sinh viên thành công!");
    }

    // 2. Tìm kiếm sinh viên
    public void SearchStudent()
    {
        Console.Write("Nhập ID hoặc tên sinh viên cần tìm: ");
        string keyword = Console.ReadLine();

        var result = students.Where(s => s.Id.Equals(keyword, StringComparison.OrdinalIgnoreCase)
                                      || s.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

        if (result.Count == 0)
        {
            Console.WriteLine("❌ Không tìm thấy sinh viên nào.");
        }
        else
        {
            Console.WriteLine("--- Kết quả tìm kiếm ---");
            foreach (var s in result) Console.WriteLine(s);
        }
    }

    // 3. Sửa sinh viên
    public void UpdateStudent()
    {
        Console.Write("Nhập ID sinh viên cần sửa: ");
        string id = Console.ReadLine();

        var student = students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            Console.WriteLine("❌ Không tìm thấy sinh viên.");
            return;
        }

        Console.Write("Nhập tên mới (Enter để giữ nguyên): ");
        string newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName)) student.Name = newName;

        Console.Write("Nhập học kỳ mới (Enter để giữ nguyên): ");
        string semesterStr = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(semesterStr) && int.TryParse(semesterStr, out int newSemester))
            student.Semester = newSemester;

        Console.Write("Nhập môn học mới (Java, .Net, C/C++ hoặc Enter để giữ nguyên): ");
        string newCourse = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newCourse))
        {
            while (!validCourses.Contains(newCourse))
            {
                Console.Write("Môn học không hợp lệ, nhập lại: ");
                newCourse = Console.ReadLine();
            }
            student.CourseName = newCourse;
        }

        Console.WriteLine("✅ Cập nhật thông tin thành công!");
    }

    // 3. Xóa sinh viên
    public void DeleteStudent()
    {
        Console.Write("Nhập ID sinh viên cần xóa: ");
        string id = Console.ReadLine();

        var student = students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            Console.WriteLine("❌ Không tìm thấy sinh viên.");
            return;
        }

        students.Remove(student);
        Console.WriteLine("✅ Đã xóa sinh viên thành công!");
    }

    // 4. Thống kê số lần đăng ký
    public void Report()
    {
        var report = students
            .GroupBy(s => new { s.Name, s.CourseName })
            .Select(g => new { g.Key.Name, g.Key.CourseName, Count = g.Count() });

        Console.WriteLine("\n--- Thống kê số lần đăng ký ---");
        Console.WriteLine("Student Name       | Course   | Total of Course");
        Console.WriteLine("------------------------------------------------");

        foreach (var item in report)
        {
            Console.WriteLine($"{item.Name,-18} | {item.CourseName,-8} | {item.Count}");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        StudentManagement sm = new StudentManagement();

        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Nhập sinh viên");
            Console.WriteLine("2. Tìm kiếm sinh viên");
            Console.WriteLine("3. Sửa thông tin sinh viên");
            Console.WriteLine("4. Xóa sinh viên");
            Console.WriteLine("5. Thống kê số lần đăng ký");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    sm.AddStudent();
                    break;
                case "2":
                    sm.SearchStudent();
                    break;
                case "3":
                    sm.UpdateStudent();
                    break;
                case "4":
                    sm.DeleteStudent();
                    break;
                case "5":
                    sm.Report();
                    break;
                case "0":
                    Console.WriteLine("Thoát chương trình!");
                    return;
                default:
                    Console.WriteLine("❌ Lựa chọn không hợp lệ.");
                    break;
            }
        }
    }
}
