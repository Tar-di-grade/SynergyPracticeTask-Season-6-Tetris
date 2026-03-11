using System;
using System.Linq;

public class GameField
{
    private const char EmptyCellChar = ' ';
    private const char FilledCellChar = '#';

    public int Width { get; }
    public int Height { get; }

    private int[,] field;

    public GameField(int width, int height)
    {
        Width = width;
        Height = height;
        field = new int[height, width];
    }

    public bool CanPlace(Shape shape, int x, int y)
    {
        for (int r = 0; r < shape.Height; r++)
        {
            for (int c = 0; c < shape.Width; c++)
            {
                if (shape.Matrix[r, c] == 1)
                {
                    int newX = x + c;
                    int newY = y + r;

                    if (newX < 0 || newX >= Width || newY < 0 || newY >= Height)
                        return false;

                    if (field[newY, newX] == 1)
                        return false;
                }
            }
        }
        return true;
    }

    public void Place(Shape shape, int x, int y)
    {
        for (int r = 0; r < shape.Height; r++)
        {
            for (int c = 0; c < shape.Width; c++)
            {
                if (shape.Matrix[r, c] == 1)
                {
                    field[new int[] { y + r, Height - 1 }.Min(), x + c] = 1;
                }
            }
        }
    }

    public void ClearLine(int lineIndex)
    {
        for (int i = lineIndex; i > 0; i--)
        {
            for (int j = 0; j < Width; j++)
            {
                field[i, j] = field[i - 1, j];
            }
        }

        for (int j = 0; j < Width; j++)
        {
            field[0, j] = 0;
        }
    }

    public void RemoveCompletedLines()
    {
        for (int i = Height - 1; i >= 0; i--)
        {
            bool lineFull = true;
            for (int j = 0; j < Width; j++)
            {
                if (field[i, j] == 0)
                {
                    lineFull = false;
                    break;
                }
            }
            if (lineFull)
            {
                ClearLine(i);
                i++; // повторяем проверку той же строки после сдвига
            }
        }
    }

    public void DrawWithShape(Shape shape, int x, int y)
    {
        Console.Clear();

        // Создаем временное поле для отрисовки
        char[,] screen = new char[Height, Width];
        for (int r = 0; r < Height; r++)
            for (int c = 0; c < Width; c++)
                screen[r, c] = field[r, c] == 1 ? FilledCellChar : EmptyCellChar;

        // Рисуем текущую фигуру поверх
        for (int r = 0; r < shape.Height; r++)
        {
            for (int c = 0; c < shape.Width; c++)
            {
                if (shape.Matrix[r, c] == 1)
                {
                    int drawX = x + c;
                    int drawY = y + r;
                    if (drawX >= 0 && drawX < Width && drawY >= 0 && drawY < Height)
                        screen[drawY, drawX] = FilledCellChar;
                }
            }
        }

        // Выводим на экран
        for (int r = 0; r < Height; r++)
        {
            Console.Write('|');
            for (int c = 0; c < Width; c++)
            {
                Console.Write(screen[r, c]);
            }
            Console.WriteLine('|');
        }

        Console.WriteLine(new string('-', Width + 2));
    }

    public bool IsGameOver()
    {
        for (int c = 0; c < Width; c++)
        {
            if (field[0, c] == 1)
                return true;
        }
        return false;
    }
}