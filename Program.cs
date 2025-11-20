try
{
   Console.Write("Введите n:");
   int n = int.Parse(Console.ReadLine());
   Console.Write("Введите x:");
   double x = double.Parse(Console.ReadLine());
   double s = 0;
   for (int i = 1; i <= n; i++)
   {
       s += x * Math.Sin(i * Math.PI / 4) * Math.Pow(x, i - 1);
   }
   Console.WriteLine($"S={s:F2}");
}
catch (Exception ex)
{
   Console.WriteLine(ex.Message);
}