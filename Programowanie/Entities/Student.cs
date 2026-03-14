using System.Xml.Linq;

namespace Programowanie.Entities
{
    public class Student
    {
        public Student(string fullName, int age, string phoneNumber)
        {
            FullName = fullName;
            Age = age;
            PhoneNumber = phoneNumber;
            Courses = new List<Course>();

            TutionFees = new List<TutionFee>();
            TutionFees.Add(new TutionFee(500,false, DateTime.Now.AddMonths(-3)));
            TutionFees.Add(new TutionFee(500, false, DateTime.Now.AddMonths(-2)));
            TutionFees.Add(new TutionFee(500, false, DateTime.Now.AddMonths(-1)));
            TutionFees.Add(new TutionFee(500, false, DateTime.Now));
            TutionFees.Add(new TutionFee(500, false, DateTime.Now.AddMonths(1)));
        }

        public string FullName { get; set; }

        public int Age { get; set; }

        public string PhoneNumber { get; set; }

        public List<Course> Courses { get; set; }

        public List<TutionFee> TutionFees { get; set; }

        public StudentAddress Address { get; set; }

        public void AddCourse(int id, string name)
        {
            Courses.Add(new Course(id, name));
        }

        public void Pay(decimal amount)
        {
          var tution =   TutionFees.Where(x => x.IsPaid == false).OrderBy(x => x.DueDate).FirstOrDefault();

            if (tution != null && tution.Amount == amount)
            {
                tution.Pay();
            }

        }

        public void AddGrade(int courseId, int grade)
        {
          Course course =  Courses.Single(x => x.Id == courseId);
            course.AddGrade(grade);
        }
        public void AddAddress(string city, string street, string homeNr)
        {
            Address = new StudentAddress(city, street, homeNr);
        }
    }
}
