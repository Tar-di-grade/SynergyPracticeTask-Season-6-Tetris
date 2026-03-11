public class Shape
{
    public int[,] Matrix { get; private set; }
    public int Width => Matrix.GetLength(1);
    public int Height => Matrix.GetLength(0);

    public Shape(int[,] matrix)
    {
        Matrix = matrix;
    }

    public Shape Rotate()
    {
        int[,] rotated = new int[Width, Height];
        for (int row = 0; row < Height; row++)
        {
            for (int col = 0; col < Width; col++)
            {
                rotated[col, Height - row - 1] = Matrix[row, col];
            }
        }
        return new Shape(rotated);
    }
}