using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using static Library_project.ConsoleApp.Member;

namespace Library_project.ConsoleApp
{
    internal class Program
    {

        static void Main(string[] args)
        {

            Book NewBook = new Book();
            Library NewLibrary = new Library();
            Member NewMember = new Member();
            Borrowing NewBorrow = new Borrowing(NewLibrary);
            Program CreatingFiles = new Program();
            CreatingFiles.CreateFiles();
            NewLibrary.LoadBooks("C:\\\\Users\\\\dawou\\\\source\\\\repos\\\\Library_project\\\\Library_project.ConsoleApp\\\\BooksData.txt");
            NewMember.LoadMembers("C:\\Users\\dawou\\source\\repos\\Library_project\\Library_project.ConsoleApp\\MembersData.txt");
            bool x = true;

            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\nBefore you close the program make sure to save");
            
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;


            while (x)
            {
                Console.WriteLine("------------------------------------------------------------------------------");
                Console.WriteLine("Welcome to the Open Library: ");
                Console.WriteLine("1- Books");
                Console.WriteLine("2- Members");
                Console.WriteLine("3- Buying and borrowing");
                Console.WriteLine("4- Save and Exit");
                Console.WriteLine("------------------------------------------------------------------------------");

                Console.Write("Choose an option: ");
                string MainChoice = Console.ReadLine();
                Console.Clear();

                // the program procces 
                switch (MainChoice)
                {
                    // The case 1 is the book section, this section is responsible for Books Mangement
                    case "1":

                        CheckResult CheckTheMember = NewMember.Checking();
                        if (CheckTheMember == CheckResult.Add)
                        {

                            bool AddX = NewMember.AddMember();
                            if (AddX == false) { break; }
                        }


                        else if (CheckTheMember == CheckResult.Continue)
                        {
                            Console.Clear();
                            Console.WriteLine("------------------------------------------------------------------------------");
                            Console.WriteLine("1- Add a book");
                            Console.WriteLine("2- Edit a book");
                            Console.WriteLine("3- Remove a book");
                            Console.WriteLine("4- Show book information");
                            Console.WriteLine("5- exit");
                            Console.Write("Choose an option:  ");
                            string BookSectionChoice = Console.ReadLine();

                            switch (BookSectionChoice)
                            {


                                // This option is the adding books option , must be a user to add a book
                                case "1":

                                    NewLibrary.AddBook(NewBook);


                                    break;

                                case "2":
                                    NewLibrary.EditBook(NewBook);

                                    break;
                                case "3":
                                    NewLibrary.DeleteBook(NewBook);
                                    break;
                                case "4":
                                    NewLibrary.ShowBookData(NewBook);
                                    break;
                                case "5":
                                    break;
                                default:
                                    Console.WriteLine("Invalid Option");
                                   
                                    break;

                            }
                        }
                        else { break; }


                        break;

                    case "2":
                        Console.WriteLine("What do you want to do?");
                        Console.WriteLine("1- Add a member");
                        Console.WriteLine("2- Remove a member");
                        string MemberSectionChoice = Console.ReadLine();

                        switch (MemberSectionChoice)
                        {
                            case "1":
                                NewMember.AddMember();
                                break;
                            case "2":
                                NewMember.RemoveMember();
                                break;
                            default: Console.WriteLine("Invalid option"); break;


                        }
                        break;

                    case "3":
                        Console.Clear();
                        NewMember.Checking();
                        Console.WriteLine("1- Buy a book");
                        Console.WriteLine("2- Borrow a book");
                        string BorrowSectionChoice = Console.ReadLine();
                        if (BorrowSectionChoice == "1")
                        {
                            NewBorrow.BuyBook();
                        }
                        else if (BorrowSectionChoice == "2")
                        {
                            NewBorrow.Borrow();
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice");
                            break;
                        }
                        break;

                    case "4":
                        x = false;
                        break;

                    default: Console.WriteLine("Invalid option"); Thread.Sleep(800); Console.Clear(); break;




                }
              // x = false;


            }
            //Console.WriteLine("Working");
            NewLibrary.SaveBookData(NewBook);
            NewMember.SaveMemberData();
        }

        public void CreateFiles()
        {

            if (!File.Exists("C:\\Users\\dawou\\source\\repos\\Library_project\\Library_project.ConsoleApp\\BooksData.txt"))
            {
                File.Create("C:\\Users\\dawou\\source\\repos\\Library_project\\Library_project.ConsoleApp\\BooksData.txt").Close();
            }
            if (!File.Exists("C:\\Users\\dawou\\source\\repos\\Library_project\\Library_project.ConsoleApp\\MembersData.txt"))
            {
                File.Create("C:\\Users\\dawou\\source\\repos\\Library_project\\Library_project.ConsoleApp\\MembersData.txt").Close();
            }
        }
         
      



        }



    }

