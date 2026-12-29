using System;
using System.Collections.Generic;
using System.IO;
using LibraryBookApp.Models;

namespace LibraryBookApp.Controllers
{
    public class LibraryController
    {
        private MainWindow view;
        private BookRepository repository;

        public string FilePath { get; private set; }

        public LibraryController(MainWindow mainWindow)
        {
            view = mainWindow;
            repository = BookRepository.Instance;
            FilePath = Path.Combine(AppContext.BaseDirectory, "books.txt");
        }

        public void AddBook(string isbn, string title, string author,
            string year, string genre, bool availability)
        {
            try
            {
                Book book = BookFactory.CreateFromInput(isbn, title, author,
                    year, genre, availability, repository.GetAll());

                repository.Add(book);
                DisplayBooks(repository.GetAll());
                view.ShowMessage("Book added. Click Save to keep your changes.", false);
            }
            catch (ArgumentException ex)
            {
                view.ShowMessage(ex.Message, true);
            }
        }

        public void Search(string title, string author)
        {
            // Blank filter inputs mean search only by title and/or author.
            Filter(title, author, "", "", "", 0);
        }

        public void Filter(string title, string author, string fromYearText,
            string toYearText, string genre, int availabilityChoice)
        {
            try
            {
                title = title.Trim();
                author = author.Trim();
                genre = genre.Trim();

                int fromYear = 1;
                int toYear = DateTime.Now.Year;

                if (!string.IsNullOrWhiteSpace(fromYearText))
                {
                    fromYear = BookFactory.ParseYear(fromYearText);
                }

                if (!string.IsNullOrWhiteSpace(toYearText))
                {
                    toYear = BookFactory.ParseYear(toYearText);
                }

                if (fromYear > toYear)
                {
                    throw new ArgumentException("From year cannot be greater than To year.");
                }

                List<BookFilter> filters = new List<BookFilter>();

                // Each rule is a delegate, added only when needed.
                if (title != "")
                {
                    filters.Add(delegate(Book book)
                    {
                        return book.Title.IndexOf(title, StringComparison.OrdinalIgnoreCase) >= 0;
                    });
                }

                if (author != "")
                {
                    filters.Add(delegate(Book book)
                    {
                        return book.Author.IndexOf(author, StringComparison.OrdinalIgnoreCase) >= 0;
                    });
                }

                filters.Add(delegate(Book book)
                {
                    return book.Year >= fromYear && book.Year <= toYear;
                });

                if (genre != "")
                {
                    filters.Add(delegate(Book book)
                    {
                        return string.Equals(book.Genre, genre, StringComparison.OrdinalIgnoreCase);
                    });
                }

                // ComboBox: 0 = all, 1 = available, 2 = not available.
                if (availabilityChoice == 1)
                {
                    filters.Add(delegate(Book book)
                    {
                        return book.Availability;
                    });
                }
                else if (availabilityChoice == 2)
                {
                    filters.Add(delegate(Book book)
                    {
                        return !book.Availability;
                    });
                }

                // Combine the delegates with AND: every active rule must pass.
                BookFilter combinedFilter = delegate(Book book)
                {
                    foreach (BookFilter filter in filters)
                    {
                        if (!filter(book))
                        {
                            return false;
                        }
                    }

                    return true;
                };

                List<Book> results = repository.FilterBooks(combinedFilter);
                DisplayBooks(results);
                view.ShowMessage(results.Count + " book(s) found.", false);
            }
            catch (ArgumentException ex)
            {
                view.ShowMessage(ex.Message, true);
            }
        }

        public void LoadFromFile(string path)
        {
            try
            {
                string[] lines = File.ReadAllLines(path);
                List<Book> loadedBooks = new List<Book>();

                for (int i = 0; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                    {
                        continue;
                    }

                    try
                    {
                        Book book = BookFactory.CreateFromFile(lines[i], loadedBooks);
                        loadedBooks.Add(book);
                    }
                    catch (FormatException ex)
                    {
                        throw new FormatException("Line " + (i + 1) + ": " + ex.Message);
                    }
                }

                // Replace the stored books only after the entire file is valid.
                repository.Clear();

                foreach (Book book in loadedBooks)
                {
                    repository.Add(book);
                }

                DisplayBooks(repository.GetAll());
                view.ShowMessage(loadedBooks.Count + " book(s) loaded from books.txt.", false);
            }
            catch (FileNotFoundException)
            {
                view.ShowMessage("books.txt was not found. Add books, then click Save to create it.", true);
            }
            catch (FormatException ex)
            {
                view.ShowMessage("Invalid file data. " + ex.Message, true);
            }
            catch (UnauthorizedAccessException ex)
            {
                view.ShowMessage("Cannot access the file. " + ex.Message, true);
            }
            catch (IOException ex)
            {
                view.ShowMessage("Cannot load the file. " + ex.Message, true);
            }
        }

        public void SaveToFile(string path)
        {
            try
            {
                List<string> lines = new List<string>();

                foreach (Book book in repository.GetAll())
                {
                    string availability = "false";

                    if (book.Availability)
                    {
                        availability = "true";
                    }

                    lines.Add(book.ISBN + "," + book.Title + "," + book.Author +
                        "," + book.Year + "," + book.Genre + "," + availability);
                }

                // Save all books, even when the screen currently shows filtered results.
                File.WriteAllLines(path, lines);
                view.ShowMessage(lines.Count + " book(s) saved to books.txt.", false);
            }
            catch (UnauthorizedAccessException ex)
            {
                view.ShowMessage("Cannot access the file. " + ex.Message, true);
            }
            catch (IOException ex)
            {
                view.ShowMessage("Cannot save the file. " + ex.Message, true);
            }
        }

        private void DisplayBooks(List<Book> books)
        {
            string output = "";

            foreach (Book book in books)
            {
                output += book.ToString() + Environment.NewLine;
            }

            if (books.Count == 0)
            {
                output = "No books found.";
            }

            view.ShowResults(output);
        }
    }
}
