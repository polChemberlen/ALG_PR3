namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //сложение вычитание деление умножение

            Console.WriteLine("Введите число A");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(" ");

            Console.WriteLine("Введите число B");
            double B = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(" ");

            Console.WriteLine("Для выбора действия введите его номер. Действия: ");
            Console.WriteLine(" ");
            Console.WriteLine("1 Сложение A + B");
            Console.WriteLine("2 Вычитание A - B");
            Console.WriteLine("3 Умножение A * B");
            Console.WriteLine("4 Деление A / B");
            Console.WriteLine("5 Остаток после деления A / B");
            Console.WriteLine("6 Возведение A в степень B");
            Console.WriteLine("7 Извлечение корня степение A из числа B");
            Console.WriteLine(" ");

            string oper = Console.ReadLine();


            switch (oper)
            {
                case "1":
                    Console.WriteLine($"{A} + {B} = {A + B}");
                    break;

                case "2":
                    Console.WriteLine($"{A} - {B} = {A - B}");
                    break;

                case "3":
                    Console.WriteLine($"{A} * {B} = {A * B}");
                    break;

                case "4":
                    Console.WriteLine($"{A} / {B} = {A / B}");
                    break;

                //остаток
                case "5":
                    Console.WriteLine($"Остаток после {A} / {B} составляет {A % B}");
                    break;

                //степень
                case "6":
                    Console.WriteLine($"{A}, возведенное в степень {B} это {Math.Pow(A, B)}");
                    break;

                //корень
                case "7":
                    Console.WriteLine($"Корень степени {A}, извлеченный из {B} это {Math.Pow(B, 1 / A)}");
                    break;

                default:
                    Console.WriteLine("Вы ввели неверный номер действия");
                    break;

            }
            Console.WriteLine("");


            //квадоратное уравнение
            Console.WriteLine("Квадратное уравнение вида ax^2+bx+c=0");
            Console.WriteLine("");

            Console.WriteLine("Введите a (должно быть больше 0)");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите b");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите c");
            double c = Convert.ToDouble(Console.ReadLine());

            double D = Math.Pow(b, 2) - 4 * a * c;

            switch (D)
            {
                case > 0:
                    double x1 = (b * -1 + Math.Sqrt(D)) / (2 * a);
                    double x2 = (b * -1 - Math.Sqrt(D)) / (2 * a);
                    Console.WriteLine($"Ответ: X1 = {x1}, X2 = {x2}");
                    break;

                case 0:
                    double x = (b * -1 + Math.Sqrt(D)) / (2 * a);
                    Console.WriteLine($"Ответ: X = {x}");
                    break;

                case < 0:
                    Console.WriteLine("Ответ: нет корней");
                    break;

                default:
                    Console.WriteLine("Произошла ошибка");
                    break;

            }

            Console.ReadLine();
        }

    }
}