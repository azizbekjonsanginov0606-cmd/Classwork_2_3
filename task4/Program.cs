// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
void PrintFromNumberToOne(int number)
{
    if (number < 1){
    Console.WriteLine();
        return;
    }
    Console.Write(number+" ");
    PrintFromNumberToOne(number - 1);
}
int n = Convert.ToInt32(Console.ReadLine());
PrintFromNumberToOne(n);