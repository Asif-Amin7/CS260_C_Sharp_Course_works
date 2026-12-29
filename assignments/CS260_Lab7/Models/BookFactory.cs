using System;
using System.Collections.Generic;

namespace LibraryBookApp.Models
{
    // All Book objects are created and validated here.
    public static class BookFactory
    {
        public static Book CreateFromInput(string isbn, string title,
            string author, string yearText, string genre,
            bool availability, List<Book> existingBooks)
        {
            isbn = ValidateText(isbn, "ISBN");
            title = ValidateText(title, "Title");
            author = ValidateText(author, "Author");
            genre = ValidateText(genre, "Genre");
            int year = ParseYear(yearText);

            foreach (Book existingBook in existingBooks)
            {
                if (string.Equals(existingBook.ISBN, isbn,
                                  StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("ISBN already exists: " + isbn);
                }
            }

            return new Book(isbn, title, author, year, genre, availability);
        }

        public static Book CreateFromFile(string line, List<Book> existingBooks)
        {
            string[] values = line.Split(',');

            if (values.Length != 6)
            {
                throw new FormatException("Each book must have 6 comma-separated values.");
            }

            bool availability;

            if (!bool.TryParse(values[5].Trim(), out availability))
            {
                throw new FormatException("Availability must be true or false.");
            }

            // Reuse the same validation for GUI input and file input.
            try
            {
                return CreateFromInput(values[0], values[1], values[2],
                    values[3], values[4], availability, existingBooks);
            }
            catch (ArgumentException ex)
            {
                throw new FormatException(ex.Message);
            }
        }

        public static int ParseYear(string yearText)
        {
            int year;

            if (!int.TryParse(yearText, out year))
            {
                throw new ArgumentException("Year must be a whole number.");
            }

            // The PDF does not specify a range; this solution uses 1 to the current year.
            if (year < 1 || year > DateTime.Now.Year)
            {
                throw new ArgumentException("Year must be between 1 and " + DateTime.Now.Year + ".");
            }

            return year;
        }

        private static string ValidateText(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(fieldName + " cannot be empty.");
            }

            // Simple comma-separated storage: commas and line breaks are not allowed in fields.
            if (value.Contains(",") || value.Contains("\r") || value.Contains("\n"))
            {
                throw new ArgumentException(fieldName + " cannot contain commas or line breaks.");
            }

            return value.Trim();
        }
    }
}
