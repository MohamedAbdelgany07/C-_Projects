using static System.Console;
while (true)
{
    
    Write("Enter A Number : ");
     int number = Convert.ToInt32(ReadLine());
    
    for (int i = 1; i <= 10; i++)
    {
        WriteLine($"{i} * {number} = {i * number}");
    }
    Write("If You are a finsh Write a 'done'  or if not Don't Wrint anything :");
    string end = ReadLine();
    if(end?.Trim().ToLower() == "done")
    {
        break;
    }
    else
    {
        continue;
    }
}
