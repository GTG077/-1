using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{ 
    // Класс Employee
    class Employee
    {
        // Открытые поля для хранения ФИО и зарплаты
        public string FullName;
        public double Salary;

        // Метод для вывода данных о служащем
        public void Show()
        {
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Зарплата: {Salary:F2} руб.");
        }

        // Метод для расчёта годовой зарплаты
        public double CalculateAnnualSalary()
        {
            return Salary * 12;
        }
    }

    class Programm
    {
        static void Main()
        {
            // 1. Создаём объект класса Employee
            Employee employee = new Employee();

            // 2. Задаём значения свойствам объекта
            employee.FullName = "Иванов";
            employee.Salary = 63500;

            // 3. Выводим на экран данные, хранящиеся в объекте
            employee.Show();

            // 4. Рассчитываем и выводим годовой размер зарплаты
            double annualSalary = employee.CalculateAnnualSalary();
            Console.WriteLine($"Годовая зарплата: {annualSalary:F2} руб.");
        }
    }

}

