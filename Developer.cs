using System;

namespace HRManagement
{
    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }
        public int OvertimeHours { get; set; }

        public Developer(string id, string fullName, double baseSalary, string language, int otHours)
            : base(id, fullName, baseSalary)
        {
            ProgrammingLanguage = language;
            OvertimeHours = otHours;
        }

        public double CalculateDevSalary()
        {
            return BaseSalary + (OvertimeHours * 150000);
        }

        public void DisplayDevInfo()
        {
            DisplayBasicInfo();
            Console.WriteLine($"   -> Vị trí: Developer ({ProgrammingLanguage}) | OT: {OvertimeHours}h | Tổng lương: {CalculateDevSalary():N0} VNĐ");
        }
    }
}