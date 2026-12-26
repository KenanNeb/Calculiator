using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Calculiator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CalculatorEngine _engine = new CalculatorEngine(',');

        public MainWindow()
        {
            InitializeComponent();
            RefreshScreen();
        }

        /// <summary>Kalkulyatorda bir əməliyyat icra edir və ekranı yeniləyir.</summary>
        private void Do(Action action)
        {
            action();
            RefreshScreen();
        }

        private void RefreshScreen()
        {
            DisplayText.Text = _engine.Display;
            ExpressionText.Text = _engine.Expression.Replace('*', '×').Replace('/', '÷');
            MemoryClearButton.IsEnabled = _engine.HasMemory;
            MemoryRecallButton.IsEnabled = _engine.HasMemory;
            MemoryShowButton.IsEnabled = _engine.HasMemory;
        }

        private void Digit_Click(object sender, RoutedEventArgs e)
            => Do(() => _engine.Digit(((Button)sender).Content.ToString()![0]));

        private void Operator_Click(object sender, RoutedEventArgs e)
            => Do(() => _engine.Operator(((Button)sender).Tag.ToString()![0]));

        private void DecimalPoint_Click(object sender, RoutedEventArgs e) => Do(_engine.DecimalPoint);
        private void Equals_Click(object sender, RoutedEventArgs e) => Do(_engine.EqualsPressed);
        private void Percent_Click(object sender, RoutedEventArgs e) => Do(_engine.Percent);
        private void SquareRoot_Click(object sender, RoutedEventArgs e) => Do(_engine.SquareRoot);
        private void Square_Click(object sender, RoutedEventArgs e) => Do(_engine.Square);
        private void Reciprocal_Click(object sender, RoutedEventArgs e) => Do(_engine.Reciprocal);
        private void Negate_Click(object sender, RoutedEventArgs e) => Do(_engine.Negate);
        private void Backspace_Click(object sender, RoutedEventArgs e) => Do(_engine.Backspace);
        private void ClearEntry_Click(object sender, RoutedEventArgs e) => Do(_engine.ClearEntry);
        private void Clear_Click(object sender, RoutedEventArgs e) => Do(_engine.Clear);

        private void MemoryClear_Click(object sender, RoutedEventArgs e) => Do(_engine.MemoryClear);
        private void MemoryRecall_Click(object sender, RoutedEventArgs e) => Do(_engine.MemoryRecall);
        private void MemoryAdd_Click(object sender, RoutedEventArgs e) => Do(_engine.MemoryAdd);
        private void MemorySubtract_Click(object sender, RoutedEventArgs e) => Do(_engine.MemorySubtract);
        private void MemoryStore_Click(object sender, RoutedEventArgs e) => Do(_engine.MemoryStore);

        private void MemoryShow_Click(object sender, RoutedEventArgs e)
            => MessageBox.Show(this, _engine.MemoryText, "Memory");

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            MenuButton.ContextMenu.PlacementTarget = MenuButton;
            MenuButton.ContextMenu.Placement = PlacementMode.Bottom;
            MenuButton.ContextMenu.IsOpen = true;
        }

        private void Copy_Click(object sender, RoutedEventArgs e) => Clipboard.SetText(_engine.Display);
        private void Topmost_Click(object sender, RoutedEventArgs e) => Topmost = TopmostItem.IsChecked;
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void History_Click(object sender, RoutedEventArgs e)
        {
            string text = _engine.History.Count == 0
                ? "There's no history yet"
                : string.Join(Environment.NewLine, _engine.History);
            MessageBox.Show(this, text, "History");
        }

        // Klaviatura ilə yazmaq
        private void Window_TextInput(object sender, TextCompositionEventArgs e)
        {
            if (e.Text.Length != 1)
                return;

            char key = e.Text[0];
            if (key >= '0' && key <= '9')
                Do(() => _engine.Digit(key));
            else if (key == '+' || key == '-' || key == '*' || key == '/')
                Do(() => _engine.Operator(key));
            else if (key == ',' || key == '.')
                Do(_engine.DecimalPoint);
            else if (key == '%')
                Do(_engine.Percent);
            else if (key == '=')
                Do(_engine.EqualsPressed);
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    Do(_engine.EqualsPressed);
                    break;
                case Key.Back:
                    Do(_engine.Backspace);
                    break;
                case Key.Delete:
                    Do(_engine.ClearEntry);
                    break;
                case Key.Escape:
                    Do(_engine.Clear);
                    break;
                default:
                    return;
            }
            // Enter seçilmiş düyməni əlavə olaraq basmasın
            e.Handled = true;
        }
    }
}
