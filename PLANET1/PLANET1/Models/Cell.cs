using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PLANET1.Models
{
    public class Cell : INotifyPropertyChanged
    {
        public static bool IsBatchUpdating { get; set; } = false;

        private bool _isAlive;
        public bool IsAlive
        {
            get => _isAlive;
            set
            {
                if (_isAlive == value) return;
                _isAlive = value;

                if (!IsBatchUpdating)
                {
                    OnPropertyChanged();
                }
            }
        }

        public int X { get; }
        public int Y { get; }
        public int LiveNeighbors { get; set; }

        public Cell(int x, int y)
        {
            X = x;
            Y = y;
            IsAlive = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}