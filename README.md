\# Library Management System



A console-based library management system built in C#.



\## Features



\- Add, edit, view, and delete books

\- Add and delete members

\- Borrow a book or buy a copy

\- Persistent storage in text files



\## How it works



The application is menu-driven, with three sections: Books, Members, and Borrowing and purchasing.



Books and borrowing both require an existing member. If you are not registered yet, create a member first, then return to the main menu.



Every operation is recorded as you go, but choose Save before exiting so the changes are written to disk.



\## Technologies



\- C#

\- .NET 10



\## Requirements



\- .NET 10 SDK



\## Getting started



&#x20;   git clone https://github.com/say3d-dawoud/LibraryManagementSystem.git

&#x20;   cd LibraryManagementSystem

&#x20;   dotnet run --project Library\_project.ConsoleApp



\## Project structure



&#x20;   Library\_project.ConsoleApp/

&#x20;     Program.cs      Entry point and menu

&#x20;     Book.cs         Book model and storage

&#x20;     Member.cs       Member model and storage

&#x20;     Borrowing.cs    Borrowing records

&#x20;     AppPaths.cs     Data file paths

&#x20;     Data/

&#x20;       BooksData.txt

&#x20;       MembersData.txt



\## Notes



The files in the Data folder contain sample data used for testing.

