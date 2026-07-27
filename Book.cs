namespace Assignment05;

internal class Book
{
    private string password = "secret";
    internal int copiesInStock = 5;
    public string Title = string.Empty;
    public Genre Genre { get; set; }
}