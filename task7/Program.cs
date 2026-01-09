// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World! ");
void PrintStars(int n)
{
    if (n == 0){
        Console.WriteLine();
        return;
    }
    Console.Write("*");
    PrintStars(n - 1);
}
int n = Convert.ToInt32(Console.ReadLine());
PrintStars(n);