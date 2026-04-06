string InTxt = Console.ReadLine();
int Students;
InTxt = InTxt.Trim();
Students = Int32.Parse(InTxt);
int Ls;


HashSet<string>List = new HashSet<string>();
HashSet<string> All = new HashSet<string>();
HashSet<string> Total = new HashSet<string>();

All.Clear();
Total.Clear();

InTxt = Console.ReadLine();
InTxt = InTxt.Trim();
Ls = Int32.Parse(InTxt);
List.Clear();
for (int j = 0; j < Ls; j++)
{
    InTxt = Console.ReadLine();
    InTxt = InTxt.Trim();
    List.Add(InTxt);
}

All.UnionWith(List);
Total.UnionWith(List);

for (int i = 1; i < Students; i++)
{
    InTxt = Console.ReadLine();
    InTxt = InTxt.Trim();
    Ls = Int32.Parse(InTxt);
    List.Clear();
    for (int j = 0; j < Ls; j++) 
    {
        InTxt = Console.ReadLine();
        InTxt = InTxt.Trim();
        List.Add(InTxt);
    }
    All.IntersectWith(List);
    Total.UnionWith(List);
}

Console.WriteLine(All.Count);

foreach (string item in All)
{
    Console.WriteLine(item);

}

Console.WriteLine(Total.Count);

foreach (string item in Total)
{
    Console.WriteLine(item);

}

