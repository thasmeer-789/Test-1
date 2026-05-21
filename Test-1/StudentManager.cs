using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_1
{
    internal class StudentManager
    {
        public void ShowStudent()
        {
            List<Student> students = new List<Student>();

            students.Add(
                new Student()
                {
                    Id = 1,
                    Name = "Thasmeer",
                    Course = "Bca",
                    Age = 22
                });

            students.Add(
                new Student()
                {
                    Id =2,
                    Name ="Fami",
                    Course = "BBA",
                    Age =21
                });

            students.Add(
                new Student()
                {
                    Id = 3,
                    Name = "Majroop",
                    Course = "B.com",
                    Age = 22

                });

            students.Add(
                new Student()
                {
                    Id = 4,
                    Name = "Irfa",
                    Course = "ACCA",
                    Age = 20
                });

            foreach (var details in students)
            {
                Console.WriteLine(details.Id);
                Console.WriteLine(details.Name);
                Console.WriteLine(details.Course);
                Console.WriteLine(details.Age);
            }

            var result = students.FirstOrDefault(n => n.Id == 3);

            Console.WriteLine(result.Name);

            students.RemoveAt(0);

            foreach(Student update in students)
            {
                if(update.Id == 2)
                {
                    update.Course = "Python";
                }
                Console.WriteLine(update.Id);
                Console.WriteLine(update.Name);
                Console.WriteLine(update.Course);
                Console.WriteLine(update.Age);

            }

        }
    }
}
