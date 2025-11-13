using System;

namespace SinifTasklar
{
    public class Program
    {
        public delegate bool NumberFilter(int n);
        public delegate int Compare (int a, int b);
        public delegate void Logger(string text);
        static void Main(string[] args)
        {
            #region Task1
            //int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, -5 };

            //NumberFilter evenNum = n => n % 2 == 0;
            //List<int> cutEdedler = ApplyFilter(num, evenNum);
            //Console.WriteLine(string.Join(",", cutEdedler));


            //NumberFilter oddNum = n => n % 2 == 1;
            //List<int> tekEdedler = ApplyFilter(num, oddNum);
            //Console.WriteLine(string.Join(",",tekEdedler));


            //NumberFilter filter3 = n => n >= 0;
            //List<int> boyukEdedler = ApplyFilter(num, filter3);
            //Console.WriteLine(string.Join(",",boyukEdedler));

            //NumberFilter filter4 = n => n <= 0;
            //List<int> menfiEdedler = ApplyFilter(num, filter4);
            //Console.WriteLine(string.Join(",",menfiEdedler));
            #endregion
            #region Task2
            //int[] arr = { 1, 5, 0, 2, 6, 3, 7, 4, -5, -2 };

            //Compare filter1 = (a, b) => a.CompareTo(b);
            //CustomSort(arr, filter1);
            //Console.WriteLine(string.Join(",", arr));


            //Compare filter2 = (a, b) => b.CompareTo(a);
            //CustomSort(arr, filter2);
            //Console.WriteLine(string.Join(",", arr));

            //Compare filter3 = (a, b) =>
            //{
            //    if (a % 2 != 0 && b % 2 == 0)
            //    {
            //        return -1;
            //    }
            //    if (a % 2 == 0 && b % 2 != 0)
            //    {
            //        return 1;
            //    }
            //    return a.CompareTo(b);
            //};
            //CustomSort(arr, filter3);
            //Console.WriteLine(string.Join(",", arr));

            //Compare filter4 = (a, b) => Math.Abs(a).CompareTo(Math.Abs(b));
            //CustomSort(arr, filter4);
            //Console.WriteLine(string.Join(",", arr));
            #endregion
            #region Task3
            LogMessage("Bu bir adi mesajdır.", LogToConsole);
            LogMessage("Bu mesaj zamanla birlikde gosterilecekdir.", LogWithTime);
            LogMessage("BU MESAJ BÖYÜK HERFLERLEDIR.", LogToUpper);
            LogMessage("Bu fayla yazılacaq mesajdır.", LogToFile);
            #endregion
        }
        #region Task1
        //public static List<int> ApplyFilter(int[] numbers,NumberFilter filter)
        //{   
        //    List<int> result = new List<int>();
        //    foreach (int n in numbers)
        //    {
        //        if (filter(n))
        //            result.Add(n);
        //    }
        //    return result;
        //}
        #endregion
        #region Task2

        //public static void CustomSort(int[] arr, Compare cmp)
        //{
        //    Array.Sort(arr, new Comparison<int>((x, y) => cmp(x, y)));
        //}
        #endregion
        #region Task3
        public static void LogMessage(string text,Logger logger)
        {
            logger(text);
        }
        public static void LogToConsole(string text)
        {
            Console.WriteLine(text);
        }

        public static void LogWithTime(string text)
        {
            Console.WriteLine($"{DateTime.Now}: {text}");
        }

        public static void LogToUpper(string text)
        {
            Console.WriteLine(text.ToUpper());
        }

        public static void LogToFile(string text)
        {
            Console.WriteLine("File yazıldı: " + text);
        }
        #endregion
    }
}

//1ci task
//Bir delegate yarat ki, integer array-dən istənilən filtr şərtinə görə elementləri seçsin.Teleb
//TELEB
//Aşağıdakı imzaya uyğun delegate yarat:
//delegate bool NumberFilter(int n);
//Metod yaz:
//List<int> ApplyFilter(int[] numbers, NumberFilter filter)
//Fərqli filterlər göndərilərsə, nəticə dəyişməlidir:
//cüt ədədlər
//tək ədədlər
//0-dan böyük ədədlər
//mənfi ədədlər


//Task2
//Bir sort metodu yaz, amma sıralama qaydasını delegate təyin etsin.
//Teleb
//Delegate imzası belə olsun:
//delegate int Compare(int a, int b);
//Bir metod yaz:
//void CustomSort(int[] arr, Compare cmp)
//Tələbənin yazacağı compare funksiyasından asılı olaraq sort belə işləməlidir:
//artan sıralama
//azalan sıralama
//tək ədədlər əvvəl gəlsin, sonra cütlər
//modul dəyərə görə sıralama (|x| kiçik olan əvvəl gəlsin)

//Task3
//Kiçik bir logger sistemi qur.

//Teleb
//Delegate:
//delegate void Logger(string text);
//Bir metod yaz:
//void LogMessage(string text, Logger logger)
//Fərqli logger tipləri tələbə tərəfindən yazılsın:
//Konsola adi yazan
//Mesajı zaman ilə birlikdə yazan
//Mesajı böyük hərflərlə yazan
//Mesajı fayla yazan (simulyasiya — sadəcə “file yazıldı” desin)
