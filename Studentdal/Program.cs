using System;
using System.Collections;

class Student
{
    public string StudentName { get; set; }
    public int StudentID { get; set; }
    public double Marks { get; set; }

    public Student(string name, int id, double marks)
    {
        StudentName = name;
        StudentID = id;
        Marks = marks;
    }
}

class StudentDAL
{
    private ArrayList studentList = new ArrayList();
    public bool AddStudent(Student s)
    {
        studentList.Add(s);
        return true;
    }
    public bool DeleteStudent(int id)
    {
        foreach (Student s in studentList)
        {
            if (s.StudentID == id)
            {
                studentList.Remove(s);
                return true;
            }
        }
        return false;
    }
    public double SearchStudent(int id)
    {
        foreach (Student s in studentList)
        {
            if (s.StudentID == id)
            {
                return s.Marks;
            }
        }
        return -1;
    }
    public Student[] GetAllStudents()
    {
        Student[] students = new Student[studentList.Count];
        studentList.CopyTo(students);
        return students;
    }
}

class Program
{
    static void Main()
    {
        StudentDAL dal = new StudentDAL();

        dal.AddStudent(new Student("Abi", 1, 85));
        dal.AddStudent(new Student("Adithi", 2, 90));

        Student[] allStudents = dal.GetAllStudents();

        foreach (Student s in allStudents)
        {
            Console.WriteLine($"{s.StudentID} {s.StudentName} {s.Marks}");
        }
    }
}