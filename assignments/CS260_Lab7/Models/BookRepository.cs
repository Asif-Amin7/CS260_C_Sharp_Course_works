using System.Collections.Generic;

namespace LibraryBookApp.Models
{
    // Singleton: every controller uses this same repository.
    public sealed class BookRepository : Repository<Book>
    {
        private static readonly BookRepository instance = new BookRepository();

        private BookRepository()
        {
        }

        public static BookRepository Instance
        {
            get { return instance; }
        }

        // The caller supplies the filtering rules through a delegate.
        public List<Book> FilterBooks(BookFilter filter)
        {
            List<Book> results = new List<Book>();

            foreach (Book book in GetAll())
            {
                if (filter(book))
                {
                    results.Add(book);
                }
            }

            return results;
        }
    }
}
