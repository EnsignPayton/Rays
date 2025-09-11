using System.Numerics;

namespace TSP;

internal static class Program
{
    private const int WIN_WIDTH = 1366;
    private const int WIN_HEIGHT = 768;
    private const int MARGIN_SIZE = 16;
    private const int HEADER_START = 8;
    private const int HEADER_SIZE = 20;

    private const int SIZE = 0x200;

    public static void Main()
    {
        var points = new Vector2[SIZE];
        var scratch = new Vector2[SIZE];
        var colors = new Color[SIZE];
        var state = State.Nearest;
        int waitCounter = 60;
        int iNearest = 0;

        Initialize(points, colors);

        Raylib.InitWindow(WIN_WIDTH, WIN_HEIGHT, "TSP");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            if (waitCounter > 0)
            {
                waitCounter--;
            }
            else
            {
                switch (state)
                {
                    case State.Initializing:
                        Initialize(points, colors);
                        waitCounter = 60;
                        iNearest = 0;
                        state = State.Nearest;
                        break;
                    case State.Nearest:
                        if (iNearest >= SIZE - 1)
                        {
                            waitCounter = 60;
                            state = State._2opt;
                        }
                        else
                        {
                            NearestNeighbor(points, iNearest);
                            iNearest++;
                        }
                        break;
                    case State._2opt:
                        if (!Run2opt(points, scratch))
                        {
                            waitCounter = 300;
                            state = State.Initializing;
                        }
                        break;
                }
            }

            var dist = GetDistance(points);

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            for (int i = 0; i < SIZE; i++)
            {
                var iNext = i == SIZE - 1 ? 0 : i + 1;
                Raylib.DrawLineV(points[i], points[iNext], Color.White);

                Raylib.DrawCircleV(points[i], 2f, colors[i]);
            }

            Raylib.DrawText($"Total Distance: {dist:F3}",
                MARGIN_SIZE, HEADER_START, HEADER_SIZE, Color.White);

            Raylib.EndDrawing();
        }
    }

    private static void Initialize(Vector2[] points, Color[] colors)
    {
        Span<byte> buf = stackalloc byte[3];
        for (int i = 0; i < SIZE; i++)
        {
            points[i] = new Vector2(
                Random.Shared.Next(MARGIN_SIZE, WIN_WIDTH - MARGIN_SIZE),
                Random.Shared.Next(MARGIN_SIZE + HEADER_SIZE, WIN_HEIGHT - MARGIN_SIZE));

            Random.Shared.NextBytes(buf);
            colors[i] = new Color(buf[0], buf[1], buf[2]);
        }
    }

    private static void NearestNeighbor(Vector2[] points, int i)
    {
        var minDist = float.PositiveInfinity;
        var minJ = -1;
        for (int j = i + 1; j < SIZE; j++)
        {
            var dist = Vector2.Distance(points[i], points[j]);
            if (dist < minDist)
            {
                minDist = dist;
                minJ = j;
            }
        }

        (points[i + 1], points[minJ]) = (points[minJ], points[i + 1]);
    }

    private static bool Run2opt(Vector2[] points, Vector2[] scratch)
    {
        bool swapped = false;
        var dist = GetDistance(points);
        for (int i = 0; i < SIZE - 2; i++)
        {
            for (int j = i + 1; j < SIZE - 1; j++)
            {
                Swap2opt(points, i, j, scratch);
                var newDist = GetDistance(scratch);
                if (newDist < dist)
                {
                    Array.Copy(scratch, points, SIZE);
                    dist = newDist;
                    swapped = true;
                }
            }
        }

        return swapped;
    }

    private static void Swap2opt(Vector2[] points, int v1, int v2, Vector2[] result)
    {
        for (int i = 0; i < v1; i++)
        {
            result[i] = points[i];
        }

        for (int i = v1, j = v2; i <= v2; i++, j--)
        {
            result[i] = points[j];
        }

        for (int i = v2 + 1; i < SIZE; i++)
        {
            result[i] = points[i];
        }
    }

    private static float GetDistance(Vector2[] points)
    {
        float result = 0f;
        for (int i = 0; i < SIZE; i++)
        {
            var iNext = i == SIZE - 1 ? 0 : i + 1;
            var dist = Vector2.Distance(points[i], points[iNext]);
            result += dist;
        }

        return result;
    }
}

enum State
{
    Initializing,
    Nearest,
    _2opt,
}