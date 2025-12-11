using System;

class Patient // تعريف كلاس مريض عشان هستخدم الخصائص الخاصة بالمريض كل مرة
{
    public string Name; // تعريف خصائص المريض ومنها اولا الاسم
    public int Age;// السن
    public double Temperature;//درجة الحرارة
    public int HeartRate;// معدل ضربات القلب
    public int BloodPressure;// ضغط الدم

    public void SetBasicInfo()// دلوقتي هعرف اكتر من طريقة نقدر نستعملها داخل البرنامج واولها هي المعلومات الاساسية للمريض(methods)
    {
        Console.Write("Enter patient name "); 
        Name = Console.ReadLine();

        Console.Write("Enter patient age: ");
        Age = Convert.ToInt32(Console.ReadLine());
    }

    public void SetVitals()// طريقة اخري خاصة ببعض العمليات الخاصة بالعمليات الحيوية (methods)
    {
        Console.Write("Enter Temperature: "); 
        Temperature = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Heartrate: ");
        HeartRate = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter BloodPressure: "); 
        BloodPressure = Convert.ToInt32(Console.ReadLine());
    }

    public string CheckStatus()  
    {
        if (Temperature > 38 || HeartRate > 120 || BloodPressure > 150)
        {
            return "Critical";
        }
        else
        {
            return "Stable";
        }
    }

    public void PrintReport() 
    {
        Console.WriteLine("\n=== Patient Report ==="); 
        Console.WriteLine($"Name: {Name}"); 
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Temperature: {Temperature}");
        Console.WriteLine($"Heart Rate: {HeartRate}");
        Console.WriteLine($"Blood Pressure: {BloodPressure}");
        Console.WriteLine($"Status: {CheckStatus()}");
    }
}

class Program            
{
    static void Main()
    {
        Patient p = new Patient();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Hospital System ===");
            Console.WriteLine("1) Enter patient data");
            Console.WriteLine("2) Enter vitals");
            Console.WriteLine("3) Review patient status");
            Console.WriteLine("4) Print report");
            Console.WriteLine("5) Exit");
            Console.Write("Choose Number: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    p.SetBasicInfo();
                    break;

                case "2":
                    p.SetVitals();
                    break;

                case "3":
                    Console.WriteLine($"Patient status: {p.CheckStatus()}");
                    break;

                case "4":
                    p.PrintReport();
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice, please try again.");");
                    break;
            }
        }
    }
}