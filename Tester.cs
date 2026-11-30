using System;

namespace HRManagement
{
    public class Tester : Employee
    {
        public int BugsFound { get; set; }

        public Tester(string id, string fullName, double baseSalary, int bugsFound)
            : base(id, fullName, baseSalary)
        {
            BugsFound = bugsFound;
        }

        public double CalculateTesterSalary()
        {
            return BaseSalary + (BugsFound * 80000);
        }

        public void DisplayTesterInfo()
        {
            DisplayBasicInfo();
            Console.WriteLine($"   -> Vị trí: QA/Tester | Số bug tìm được: {BugsFound} | Tổng lương: {CalculateTesterSalary():N0} VNĐ");
        }
    }
}