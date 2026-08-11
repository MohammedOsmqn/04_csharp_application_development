namespace Sess07_properties_indexers_and_properties
{
    /// <summary>
    /// this class demonstrates the use of indexers in C#
    /// </summary>
    public class BookIndexer
    {
        // create an arry of programming books
        private Book[] programmingBooks =
  {
    new Book(578, "C# How to Program", "Deitel & Deitel", 54.55f),
    new Book(579, "C# Notes for Professionals", "Deitel & Deitel", 54.55f),
    new Book(580, "Java How to Program", "Deitel & Deitel", 54.55f),
    new Book(581, "Web Scraping with Python", "Ryan Mitchell", 54.55f),
    new Book(582, "Fundamentals of Web Development", "Randy and Ricardo", 54.55f),
};


        public Book this[int bookId]
        {
            get
            {
                return programmingBooks[bookId];
            }
        }

        static void Main(string[] args)
        {
            //display
            foreach (Book book in new BookIndexer().programmingBooks)
                Console.WriteLine(book.ToString());
        }






    }
}