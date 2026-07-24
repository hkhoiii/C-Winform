using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap01_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> studentList = new List<Student>();
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Hiển thị danh sách sinh viên");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chuc nang (0-2): ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayStudentsByFaculty(studentList, "CNTT");
                        break;
                    case "4":
                        DisplayStudentsWithHighAverageScore(studentList, 5);
                        break;
                    case "5":
                        SortStudentsByAverageScore(studentList);
                        break;
                    case "6":
                        DisplayStudentsByFacultyAndScore(studentList, "CNTT", 5);
                        break;
                    case "7":
                        DisplayStudentsWithHighestAverageScoreByFaculty(studentList, "CNTT");
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Kết thúc chương trình.");
                        break;
                    default:
                        Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại.");
                        break;
                }
                Console.WriteLine();
            }
        }

        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("=== Nhập thông tin sinh viên ===");
            Student student = new Student();
            student.Input();
            studentList.Add(student);
            Console.WriteLine("Thêm sinh viên thành công!");
        }
        static void DisplayStudentList(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sách chi tiết thông tin sinh viên ===");
            foreach (Student student in studentList)
            {
                student.Show();
            }
        }

        static void DisplayStudentsByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine("=== Danh sách sinh viên thuộc khoa {0}", faculty);
            var students = studentList.Where(s => s.Faculty.Equals(faculty,
            StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }
        static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minDTB)
        {
            Console.WriteLine("=== Danh sách sinh viên có điểm TB >= {0}", minDTB);
            var students = studentList.Where(s => s.AverageScore >= minDTB).ToList();
            DisplayStudentList(students);
        }

        static void SortStudentsByAverageScore(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sách sinh viên được sắp xếp theo điểm trung bình tăng dần === ");
            var sortedStudents = studentList.OrderBy(s => s.AverageScore).ToList();
            DisplayStudentList(sortedStudents);
        }
        static void DisplayStudentsByFacultyAndScore(List<Student> studentList, string faculty, float minDTB)
        {
            Console.WriteLine("=== Danh sách sinh viên có điểm TB >= {0} và thuộc khoa { 1}", minDTB, faculty);
        var students = studentList.Where(s => s.AverageScore >= minDTB
        && s.Faculty.Equals(faculty,
        StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        static void DisplayStudentsWithHighestAverageScoreByFaculty( List<Student> studentList, string faculty)
        {
            var studentsByFaculty = studentList
                .Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (studentsByFaculty.Count == 0)
            {
                Console.WriteLine("Không có sinh viên thuộc khoa " + faculty);
                return;
            }

            float maxScore = studentsByFaculty.Max(s => s.AverageScore);

            Console.WriteLine("=== Sinh viên CNTT có điểm TB cao nhất: {0} ===", maxScore);

            var topStudents = studentsByFaculty
                .Where(s => s.AverageScore == maxScore)
                .ToList();

            DisplayStudentList(topStudents);
        }

        static void CountStudentsByClassification(List<Student> studentList)
        {
            int gioi = 0, kha = 0, trungBinh = 0, yeu = 0;

            foreach (Student s in studentList)
            {
                if (s.AverageScore >= 8.5)
                    gioi++;
                else if (s.AverageScore >= 7)
                    kha++;
                else if (s.AverageScore >= 5)
                    trungBinh++;
                else
                    yeu++;
            }

            Console.WriteLine("=== Thống kê xếp loại sinh viên ===");
            Console.WriteLine("Giỏi: {0}", gioi);
            Console.WriteLine("Khá: {0}", kha);
            Console.WriteLine("Trung bình: {0}", trungBinh);
            Console.WriteLine("Yếu: {0}", yeu);
        }
    }
}
