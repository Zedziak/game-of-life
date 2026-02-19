using PLANET1.Models;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Collections.Generic;

namespace PLANET1
{
    public enum CellShape
    {
        Rectangle,
        Ellipse,
        Star,
        Diamond,
        Triangle
    }

    public class NamedColor
    {
        public string Name { get; set; }
        public string Hex { get; set; }
    }

    public partial class MainWindow : Window
    {
        private GameBoard _board;
        private readonly DispatcherTimer _timer;

        public ObservableCollection<Cell> FlatCells { get; set; } = new ObservableCollection<Cell>();
        public List<CellShape> Shapes { get; } = new List<CellShape> 
        { 
            CellShape.Rectangle,
            CellShape.Ellipse,
            CellShape.Star,
            CellShape.Diamond,
            CellShape.Triangle
        };


        public List<NamedColor> PredefinedColors { get; set; } = new List<NamedColor>
        {
            new NamedColor { Name = "Black", Hex = "#000000" },
            new NamedColor { Name = "Grey", Hex = "#FFE0E0E0" },
            new NamedColor { Name = "White", Hex = "#FFFFFF" },
            new NamedColor { Name = "Red", Hex = "#FF0000" },
            new NamedColor { Name = "Green", Hex = "#00FF00" },
            new NamedColor { Name = "Blue", Hex = "#0000FF" }
        };

        #region Dependency Properties

        public static readonly DependencyProperty BoardWidthProperty =
            DependencyProperty.Register("BoardWidth", typeof(int), typeof(MainWindow), new PropertyMetadata(100));
        public int BoardWidth
        {
            get { return (int)GetValue(BoardWidthProperty); }
            set { SetValue(BoardWidthProperty, value); }
        }

        public static readonly DependencyProperty BoardHeightProperty =
            DependencyProperty.Register("BoardHeight", typeof(int), typeof(MainWindow), new PropertyMetadata(100));
        public int BoardHeight
        {
            get { return (int)GetValue(BoardHeightProperty); }
            set { SetValue(BoardHeightProperty, value); }
        }

        public static readonly DependencyProperty RuleStringProperty =
            DependencyProperty.Register("RuleString", typeof(string), typeof(MainWindow), new PropertyMetadata("B3/S23"));
        public string RuleString
        {
            get { return (string)GetValue(RuleStringProperty); }
            set { SetValue(RuleStringProperty, value); }
        }

