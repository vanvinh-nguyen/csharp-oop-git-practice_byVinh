using System;

namespace HRManagement
{
    public class BusinessAnalyst : Employee
    {
        public int DocumentsWritten { get; set; }

        public BusinessAnalyst(string id, string fullName, double baseSalary, int documentsWritten)
            : base(id, fullName, baseSalary)
        {
            DocumentsWritten = documentsWritten;
        }

        public double CalculateBASalary()
        {
            return BaseSalary + (DocumentsWritten * 300000);
        }

        public void DisplayBAInfo()
        {
            DisplayBasicInfo();
            Console.WriteLine($"   -> Vị trí: Business Analyst | Số tài liệu BRD/SRS: {DocumentsWritten} | Tổng lương: {CalculateBASalary():N0} VNĐ");
        }
    }
}