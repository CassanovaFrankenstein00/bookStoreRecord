namespace bookStoreRecord
{
    internal class Program
    {
        public record BookStore(int Id, string Title, string Author, double Price);
        static void Main(string[] args)
        {
            BookStore book1 = new BookStore(1, "The Great Gatsby", "F. Scott Fitzgerald", 20.99);
            BookStore book2 = new BookStore(2, "To Kill a Mockingbird", "Harper Lee", 18.99);
            BookStore book3 = new BookStore(3, "1984", "George Orwell", 15.99);
            Console.WriteLine(book1);
            Console.WriteLine(book2);
            Console.WriteLine(book3);
        }
    }
}
