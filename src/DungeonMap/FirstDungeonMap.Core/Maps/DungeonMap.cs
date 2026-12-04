namespace FirstDungeonMap.Core.Maps;

public static class DungeonMap
{
    public static char[,] Create(int width, int height)
    {
        if (width <3 || height <3)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Mapa musi mieć co najmniej 3x3.");
        }
        char[,] map = new char[height, width];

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
        return map;
    }

    public static char[,] CreateSample()
    {
        char[,] map = Create(12, 7);
        map[1, 10] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        return map;
    }

    public static bool IsInside(char[,] map, int x, int y)
    {
        if (x>=0 && x<map.GetLength(1) && y>=0 && y< map.GetLength(0))
        {
            return true;
        }
        return false;
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {
        if ( IsInside(map,x,y) && map[y,x]!='#')
        {
            return true;
        }
        return false;
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        int sum=0;
        for (int y=0; y<map.GetLength(0);y++)
        {
            for (int x=0; x<map.GetLength(1);x++)
            {
                if ( map[y,x]==symbol)
                {
                    sum++;
                }
            }
        }
        return sum;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        for (int y=0; y<map.GetLength(0);y++)
        {
            for (int x=0; x<map.GetLength(1);x++)
            {
                if ( map[y,x]==symbol)
                {
                    foundX=x;
                    foundY=y;
                    return true;
                }
            }
        }
        foundX = -1;
        foundY = -1;
        return false;
    }
}
