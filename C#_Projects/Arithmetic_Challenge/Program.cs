using static System.Console;

Write("Enter Your First number : ");
int first = Convert.ToInt32(ReadLine());

Write("Enter Your Second Number : ");
int second = Convert.ToInt32(ReadLine());

Write("Choose Your Operation [*,-,+,/,%] : ");
string operation = ReadLine() ?? "";

int actualAnswer = 0;

switch (operation)
{
    case "+":
        int expectedSum = first + second;
        Write($"What's '{first} + {second}' : ");
        actualAnswer = Convert.ToInt32(ReadLine());

        while (actualAnswer != expectedSum)
        {
            Write("Wrong answer! Try again : ");
            actualAnswer = Convert.ToInt32(ReadLine());
        }
        WriteLine("Correct!");
        break;

    case "-":
        int expectedSub = first - second;
        Write($"What's '{first} - {second}' : ");
        actualAnswer = Convert.ToInt32(ReadLine());

        while (actualAnswer != expectedSub)
        {
            Write("Wrong answer! Try again : ");
            actualAnswer = Convert.ToInt32(ReadLine());
        }
        WriteLine("Correct!");
        break;

    case "*":
        int expectedMul = first * second;
        Write($"What's '{first} * {second}' : ");
        actualAnswer = Convert.ToInt32(ReadLine());

        while (actualAnswer != expectedMul)
        {
            Write("Wrong answer! Try again : ");
            actualAnswer = Convert.ToInt32(ReadLine());
        }
        WriteLine("Correct!");
        break;

    case "/":
        if (second == 0)
        {
            WriteLine("Cannot divide by zero!");
            break;
        }
        int expectedDiv = first / second;
        Write($"What's '{first} / {second}' : ");
        actualAnswer = Convert.ToInt32(ReadLine());

        while (actualAnswer != expectedDiv)
        {
            Write("Wrong answer! Try again : ");
            actualAnswer = Convert.ToInt32(ReadLine());
        }
        WriteLine("Correct!");
        break;

    case "%":
        if (second == 0)
        {
            WriteLine("Cannot modulo by zero!");
            break;
        }
        int expectedMod = first % second;
        Write($"What's '{first} % {second}' : ");
        actualAnswer = Convert.ToInt32(ReadLine());

        while (actualAnswer != expectedMod)
        {
            Write("Wrong answer! Try again : ");
            actualAnswer = Convert.ToInt32(ReadLine());
        }
        WriteLine("Correct!");
        break;

    default:
        WriteLine("This isn't Operation!");
        break;
}