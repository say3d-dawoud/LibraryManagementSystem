using System;
using System.Collections.Generic;
using System.Text;

namespace Library_project.ConsoleApp
{
    internal class Library
    {
        public Dictionary<int, Book> BookName = new Dictionary<int, Book>();
        public void AddBook(Book book)
        {
            while (true)
            {
                Console.Write("Enter the book name: ");
                string AddBookName = Console.ReadLine();
                if (AddBookName.IsWhiteSpace()) { Console.WriteLine("Invalid input"); return; }
               

                Console.BackgroundColor= ConsoleColor.Black;
                Console.ForegroundColor= ConsoleColor.White;

                int AddBookIspn = Input.ReadInt("Enter the book ISPN: IT MUST BE BETWEEN 1000-9999\nOnce you Enter the ISPN you CAN'T change it\nIf you want to change you will have first to delete the book and add it again");
                if (9999 < AddBookIspn || AddBookIspn < 1000) { Console.WriteLine("The ISPN must has 4 digits"); break; }
                Console.Write("Enter the book Author: ");
                Console.WriteLine("If you want to skip press enter");
                string AddBookAuthor = Console.ReadLine();
            
                int AddBookCopies = Input.ReadInt("Enter the book number of copies: \n\"If you want to skip press 0\n");
          
               // Need to change float to decimal!
                float AddBookPrice = Input.ReadInt("Enter the book price\nIf you want to skip press 0\n)");


                if (AddBookPrice < 0 || AddBookCopies <0) {
                    Console.WriteLine("The Book price and copies can't be negitive!");
                    break;
                
                }
                if (BookName.ContainsKey(AddBookIspn))
                {
                    Console.WriteLine("Sorry, The book ISPN is already taken"); break;
                }

                Book AddBook = new Book();
                AddBook.Title = AddBookName;
                AddBook.ISPN = AddBookIspn;
                AddBook.Author = AddBookAuthor;
                AddBook.Copies = AddBookCopies;
                AddBook.Price = AddBookPrice;

                BookName.Add(AddBook.ISPN, AddBook);
                Console.WriteLine(AddBook.Title);
                Console.WriteLine(AddBook.ISPN);

            Console.WriteLine("The book has been added successfully");
                Console.WriteLine("Do you want to add another book? y/n");
                string WetherToAddOrNot = Console.ReadLine();
                if( WetherToAddOrNot == "n") { break; }

              


            
            }
        }

        public void EditBook(Book book)
        {


           
                
                Console.Write("Enter the book name: ");
                string OriginalBookName = Console.ReadLine();
                int OriginalBookISPN = Input.ReadInt("Enter the book ISPN: ");
               

               

                if (BookName.ContainsKey(OriginalBookISPN))
                {

                        
                    {
                        Console.WriteLine("What do you want to edit?");
                        Console.WriteLine("1- Book name");
                        Console.WriteLine("2- Book author");
                        Console.WriteLine("3- Book copies");
                        Console.WriteLine("4- Book price");

                        var WhatToEdit = Console.ReadLine();
                        switch (WhatToEdit)
                        {
                            case "1":
                                Console.WriteLine("What is the new book name?");
                                string EditedBookName = Console.ReadLine();
                                BookName[OriginalBookISPN].Title = EditedBookName;

                                Console.WriteLine($"Updated Title: {BookName[OriginalBookISPN].Title}");






                                break;
                            case "2":
                                Console.WriteLine("What is the new book's author name?");
                                string EditedBookAuthor = Console.ReadLine();
                                BookName[OriginalBookISPN].Author = EditedBookAuthor;
                                Console.WriteLine($"Updated Book's Author: {BookName[OriginalBookISPN].Author}");
                                break;
                            case "3":
                           
                                int EditedBookCopies = Input.ReadInt("What is the new book's copies?");
                                BookName[OriginalBookISPN].Copies = EditedBookCopies;
                                Console.WriteLine($"Updated Book Copies: {BookName[OriginalBookISPN].Copies}");
                                break;
                            case "4":
                            
                                float EditedBookPrice = Input.ReadInt("What is the new book price?");
                                BookName[OriginalBookISPN].Price = EditedBookPrice;
                                Console.WriteLine($"Updated Book Price: {BookName[OriginalBookISPN].Price}");



                                break;
                            default: Console.WriteLine("Invalid optioin"); return;

                        }
                    }




                }
                else { Console.WriteLine("Book isn't found"); }
            }

        

