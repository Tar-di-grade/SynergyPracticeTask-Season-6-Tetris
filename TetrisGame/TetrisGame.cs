using System;
using System.Threading;

public class TetrisGame
{
    private const int FieldWidth = 10;
    private const int FieldHeight = 20;
    private const int GameDelayMs = 300; // Падение фигуры
    private const int InputDelayMs = 10;  // Максимально частая проверка нажатий

    private GameField field;
    private Shape currentShape;
    private int currentX, currentY;

    private Random random = new Random();

    private bool leftPressed, rightPressed, downPressed, rotatePressed;
    private bool gameRunning = true;

    private readonly object inputLock = new object();

    private Shape[] shapes = new Shape[]
    {
        new Shape(new int[,] { { 1, 1 }, { 1, 1 } }), // O
        new Shape(new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }), // T
        new Shape(new int[,] { { 1, 1, 0 }, { 0, 1, 1 } }), // Z
        new Shape(new int[,] { { 0, 1, 1 }, { 1, 1, 0 } }), // S
        new Shape(new int[,] { { 1, 1, 1, 1 } }), // I
        new Shape(new int[,] { { 1, 0, 0 }, { 1, 1, 1 } }), // L
        new Shape(new int[,] { { 0, 0, 1 }, { 1, 1, 1 } })  // J
    };

    public void Run()
    {
        Console.CursorVisible = false;

        StartInputHandler();   // Отдельный поток для считывания нажатий
        StartMoveHandler();    // Для движения ← → ↑ ↓
        GameLoop();            // Основной цикл игры
    }

    private void GameLoop()
    {
        while (true)
        {
            StartGame();
            gameRunning = true;

            while (gameRunning)
            {
                MoveDown();
                DrawFrame();
                Thread.Sleep(GameDelayMs);
            }

            Console.SetCursorPosition(0, FieldHeight + 1);
            Console.WriteLine("Игра окончена! Нажмите любую клавишу чтобы начать заново...");
            Console.ReadKey(true);
        }
    }

    private void DrawFrame()
    {
        Console.SetCursorPosition(0, 0);
        field.DrawWithShape(currentShape, currentX, currentY);
    }

    private void StartInputHandler()
    {
        new Thread(() =>
        {
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;

                    lock (inputLock)
                    {
                        switch (key)
                        {
                            case ConsoleKey.LeftArrow: leftPressed = true; break;
                            case ConsoleKey.RightArrow: rightPressed = true; break;
                            case ConsoleKey.DownArrow: downPressed = true; break;
                            case ConsoleKey.UpArrow: rotatePressed = true; break;
                        }
                    }
                }
                else
                {
                    Thread.Sleep(1); // Минимальная нагрузка
                }
            }
        })
        { IsBackground = true }.Start();
    }

    private void StartMoveHandler()
    {
        new Thread(() =>
        {
            while (true)
            {
                lock (inputLock)
                {
                    if (leftPressed && field.CanPlace(currentShape, currentX - 1, currentY))
                    {
                        currentX--;
                        leftPressed = false;
                    }

                    if (rightPressed && field.CanPlace(currentShape, currentX + 1, currentY))
                    {
                        currentX++;
                        rightPressed = false;
                    }

                    if (downPressed)
                    {
                        while (field.CanPlace(currentShape, currentX, currentY + 1)) currentY++;
                        downPressed = false;
                    }

                    if (rotatePressed)
                    {
                        Shape rotated = currentShape.Rotate();
                        if (field.CanPlace(rotated, currentX, currentY))
                            currentShape = rotated;
                        rotatePressed = false;
                    }
                }

                Thread.Sleep(InputDelayMs); // Очень быстрая реакция на кнопки
            }
        })
        { IsBackground = true }.Start();
    }

    private void StartGame()
    {
        field = new GameField(FieldWidth, FieldHeight);
        SpawnNewShape();
    }

    private void SpawnNewShape()
    {
        currentShape = shapes[random.Next(shapes.Length)];
        currentX = FieldWidth / 2 - currentShape.Width / 2;
        currentY = 0;

        if (!field.CanPlace(currentShape, currentX, currentY))
        {
            gameRunning = false;
        }
    }

    private bool MoveDown()
    {
        if (field.CanPlace(currentShape, currentX, currentY + 1))
        {
            currentY++;
            return true;
        }
        else
        {
            field.Place(currentShape, currentX, currentY);
            field.RemoveCompletedLines();
            SpawnNewShape();
            if (!field.CanPlace(currentShape, currentX, currentY))
            {
                gameRunning = false;
            }
            return gameRunning;
        }
    }
}