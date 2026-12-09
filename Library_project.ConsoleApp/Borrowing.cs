

namespace Library_project.ConsoleApp
{
    internal class Borrowing
    {
        Library BorrowingBook;
        public Borrowing(Library library)
        {
            BorrowingBook = library;
        }
        public void BuyBook()
        {

            Console.Clear();
            Console.WriteLine("Enter the name of the book you want to buy?");
            string BookNameToBuy = Console.ReadLine();
            foreach (var book in BorrowingBook.BookName)
            {


                if (book.Value.Title == BookNameToBuy)
                {

                    if (book.Value.Price == 0)
                    {
                        Console.WriteLine("Sorry, the price isn't defined you cant buy it");


                    }
                    else if (book.Value.Copies == 0)
                    {
                        Console.WriteLine("Sorry, The book is out of stock");
                    }
                    else if (book.Value.Copies != 0 && book.Value.Price != 0)
                    {
                        {
                            Console.WriteLine($"Book found! And it's price is {book.Value.Price}");
                            Console.WriteLine("Do you want to buy it? y/n");
                            string bookBuyingChoice = Console.ReadLine();
                            if (bookBuyingChoice == "y")
                            {
                                Console.WriteLine("successful process, Thank you for using our library");
                                book.Value.Copies -= 1;






                            }

                        }

                    }

                }
            }
        }

        public void Borrow()
        {
            Console.Clear();
            Console.WriteLine("Enter the name of the book you want to buy?");
            string BookNameToBuy = Console.ReadLine();
            foreach (var book in BorrowingBook.BookName)
            {


                if (book.Value.Title == BookNameToBuy)
                {
                    
                    if (book.Value.Price == 0)
                    {
                        Console.WriteLine("Sorry, the price isn't defined you cant buy it");


                    }
                    else if (book.Value.Copies == 0)
                    {
                        Console.WriteLine("Sorry, The book is out of stock");
                    }
                    else if (book.Value.Copies != 0 && book.Value.Price != 0)
                    {
                        {
                            Console.WriteLine($"Book found! And it's borrowing price is 25% of the book's price, which is equal to = {book.Value.Price * 0.25}");
                            Console.WriteLine("Do you want to buy it? y/n");
                            string bookBuyingChoice = Console.ReadLine();
                            if (bookBuyingChoice == "y")
                            {
                                Console.WriteLine("successful process, Thank you for using our library");
                                book.Value.Copies -= 1;






                            }

                        }

                    }

                }
                else { Console.WriteLine("Invalid option"); break; }
            }
        }

    }
}
