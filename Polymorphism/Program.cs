// Salaried Employee is-a Employee
using Polymorphism;

var salariedEmployee = new SalierdEmployee
{
    Id = 1,
    Name = "Alice",
    BasicSalary = 3000,
    Transportation = 300,
    Housing = 800
};

// Dynamic polymorphism - Method Overriding
Console.WriteLine($"Salaried Employee: {salariedEmployee.Name}, Salary Without Bonus: {salariedEmployee.GetSalary()}");

// Static polymorphism - Method Overloading
Console.WriteLine( $"Salaried Employee: {salariedEmployee.Name}, Salary With Bonus: {salariedEmployee.GetSalary(1000)}" );



// FreeLancer is-a Employee
var freelancer = new FreeLancer
{
    Id = 2,
    Name = "Bob",
    HourlyRate = 50,
    HoursWorked = 160
};


Console.WriteLine($"Freelancer: {freelancer.Name}, Salary: {freelancer.GetSalary()}");



// InternEmployee is-a Employee
var intern = new InternEmployee
{
    Id = 3,
    Name = "Charlie"
};


Console.WriteLine($"Intern: {intern.Name}, Salary: {intern.GetSalary()}");


Console.ReadKey();