        public static readonly DependencyProperty SpeedProperty =
            DependencyProperty.Register("Speed", typeof(int), typeof(MainWindow), new PropertyMetadata(1000, OnSpeedChanged));
        public int Speed
        {
            get { return (int)GetValue(SpeedProperty); }
            set { SetValue(SpeedProperty, value); }
        }
        private static void OnSpeedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as MainWindow)._timer.Interval = TimeSpan.FromMilliseconds((int)e.NewValue);
        }

        public static readonly DependencyProperty IsRunningProperty =
            DependencyProperty.Register("IsRunning", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));
        public bool IsRunning
        {
            get { return (bool)GetValue(IsRunningProperty); }
            set { SetValue(IsRunningProperty, value); }
        }

        public static readonly DependencyProperty GenerationProperty =
            DependencyProperty.Register("Generation", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public int Generation
        {
            get { return (int)GetValue(GenerationProperty); }
            set { SetValue(GenerationProperty, value); }
        }

        public static readonly DependencyProperty BirthsProperty =
            DependencyProperty.Register("Births", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public int Births
        {
            get { return (int)GetValue(BirthsProperty); }
            set { SetValue(BirthsProperty, value); }
        }

        public static readonly DependencyProperty DeathsProperty =
            DependencyProperty.Register("Deaths", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public int Deaths
        {
            get { return (int)GetValue(DeathsProperty); }
            set { SetValue(DeathsProperty, value); }
        }

        public static readonly DependencyProperty CurrentShapeProperty =
            DependencyProperty.Register("CurrentShape", typeof(CellShape), typeof(MainWindow), new PropertyMetadata(CellShape.Rectangle));
        public CellShape CurrentShape
        {
            get { return (CellShape)GetValue(CurrentShapeProperty); }
            set { SetValue(CurrentShapeProperty, value); }
        }

        public static readonly DependencyProperty AliveBrushProperty =
            DependencyProperty.Register("AliveBrush", typeof(Brush), typeof(MainWindow), new PropertyMetadata(Brushes.Black));
        public Brush AliveBrush
        {
            get { return (Brush)GetValue(AliveBrushProperty); }
            set { SetValue(AliveBrushProperty, value); }
        }

        public static readonly DependencyProperty DeadBrushProperty =
            DependencyProperty.Register("DeadBrush", typeof(Brush), typeof(MainWindow), new PropertyMetadata(Brushes.LightGray));
        public Brush DeadBrush
        {
            get { return (Brush)GetValue(DeadBrushProperty); }
            set { SetValue(DeadBrushProperty, value); }
        }

        public static readonly DependencyProperty AliveColorStringProperty =
            DependencyProperty.Register("AliveColorString", typeof(string), typeof(MainWindow), new PropertyMetadata("#000000", OnColorStringChanged));
        public string AliveColorString
        {
            get { return (string)GetValue(AliveColorStringProperty); }
            set { SetValue(AliveColorStringProperty, value); }
        }

        public static readonly DependencyProperty DeadColorStringProperty =
            DependencyProperty.Register("DeadColorString", typeof(string), typeof(MainWindow), new PropertyMetadata("#FFE0E0E0", OnColorStringChanged));
        public string DeadColorString
        {
            get { return (string)GetValue(DeadColorStringProperty); }
            set { SetValue(DeadColorStringProperty, value); }
        }

        private static void OnColorStringChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as MainWindow).UpdateBrushesFromText();
        }

        private void UpdateBrushesFromText()
        {
            try
            {
                AliveBrush = (Brush)new BrushConverter().ConvertFromString(AliveColorString);
            }
            catch { }

            try
            {
                DeadBrush = (Brush)new BrushConverter().ConvertFromString(DeadColorString);
            }
            catch { }
        }

        #endregion

        public MainWindow()
        {
            InitializeComponent();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(Speed)
            };
            _timer.Tick += Timer_Tick;

            UpdateBrushesFromText();
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            _board = new GameBoard(BoardWidth, BoardHeight);
            _board.Rules.RuleString = RuleString;

            FlatCells.Clear();
            for (int y = 0; y < _board.Height; y++)
            {
                for (int x = 0; x < _board.Width; x++)
                {
                    FlatCells.Add(_board.Cells[x, y]);
                }
            }
            RefreshStats();
        }

        private void RefreshStats()
        {
            Generation = _board.Generation;
            Births = _board.Births;
            Deaths = _board.Deaths;
        }

        private void PerformStep()
        {
            Cell.IsBatchUpdating = true;

            _board.Step();

            Cell.IsBatchUpdating = false;

            foreach (var cell in FlatCells)
            {
                cell.OnPropertyChanged(nameof(cell.IsAlive));
            }

            RefreshStats();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            PerformStep();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsRunning) return;
            IsRunning = true;
            _timer.Start();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsRunning) return;
            IsRunning = false;
            _timer.Stop();
        }

        private void StepButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsRunning) return;
            PerformStep();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsRunning) return;
            _board.Clear();
            RefreshStats();
            foreach (var cell in FlatCells)
            {
                cell.OnPropertyChanged(nameof(cell.IsAlive));
            }
        }

        private void RandomizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsRunning) return;
            _board.Randomize();
            RefreshStats();
            foreach (var cell in FlatCells)
            {
                cell.OnPropertyChanged(nameof(cell.IsAlive));
            }
        }

        private void CreateBoard_Click(object sender, RoutedEventArgs e)
        {
            if (IsRunning) return;
            InitializeBoard();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Game of Life State|*.gol", Title = "Save game" };
            if (sfd.ShowDialog() == true)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine($"Width:{_board.Width}");
                    sb.AppendLine($"Height:{_board.Height}");
                    sb.AppendLine($"Rules:{_board.Rules.RuleString}");
                    for (int y = 0; y < _board.Height; y++)
                    {
                        for (int x = 0; x < _board.Width; x++) sb.Append(_board.Cells[x, y].IsAlive ? 'O' : '.');
                        sb.AppendLine();
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString());
                }
                catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
            }
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Game of Life State|*.gol", Title = "Load game" };
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName);
                    BoardWidth = int.Parse(lines[0].Split(':')[1]);
                    BoardHeight = int.Parse(lines[1].Split(':')[1]);
                    RuleString = lines[2].Split(':')[1];

                    InitializeBoard();

                    int boardDataStartLine = 3;
                    for (int y = 0; y < BoardHeight && (y + boardDataStartLine) < lines.Length; y++)
                    {
                        string line = lines[y + boardDataStartLine];
                        for (int x = 0; x < BoardWidth && x < line.Length; x++)
                        {
                            _board.Cells[x, y].IsAlive = (line[x] == 'O');
                        }
                    }

                    foreach (var cell in FlatCells)
                    {
                        cell.OnPropertyChanged(nameof(cell.IsAlive));
                    }
                }
                catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
            }
        }

        private void Cell_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (IsRunning) return;

            if (sender is Shape shape && shape.DataContext is Cell cell)
            {
                cell.IsAlive = !cell.IsAlive;
            }
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            AnimateZoom(BoardZoomTransform.ScaleX * 1.5);
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            AnimateZoom(BoardZoomTransform.ScaleX / 1.5);
        }

        private void AnimateZoom(double targetZoom)
        {
            var zoomAnimation = new DoubleAnimation
            {
                To = targetZoom,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            BoardZoomTransform.BeginAnimation(ScaleTransform.ScaleXProperty, zoomAnimation);
            BoardZoomTransform.BeginAnimation(ScaleTransform.ScaleYProperty, zoomAnimation);
        }

    }

    public class InverseBooleanConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool b) return !b;
            return value;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool b) return !b;
            return value;
        }
    }
}