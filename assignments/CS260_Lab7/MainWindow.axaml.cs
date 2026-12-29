using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using LibraryBookApp.Controllers;

namespace LibraryBookApp
{
    public partial class MainWindow : Window
    {
        private LibraryController controller;

        public MainWindow()
        {
            InitializeComponent();
            controller = new LibraryController(this);

            // Automatically load the books when the window is created.
            controller.LoadFromFile(controller.FilePath);
        }

        // Event handlers only read controls and call the controller.
        private void AddBook_Click(object? sender, RoutedEventArgs e)
        {
            controller.AddBook(ReadText(IsbnInput), ReadText(TitleInput),
                ReadText(AuthorInput), ReadText(YearInput), ReadText(GenreInput),
                AvailabilityInput.IsChecked == true);
        }

        private void Search_Click(object? sender, RoutedEventArgs e)
        {
            controller.Search(ReadText(SearchTitleInput), ReadText(SearchAuthorInput));
        }

        private void Filter_Click(object? sender, RoutedEventArgs e)
        {
            controller.Filter(ReadText(SearchTitleInput), ReadText(SearchAuthorInput),
                ReadText(FromYearInput), ReadText(ToYearInput),
                ReadText(FilterGenreInput), FilterAvailabilityInput.SelectedIndex);
        }

        private void Load_Click(object? sender, RoutedEventArgs e)
        {
            controller.LoadFromFile(controller.FilePath);
        }

        private void Save_Click(object? sender, RoutedEventArgs e)
        {
            controller.SaveToFile(controller.FilePath);
        }

        private string ReadText(TextBox input)
        {
            if (input.Text == null)
            {
                return "";
            }

            return input.Text;
        }

        // The controller calls these methods to update the view.
        public void ShowResults(string text)
        {
            ResultsOutput.Text = text;
        }

        public void ShowMessage(string text, bool isError)
        {
            MessageOutput.Text = text;

            if (isError)
            {
                MessageOutput.Foreground = Brushes.DarkRed;
            }
            else
            {
                MessageOutput.Foreground = Brushes.DarkGreen;
            }
        }
    }
}
