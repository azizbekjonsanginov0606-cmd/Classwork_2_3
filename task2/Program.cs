// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
int fibonacci(int n)
{
    if (n == 0)
        return 0;
    else if (n == 1)
        return 1;
    else
        return fibonacci(n - 1) + fibonacci(n - 2);
}
int n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(fibonacci(n));