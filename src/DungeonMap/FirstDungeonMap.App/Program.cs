using System.Runtime.CompilerServices;
using System.Xml.Schema;
using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        for (int y=0; y<map.GetLength(0);y++)
        {
            for (int x=0;x<map.GetLength(1);x++)
            {
                Console.Write(map[y,x]);
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
        Console.WriteLine($"Wartość z pola (3.1) to: {map[3,1]}");
    }

    private static void Task2()
    {
        char[,] map = new char[20, 4];
        for (int y=0; y<map.GetLength(0);y++)
        {
            for (int x=0;x<map.GetLength(1);x++)
            {
                if (y==0 || y==map.GetLength(0)-1)
                {
                    map[y,x]='#';
                }
                else if (x==0 || x==map.GetLength(1)-1)
                {
                    map[y,x]='#';
                }
                else
                {
                    map[y,x]='.';
                }
            }
        }
        MapRenderer.Print(map);
    }

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 7);
        map[1,10]='>';
        map[4,8]='$';
        MapRenderer.Print(map);
        MapRenderer.PrintLegend();
    }

    private static void Task4()
    {
        char[,] map = DungeonMap.Create(12,7);
        int playerX = 2;
        int playerY = 2;
        MapRenderer.Print(map, playerX, playerY);
    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates = { { 2, 2 }, { 0, 0 }, { 20, 3 }, { 10, 5 } };

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(map, x, y)}, dostępne: {DungeonMap.IsWalkable(map, x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();
        MapRenderer.Print(map, PlayerX, PlayerY);
        Console.WriteLine("\n=== RAPORT ===");
        Console.WriteLine($"Rozmiar: {map.GetLength(1)} x {map.GetLength(0)}");
        Console.WriteLine($"Ściany: {DungeonMap.CountSymbol(map,'#')}");
        Console.WriteLine($"Podłoga: {DungeonMap.CountSymbol(map,'.')}");
        Console.WriteLine($"Skarb: {DungeonMap.CountSymbol(map,'$')}");
        if (DungeonMap.TryFindSymbol(map,'>', out int exitX, out int exitY))
        {
            Console.WriteLine($"Wyjście: ({exitX}, {exitY})");
        }
        else
        {
            Console.WriteLine("Wyjście: brak");
        }
    }

    private static void Task7()
    {
        char[,] map = DungeonMap.Create(16,8);
        int playerX = 2;
        int playerY = 2;
        int[,] wspolrzedne =
        {
            { 3, 5 },
            { 12, 3 },
            { 7, 6 },
            { 6, 2 },
            { 14, 4 },
            { 9, 2 },
            { 5, 3 },
            { 11, 7 }
        };
        for (int i=0; i<wspolrzedne.GetLength(0);i++)
        {
            int x = wspolrzedne[i, 0];
            int y = wspolrzedne[i, 1];
            map[y, x] = '#';
        }
        map[2,8]='>';
        map[6,7]='$';
        map[7,6]='$';
        map[6,14]='$';
        map[1,10]='$';
        if (!DungeonMap.IsWalkable(map, playerX, playerY) || map[playerY, playerX] != '.')
        {
            bool found = false;
            for (int y = 0; y < map.GetLength(0) && !found; y++)
            {
                for (int x = 0; x < map.GetLength(1) && !found; x++)
                {
                    if (map[y, x] == '.')
                    {
                        playerX = x;
                        playerY = y;
                        found = true;
                    }
                }
            }
        }
        Console.WriteLine($"Start gracza: ({playerX}, {playerY})");

        MapRenderer.Print(map, playerX, playerY);
        MapRenderer.PrintLegend();
    }
}
