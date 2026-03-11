using System.Text.RegularExpressions;
using UniversitySystem.Models;
using UniversitySystem.Services;
using UniversitySystem.Utils;
namespace UniversitySystem.UI
{
    public class ConsoleMenu
    {
        private GroupService groupService;
        public ConsoleMenu(GroupService groupService)
        {
            this.groupService = groupService;
        }
        private void ShowMainMenu()
        {
            ConsoleHelper.ShowHeader("СИСТЕМА УПРАВЛЕНИЯ СТУДЕНТАМИ");
            System.Console.WriteLine($"Группа: {groupService.GroupName}");
            System.Console.WriteLine($"Направление: {groupService.Direction}");
            System.Console.WriteLine($"Студентов в группе: {groupService.GetStudentCount()}");
            System.Console.WriteLine();
            ConsoleHelper.ShowSeparator();
            System.Console.WriteLine();
            System.Console.WriteLine("1. Добавить студента");
            System.Console.WriteLine("2. Удалить студента");
            System.Console.WriteLine("3. Показать всех студентов");
            System.Console.WriteLine("4. Добавить оценку студенту");
            System.Console.WriteLine("5. Показать информацию о студенте");
            System.Console.WriteLine("6. Показать статистику группы");
            System.Console.WriteLine("7. Показать студентов со стипендией");
            System.Console.WriteLine("8. Изменить статус студента");
            System.Console.WriteLine("0. Выход");
            System.Console.WriteLine();
            ConsoleHelper.ShowSeparator();

            System.Console.WriteLine();
        }
        private void AddStudentMenu()
        {
            ConsoleHelper.ShowHeader("ДОБАВЛЕНИЕ СТУДЕНТА");
            string firstName = ConsoleHelper.ReadString("Введите имя: ");
            string lastName = ConsoleHelper.ReadString("Введите фамилию: ");
            int age = ConsoleHelper.ReadInt("Введите возраст: ");
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                ConsoleHelper.ShowError("Имя и фамилия не могут быть пустыми!");
                ConsoleHelper.Pause();
                return;
            }
            if (age < 16 || age > 100)
            {
                ConsoleHelper.ShowError("Возраст должен быть от 16 до 100 лет!");
                ConsoleHelper.Pause();
                return;
            }
            
        }
    }
}