using System;

namespace BookStore.Exceptions
{
    public class BookNotFoundException : Exception
    {
        public int BookId { get; }

        public BookNotFoundException()
            : base("Book not found.")
        {
        }

        public BookNotFoundException(int bookId)
            : base($"Book with ID {bookId} was not found.")
        {
            BookId = bookId;
        }

        public BookNotFoundException(string message)
            : base(message)
        {
        }

        public BookNotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}