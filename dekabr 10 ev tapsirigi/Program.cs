using System;
using System.Linq;
using System.Text;

namespace Tapshiriqlar
{
    class Program
    {
        // 1. Array null olmamalıdır (assign olunmalıdır), mənfiləri müsbətə çevirir
        static int[] MakePositive(int[] arr)
        {
            if (arr == null)
                throw new ArgumentNullException(nameof(arr), "Array əvvəlcədən assign olunmalıdır!");

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < 0)
                    arr[i] = -arr[i];   // və ya Math.Abs(arr[i])
            }
            return arr;
        }

        // 2. Repeat: count verilməsə 1 dəfə yazılır
        static string Repeat(string word, int count = 1)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < count; i++)
                sb.Append(word);
            return sb.ToString();
        }

        // 3. Təkrarlanan karakterləri silir (ilk gələn qalır)
        static string RemoveDuplicateChars(string text)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (sb.ToString().IndexOf(c) == -1)
                    sb.Append(c);
            }
            return sb.ToString();
        }

        // 4. Boşluqlara görə sözləri ayrı-ayrı yazdırır
        static void PrintWords(string text)
        {
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
                Console.WriteLine(word);
        }

        // 5. İlk 4 hərfi yazdırır (4-dən qısadırsa hamısını)
        static void PrintFirstFour(string text)
        {
            if (text.Length < 4)
                Console.WriteLine(text);
            else
                Console.WriteLine(text.Substring(0, 4));
        }

        // 6. Email-in domain hissəsi
        static string GetDomain(string email)
        {
            int index = email.IndexOf('@');
            if (index == -1)
                return "Email düzgün deyil!";
            return email.Substring(index + 1);
        }

        // 7. Yalnız hərflərdən ibarətdirmi?
        static bool IsOnlyLetters(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                    return false;
            }
            return true;
        }

        // 8. İlk hərf böyük, qalanları kiçik
        static string Capitalize(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;
            return text.Substring(0, 1).ToUpper() + text.Substring(1).ToLower();
        }

        // 9. Fullname siyahısından name siyahısı
        static string[] GetNames(string[] fullNames)
        {
            string[] names = new string[fullNames.Length];
            for (int i = 0; i < fullNames.Length; i++)
            {
                names[i] = fullNames[i].Split(' ')[0];
            }
            return names;
        }

        static void Main(string[] args)
        {
            // 1
            int[] numbers = { 5, -3, 8, -10, 0, -1 };
            int[] result = MakePositive(numbers);
            Console.WriteLine("1) " + string.Join(", ", result));

            // 2
            Console.WriteLine("2) " + Repeat("Ha!"));
            Console.WriteLine("   " + Repeat("Ha!", 2));
            Console.WriteLine("   " + Repeat("Ha!", 3));

            // 3
            Console.WriteLine("3) " + RemoveDuplicateChars("programming"));   // progamin

            // 4
            Console.WriteLine("4)");
            PrintWords("Mən C# öyrənirəm");

            // 5
            Console.Write("5) ");
            PrintFirstFour("Programlasdirma");   // Prog

            // 6
            Console.WriteLine("6) " + GetDomain("test@code.edu.az"));   // code.edu.az

            // 7
            Console.WriteLine("7) " + IsOnlyLetters("Salam"));    // True
            Console.WriteLine("   " + IsOnlyLetters("Salam1"));   // False

            // 8
            Console.WriteLine("8) " + Capitalize("saLAm nEceSen"));   // Salam necesen

            // 9
            string[] fullNames = { "Əli Məmmədov", "Aysel Həsənova", "Elvin Quliyev" };
            string[] names = GetNames(fullNames);
            Console.WriteLine("9) " + string.Join(", ", names));   // Əli, Aysel, Elvin

            Console.ReadLine();
        }
    }
}