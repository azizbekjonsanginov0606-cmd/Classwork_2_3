// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

int rekursion(int n)
{
    if (n == 1)
        return n;
    else
        return n * rekursion(n-1);
}
int n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(rekursion(n));