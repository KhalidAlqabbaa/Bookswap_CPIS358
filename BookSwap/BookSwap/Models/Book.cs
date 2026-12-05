namespace BookSwap.Models
{
    public class Book
    {
        public int id { get; set; }
        public string title { get; set; }
        public string author { get; set; }
        public string condition { get; set; }
        public int price { get; set; }

        public Book()
        {

        }
    }
}
