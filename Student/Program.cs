
using Programowanie.Entities;

Student student = new Student("Jan Kowalswki", 18, "666-666-666");
student.Pay(500);
student.Pay(500);

student.AddAddress("Rzeszów", "Architektów", "5");

student.AddCourse(1,"Programowanie");
student.AddCourse(2,"Bazy danych");
student.AddCourse(3, "Polityka");

student.AddGrade(1, 5);

Console.WriteLine("Imię nazwisko:" + student.FullName);
Console.WriteLine("Wiek:" + student.Age);
Console.WriteLine("Nr tel:" + student.PhoneNumber);
Console.WriteLine("Adres: " + student.Address.City + " " + student.Address.Street + " " + student.Address.HomeNr);

Console.WriteLine("Lista przedmiotów");

foreach (Course item in student.Courses)
{
    Console.WriteLine(item.Name + " ocena:" + item.Grade);
}
Console.WriteLine("Czesne");

foreach (TutionFee item in student.TutionFees)
{
    Console.WriteLine(item.DueDate + " Zapłacono:  " + item.IsPaid + " Kwota:  " + item.Amount) ;
}






Console.WriteLine("Hello, World!");
