
namespace UniversitySystem.Utils {
    public static class ConsoleHelper {
        public static void ShowHeader(string title) {
            Console.Clear();
            System.Console.WriteLine($"{title}");
        }
        public static void ShowSeparator() {
            System.Console.WriteLine("------------------------------");
        }
        public static void Pause() {
            System.Console.WriteLine();
            System.Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        public static int ReadInt(string prompt) {
            while (true) {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (int.TryParse(input, out int result)) {
                    return result;
                }
                System.Console.WriteLine("Ошибка! Введите целое число");
            }
        }
        public static string ReadString(string prompt)
        {
            System.Console.WriteLine(prompt);
            return Console.ReadLine() ?? "";
        }
        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine($"✅ {message}");
            Console.ResetColor();
        }
        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"❌ {message}");
            Console.ResetColor();
        }
                public static void ShowInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine($"👁‍🗨 {message}");
            Console.ResetColor();
        }
    }
}