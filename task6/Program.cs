// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
int Reverse(int n, int rev = 0)
{
    if (n == 0)
        return rev;
    else
    {
        rev = rev * 10 + n % 10;
        return Reverse(n / 10, rev);
    }
}
int n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(Reverse(n));

