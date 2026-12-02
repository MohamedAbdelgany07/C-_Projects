using static System.Console;
WriteLine("Welcome in Fizz Buzz Game");
Write("Enter Your number : ");
int number = Convert.ToInt32(ReadLine());
for (int i = 1; i <= number; i++)
{
    switch (i)
    {
        case var n when n % 3 == 0 && n % 5 == 0:
            WriteLine("Fizz Buzz");
            break;

        case var n when n % 3 == 0:
            WriteLine("Fizz");
            break;

        case var n when n % 5 == 0:
            WriteLine("Buzz");
            break;
        default:
            WriteLine(i);
            break;
    }
}
