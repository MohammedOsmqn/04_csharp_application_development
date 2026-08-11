namespace Sess07_properties_indexers_and_properties
{
    /// <summary>
    /// this class will be used to create Book object
    /// </summary>
    public class Book
    {
        public uint BookID { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public float Price { get; set; }

        //constructors
        public Book()
        {
            this.BookID = 0;
            this.Title = String.Empty;
            this.Author = String.Empty;
            this.Price = 0.0f;
        }

        public Book(uint bookID, string title, string author, float price)
        {
            BookID = bookID;
            Title = title;
            Author = author;
            Price = price;
        }

        public override string ToString()
        {
            return $"Book Details" +
                $"\n--------------------------------" +
                $"\nBook ID:{this.BookID}" +
                $"\nBook Title:{this.Title}" +
                $"Book Author:{this.Author}" +
                $"Book Price:{this.Price}" +
                $"\n--------------------------------\n";
        }


    }
}