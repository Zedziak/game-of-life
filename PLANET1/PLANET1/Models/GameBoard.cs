using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLANET1.Models
{
    public class GameBoard
    {
        public Cell[,] Cells { get; private set; }
        public int Width { get; }
        public int Height { get; }
        public GameRules Rules { get; }

        public int Generation { get; private set; }
        public int Births { get; private set; }
        public int Deaths { get; private set; }

        private readonly bool[,] _nextStateBuffer;

        public GameBoard(int width, int height)
        {
            Width = width;
            Height = height;

            Cells = new Cell[Width, Height];
            _nextStateBuffer = new bool[Width, Height];
            Rules = new GameRules("B3/S23");

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Cells[x, y] = new Cell(x, y);
                }
            }
        }

        public void Clear()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Cells[x, y].IsAlive = false;
                }
            }
            Generation = 0;
            Births = 0;
            Deaths = 0;
        }

        public void Randomize(double probability = 0.3)
        {
            Clear();
            Random rand = new Random();
            foreach (var cell in Cells)
            {
                if (rand.NextDouble() < probability)
                {
                    cell.IsAlive = true;
                }
            }
        }

        public void Step()
        {
            int currentBirths = 0;
            int currentDeaths = 0;

            Parallel.For(0, Height, y =>
            {
                for (int x = 0; x < Width; x++)
                {
                    Cell cell = Cells[x, y];
                    int neighbors = CountLiveNeighbors(x, y);
                    bool isAlive = cell.IsAlive;
                    bool nextState = isAlive;

                    if (isAlive && !Rules.Survive.Contains(neighbors))
                    {
                        nextState = false;

                    }
                    else if (!isAlive && Rules.Born.Contains(neighbors))
                    {
                        nextState = true;
                    }
                    _nextStateBuffer[x, y] = nextState;
                }
            });

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    bool newState = _nextStateBuffer[x, y];
                    bool oldState = Cells[x, y].IsAlive;
                    if (oldState && !newState)
                    {
                        currentDeaths++;
                    }
                    else if (!oldState && newState)
                    {
                        currentBirths++;
                    }
                    Cells[x, y].IsAlive = newState;
                }
            }

            Generation++;
            Births += currentBirths;
            Deaths += currentDeaths;
        }

        private int CountLiveNeighbors(int x, int y)
        {
            int count = 0;
            for (int yOff = -1; yOff <= 1; yOff++)
            {
                for (int xOff = -1; xOff <= 1; xOff++)
                {
                    if (xOff == 0 && yOff == 0) continue;

                    int nx = x + xOff;
                    int ny = y + yOff;

                    if (nx >= 0 && nx < Width && ny >= 0 && ny < Height && Cells[nx, ny].IsAlive)
                    {
                        count++;
                    }
                }
            }
            return count;
        }
    }
}
