using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace AutoCADTextSearch
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<SearchResult> _searchResults;
        private readonly TextSearchService _searchService;

        public MainWindow()
        {
            InitializeComponent();
            
            _searchResults = new ObservableCollection<SearchResult>();
            ResultsListBox.ItemsSource = _searchResults;
            
            _searchService = new TextSearchService();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchButton.IsEnabled = !string.IsNullOrWhiteSpace(SearchTextBox.Text);
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchText = SearchTextBox.Text.Trim();
                if (string.IsNullOrEmpty(searchText))
                    return;

                StatusText.Text = "Searching...";
                SearchButton.IsEnabled = false;

                // Запускаем поиск
                var results = await _searchService.SearchTextInAutoCADAsync(searchText);
                
                // Очищаем предыдущие результаты
                _searchResults.Clear();
                
                // Добавляем новые результаты
                foreach (var result in results)
                {
                    _searchResults.Add(result);
                }
                
                // Обновляем статистику
                ResultsCountText.Text = $"Results: {_searchResults.Count}";
                StatusText.Text = $"Search completed. Found {_searchResults.Count} matches.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during search: {ex.Message}", "Search Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "Error occurred during search.";
            }
            finally
            {
                SearchButton.IsEnabled = true;
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            _searchResults.Clear();
            ResultsCountText.Text = "Results: 0";
            StatusText.Text = "Ready";
        }
    }
}