namespace LibraryBookApp.Models
{
    // A filtering method receives a book and returns true to keep it.
    public delegate bool BookFilter(Book book);
}