        public void DeleteBook(Book book)
        {
            Console.WriteLine("What is the name of the book you want to delete?");
            string NameToDelete = Console.ReadLine();
          
            int IspnToDelete = Input.ReadInt("What is the Ispn of the book");


            

                if (BookName.ContainsKey(IspnToDelete))
                {
                    BookName.Remove(IspnToDelete);



                    Console.WriteLine("Book is now Deleted");


                }
                else { Console.WriteLine("Book isn't found"); }

           
       } 

        public void ShowBookData(Book book) 
        {
            Console.WriteLine("Enter the book name");
            string BookNameToShow = Console.ReadLine();
          
            int BookIspnToShow = Input.ReadInt("Enter the book Ispn");
            if (BookName.ContainsKey(BookIspnToShow))
            {
                Console.WriteLine($"The book name is: {BookName[BookIspnToShow].Title}");
                Console.WriteLine($"The book Ispn is: {BookName[BookIspnToShow].ISPN}");
                Console.WriteLine($"The book Author is: {BookName[BookIspnToShow].Author}");
                Console.WriteLine($"The book copies are: {BookName[BookIspnToShow].Copies}");
                Console.WriteLine($"The book price is: {BookName[BookIspnToShow].Price}");

             
            } else { Console.WriteLine("Book isn't found");  }
            
        }




        public void SaveBookData(Book book)
        {
            string path = AppPaths.Books;

            string backup = path + ".bak";

            if (File.Exists(backup))
                File.Delete(backup);

            if (File.Exists(path))
                File.Copy(path, backup);

            StringBuilder sb = new StringBuilder();
            foreach (var theBook in BookName.Values)
            {
                sb.AppendLine("*******************************");
                sb.AppendLine($"The book Title is: {theBook.Title}");
                sb.AppendLine($"The book ISPN is: {theBook.ISPN}");
                sb.AppendLine($"The book author is: {theBook.Author}");
                sb.AppendLine($"The number of the copies are: {theBook.Copies}");
                sb.AppendLine($"The price of the book is: {theBook.Price}");
                sb.AppendLine("*******************************");
            }

            Console.WriteLine($"Saving {BookName.Count} books to {path}");


            File.WriteAllText(path, sb.ToString());
        }
        public void LoadBooks(string path)
        {
            BookName.Clear();
            if (!File.Exists(path)) return;

            Book current = null;
            bool insideBlock = false;

            foreach (string line in File.ReadAllLines(path))
            {
                string text = line.Trim();
                if (text == "") continue;

                if (text.StartsWith("*******************************"))
                {
                    if (!insideBlock)
                    {
                        current = new Book();
                        insideBlock = true;
                    }
                    else
                    {
                        BookName[current.ISPN] = current;
                        current = null;
                        insideBlock = false;
                    }
                    continue;
                }

                if (!insideBlock) continue;

                int index = text.IndexOf(':');
                if (index == -1) continue;

                string label = text.Substring(0, index);
                string value = text.Substring(index + 1).Trim();

                if (label.Contains("Title")) current.Title = value;
                else if (label.Contains("ISPN"))
                {
                    if (int.TryParse(value, out int ispn)) current.ISPN = ispn;
                }
                else if (label.Contains("author")) current.Author = value;
                else if (label.Contains("copies"))
                {
                    if (int.TryParse(value, out int copies)) current.Copies = copies;
                }
                else if (label.Contains("price"))
                {
                    if (float.TryParse(value, out float price)) current.Price = price;
                }

            }
        }






    }
    public class Book
    {
        
        public enum BookStatus
        {
            Avilable,
            Borrowed,
            SoldOut,
            CommingSoon,
            Reserved

        }

        public string Title { get; set; }
        public string Author { get; set; } = "empty";
        public BookStatus Status1 { get; set; }
        public float Price { get; set; } = 0;
        public int Copies { get; set; } = 0;
        public int ISPN { get; set; }

        






        }




    
}
  