namespace LibraryBookApp.Models
{
    public class Book
    {
        public string ISBN { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public int Year { get; private set; }
        public string Genre { get; private set; }
        public bool Availability { get; private set; }

        // BookFactory is responsible for calling this constructor.
        internal Book(string isbn, string title, string author,
                      int year, string genre, bool availability)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
            Availability = availability;
        }

        // Format one book for the results TextBox.
        public override string ToString()
        {
            string status = "Not available";

            if (Availability)
            {
                status = "Available";
            }

            return "[" + ISBN + "] " + Title + " by " + Author +
                   " (" + Year + ") - " + Genre + " - " + status;
        }
    }
}
