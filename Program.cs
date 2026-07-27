namespace Assignment05;

class Program
{
    static void Main(string[] args)
    {
        #region Question01
        // Book book = new Book();
        // Console.WriteLine(book.password);
        //This will not compile because password is private, And private member can only be accessed inside the same class.
        #endregion

        #region Question02
        // Book book = new Book();
        // Console.WriteLine($"Copies in stock: {book.copiesInStock}");
        //This will compile because copiesInStock is internal, And internal member can be accessed inside the same namespace.
        #endregion

        #region Question03
        // Book book = new Book();
        // book.Title = "Clean Code";
        // Console.WriteLine($"Book title: {book.Title}");
        #endregion

        #region Question04
        // Book book = new Book();
        // book.Genre = Genre.Science;
        // Console.WriteLine($"Book genre: {book.Genre}");
        #endregion

        #region Question05
        // Console.WriteLine($"Fiction: {(int)Genre.Fiction}");
        // Console.WriteLine($"NonFiction: {(int)Genre.NonFiction}");
        // Console.WriteLine($"Science: {(int)Genre.Science}");
        #endregion

        #region Question06
        // int genreNumber = 1;
        // Genre genreFromNumber = (Genre)genreNumber;
        // Console.WriteLine($"Genre from number: {genreFromNumber}");
        #endregion

        #region Question07
        // Genre genre = Genre.Fiction;
        // string genreString = genre.ToString();
        // Console.WriteLine($"Genre as string: {genreString}");
        #endregion

        #region Question08
        // string genreText = "Science";
        // Genre parsedGenre = Enum.Parse<Genre>(genreText);
        // Console.WriteLine($"Parsed genre: {parsedGenre}");
        #endregion

        #region Question09
        // string invalidGenreText = "Mystery";
        // bool isValidGenre = Enum.TryParse(
        //     invalidGenreText,
        //     out Genre parsedInvalidGenre
        // );
        // if (isValidGenre)
        // {
        //     Console.WriteLine($"Parsed genre: {parsedInvalidGenre}");
        // }
        // else
        // {
        //     Console.WriteLine("Unknown genre");
        // }
        #endregion
    }
}
