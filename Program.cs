//задача 1 част 1

string word = Console.ReadLine();
int n = int.Parse(Console.ReadLine());
string result = "";
for (int i = 0; i < n; i++)
{
    if (i > 0)
    {

        result += " - ";
    }
    result += word;
}
Console.WriteLine(result);