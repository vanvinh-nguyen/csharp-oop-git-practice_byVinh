using System;
using System.Collections.Generic;

namespace HRManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
<<<<<<< HEAD
            Console.WriteLine("=== HỆ THỐNG QUẢN LÝ NHÂN SỰ CÔNG TY TECHSHARE ===");
=======
            Console.WriteLine("=== PHẦN MỀM QUẢN LÝ NHÂN SỰ ENTERPRISE ===");
>>>>>>> feature/update-title-2

            Developer dev1 = new Developer("DEV01", "Nguyễn Văn An", 15000000, "C#", 10);
            Tester qc1 = new Tester("QC01", "Trần Thị Bình", 12000000, 25);
            BusinessAnalyst ba1 = new BusinessAnalyst("BA01", "Lê Minh Châu", 14000000, 8);

            dev1.DisplayDevInfo();
            qc1.DisplayTesterInfo();
            ba1.DisplayBAInfo();
        }
    }
}