using System;
using System.Windows;

namespace AutoCADTextSearch
{
    public class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                App app = new App();
                app.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Critical error: {ex.Message}", 
                    "Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}