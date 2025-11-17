using System;
///отправка после изменения

namespace calculatingQuadraticEquation
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //вводим коэффициенты уравнения
            Console.WriteLine("Введи первое число А");
            double a = int.Parse(Console.ReadLine());
            Console.WriteLine("Введи второе число B");
            double b = int.Parse(Console.ReadLine());
            Console.WriteLine("Введи третье число C");
            double c = int.Parse(Console.ReadLine());
            // чтобы решить нужно вычислить дискриминант D
            double x1 = 0;
            double x2 = 0;

            double flag = Calcul(a, b, c, ref x1, ref x2); //ввызов метода Calcul

            if (flag == 1)
            {
                Console.WriteLine($"\nКорни уравнения с коэффициентами a = {a}, b = {b}, c = {c} корни равны: x1 = {x1}, x2 = {x2}.");
            }
            else if (flag == 0)
            {
                Console.WriteLine($"\nКорень уравнения с коэффициентами a = {a}, b = {b}, c = {c} один корень: x1= x2 = {x1} ");
            }
            else if (flag == -1)
            {
                Console.WriteLine($"\nКорней уравнения с коэффициентами a = {a}, b = {b}, c = {c} корней нет");
            }
        }
        //метод расчета корней уравнения
        public static double Calcul(double a, double b, double c, ref double x1, ref double x2)
        {
            double D = (b * b) - (4 * a * c);


            if (D > 0)
            {
                x1 = (-b + Math.Sqrt(D)) / (2 * a); //два корня
                x2 = (-b - Math.Sqrt(D)) / (2 * a);
                return 1;
            }
            else if (D == 0)
            {
                x1 = x2 - b / (2 * a); // корни равны
                return 0;
            }
            else
            {
                return -1; //корней нет
            }
        }
    }
}