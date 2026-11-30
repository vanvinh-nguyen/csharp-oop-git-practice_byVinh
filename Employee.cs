using System;

namespace HRManagement
{
    public class Employee
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public double BaseSalary { get; set; }
        public string Email { get; set; }

        public Employee(string id, string fullName, double baseSalary)
        {
            Id = id;
            FullName = fullName;
            BaseSalary = baseSalary;
        }

        public void DisplayBasicInfo()
        {
            Console.WriteLine($"ID: {Id} | Họ tên: {FullName} | Lương cơ bản: {BaseSalary:N0} VNĐ");
        }
    }
}
