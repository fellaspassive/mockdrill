﻿using System;
using System.Threading;

namespace RobotCleaner
{
  public class Map
  {
    private enum CellType { Empty, Dirt, Obstacle, Cleaned };
    private CellType[,] _grid;
    public int Width { get; private set; }
    public int Height { get; private set; }

    public Map(int width, int height)
    {
      this.Width = width;
      this.Height = height;
      _grid = new CellType[width, height];
      for (int x = 0; x < width; x++)
      {
        for (int y = 0; y < height; y++)
          _grid[x, y] = CellType.Empty;
      }
    }

    public bool IsInBounds(int x, int y)
    {
      return x >= 0 && x < this.Width && y >= 0 && y < this.Height;
    }

    public bool IsDirt(int x, int y)
    {
      return IsInBounds(x, y) && _grid[x, y] == CellType.Dirt;
    }

    public bool IsObstacle(int x, int y)
    {
      return IsInBounds(x, y) && _grid[x, y] == CellType.Obstacle;
    }

    public void AddObstacle(int x, int y)
    {
      if (IsInBounds(x, y))
        _grid[x, y] = CellType.Obstacle;
    }

    public void AddDirt(int x, int y)
    {
      if (IsInBounds(x, y))
        _grid[x, y] = CellType.Dirt;
    }

    public void Clean(int x, int y)
    {
      if (IsInBounds(x, y))
        _grid[x, y] = CellType.Cleaned;
    }

    public void Display(int robotX, int robotY)
    {
      Console.Clear();
      Console.WriteLine("Vacuum cleaner robot simulation");
      Console.WriteLine("--------------------------------");
      Console.WriteLine("Legends: #=Obstacles, D=Dirt, .=Empty, R=Robot, C=Cleaned");

      for (int y = 0; y < this.Height; y++)
      {
        for (int x = 0; x < this.Width; x++)
        {
          if (x == robotX && y == robotY)
            Console.Write("R ");
          else
          {
            switch (_grid[x, y])
            {
              case CellType.Empty: Console.Write(". "); break;
              case CellType.Dirt: Console.Write("D "); break;
              case CellType.Obstacle: Console.Write("# "); break;
              case CellType.Cleaned: Console.Write("C "); break;
            }
          }
        }
        Console.WriteLine();
      }
      Thread.Sleep(200);
    }
  }

  public interface IStrategy
  {
    void Clean(Robot robot);
  }

  public class Robot
  {
    private readonly Map _map;
    private readonly IStrategy _strategy;

    public int X { get; private set; }
    public int Y { get; private set; }

    public Map Map => _map;

    public Robot(Map map, IStrategy strategy)
    {
      _map = map;
      _strategy = strategy;

      X = map.Width / 2;
      Y = map.Height / 2;
    }

    public bool Move(int newX, int newY)
    {
      if (_map.IsInBounds(newX, newY) && !_map.IsObstacle(newX, newY))
      {
        X = newX;
        Y = newY;
        _map.Display(X, Y);
        return true;
      }
      return false;
    }

    public void CleanCurrentSpot()
    {
      if (_map.IsDirt(X, Y))
      {
        _map.Clean(X, Y);
        _map.Display(X, Y);
      }
    }

    public void StartCleaning()
    {
      _map.Display(X, Y); // show starting position
      _strategy.Clean(this);
    }
  }

  public class SomeStrategy : IStrategy
  {
    public void Clean(Robot robot)
    {
      int direction = 1;
      for (int y = 0; y < robot.Map.Height; y++)
      {
        int startX = (direction == 1) ? 0 : robot.Map.Width - 1;
        int endX = (direction == 1) ? robot.Map.Width : -1;

        for (int x = startX; x != endX; x += direction)
        {
          robot.Move(x, y);
          robot.CleanCurrentSpot();
        }
        direction *= -1;
      }
    }
  }

  public class PerimeterHuggerStrategy : IStrategy
  {
    public void Clean(Robot robot)
    {
      while (robot.Move(robot.X + 1, robot.Y))
        robot.CleanCurrentSpot();

      while (robot.Move(robot.X, robot.Y + 1))
        robot.CleanCurrentSpot();

      while (robot.Move(robot.X - 1, robot.Y))
        robot.CleanCurrentSpot();

      while (robot.Move(robot.X, robot.Y - 1))
        robot.CleanCurrentSpot();

      robot.CleanCurrentSpot();
    }
  }

  public class SpiralStrategy : IStrategy
  {
    public void Clean(Robot robot)
    {
      int step = 1;
      int direction = 0; // 0=right, 1=down, 2=left, 3=up

      int centerX = robot.X;
      int centerY = robot.Y;

      robot.Map.Clean(centerX, centerY);
      robot.Map.Display(centerX, centerY);

      while (true)
      {
        for (int i = 0; i < 2; i++)
        {
          for (int s = 0; s < step; s++)
          {
            int newX = robot.X;
            int newY = robot.Y;

            switch (direction)
            {
              case 0: newX++; break;
              case 1: newY++; break;
              case 2: newX--; break;
              case 3: newY--; break;
            }

            if (!robot.Move(newX, newY))
              return;

            robot.CleanCurrentSpot();
          }
          direction = (direction + 1) % 4;
        }
        step++;
        if (step > Math.Max(robot.Map.Width, robot.Map.Height))
          break;
      }
    }
  }

  public class Program
  {
    public static void Main(string[] args)
    {
      Map map = new Map(20, 10);

      map.AddDirt(0, 0);
      map.AddDirt(19, 0);
      map.AddDirt(19, 9);
      map.AddDirt(0, 9);
      map.AddObstacle(10, 5);

      // IStrategy strategy = new PerimeterHuggerStrategy();
      IStrategy strategy = new SpiralStrategy();

      Robot robot = new Robot(map, strategy);
      robot.StartCleaning();

      Console.WriteLine("Cleaning completed.");
    }
  }
}
