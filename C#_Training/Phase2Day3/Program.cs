using Phase2Day3.Class_Folder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Student details
            Student student = new Student();
            Student.StudentDetails();
            int result = Student.StudentMarks();
            Console.WriteLine($"Total Marks: {result}");
            Student.StudentPassOrFail();

            Circle circle = new Circle();
            circle.radius = 5; // Example radius
            double circumference = circle.GetCircumference();
            Console.WriteLine($"Circumference: {circumference}");

            Employee employee = new Employee();
            employee.name = "John Doe";
            employee.id = 12345;
            employee.DisplayDetails();

            Calculator calculator = new Calculator();
            int sum = calculator.Add(10, 5);
            int difference = calculator.Subtract(10, 5);
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Difference: {difference}");

            Car car = new Car();
            car.brand = "Toyota";
            car.speed = 120;
            car.DisplayCar();

            BankAccount account = new BankAccount();
            account.accountNumber = 987654321;
            account.balance = 1000.00;
            account.Deposit(500);
            account.Withdraw(200);

            AreaCalculator calculator1 = new AreaCalculator();
            int rectangleArea = calculator1.RectangleArea(10, 5);
            double circleArea = calculator1.CircleArea(5);
            Console.WriteLine($"Rectangle Area: {rectangleArea}");
            Console.WriteLine($"Circle Area: {circleArea}");
        }
    }
}
