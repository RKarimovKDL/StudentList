using StudentList;
using StudentList.Interfaces;
using StudentList.Models;

namespace StudentList;

public class Application : IApplication
{
    public void Run()
    {
        var classes = CreateClasses();

        var allStudents = GetAllStudents(classes);

        Console.WriteLine(string.Join(" ", allStudents));
    }

    public Classroom[] CreateClasses()
    {
        return new[]
        {
            new Classroom { Students = {"Evgeniy", "Sergey", "Andrew"}, },
            new Classroom { Students = {"Anna", "Viktor", "Vladimir"}, },
            new Classroom { Students = {"Bulat", "Alex", "Galina"}, }
        };
    }

    public List<string> GetAllStudents(Classroom[] classes)
    {
        return classes.SelectMany(x => x.Students).ToList();
    }
}
