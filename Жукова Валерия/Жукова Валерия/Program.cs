
Console.WriteLine("Введите начальную скорость");
double V0=Convert.ToDouble(Console.ReadLine());
Console.WriteLine("введите ускорение");
double a = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("введите время");
double t = Convert.ToDouble(Console.ReadLine());
if (t>= 0)
{
    double S = V0 * t + a * t * t / 2;
    Console.WriteLine(S);
}
else
{
    Console.WriteLine("ошибка");
}