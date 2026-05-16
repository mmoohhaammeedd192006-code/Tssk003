namespace Task003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;
            using System.Collections.Generic;

namespace LibrarySystem
    {
        class Book
        {
            string title;
            string author;
            string isbn;
            bool isAvailable;

            public Book(string title, string author, string isbn)
            {
                this.title = title;
                this.author = author;
                this.isbn = isbn;
                this.isAvailable = true;
            }

            public string GetBookTitle()
            {
                return this.title;
            }

            public string GetBookAuthor()
            {
                return this.author;
            }

            public string GetBookISBN()
            {
                return this.isbn;
            }

            public bool GetAvailability()
            {
                return this.isAvailable;
            }

            public void ChangeAvailability(bool status)
            {
                this.isAvailable = status;
            }

            public void DisplayInfo()
            {
                string status = this.isAvailable ? "Available" : "Borrowed";
                Console.WriteLine("Title: " + this.title + " | Author: " + this.author + " | ISBN: " + this.isbn + " | Status: " + status);
            }
        }

        class Library
        {
            List<Book> booksList;

            public Library()
            {
                this.booksList = new List<Book>();
            }

            public void AddBook(Book newBook)
            {
                if (newBook == null) return;
                this.booksList.Add(newBook);
                Console.WriteLine("Success: " + newBook.GetBookTitle() + " added to library.");
            }

            public void SearchBook(string query)
            {
                Console.WriteLine("\nSearching for: " + query);
                bool found = false;

                for (int i = 0; i < this.booksList.Count; i++)
                {
                    Book currentBook = this.booksList[i];

                    if (currentBook.GetBookTitle().ToLower().Contains(query.ToLower()) ||
                        currentBook.GetBookAuthor().ToLower().Contains(query.ToLower()))
                    {
                        currentBook.DisplayInfo();
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Result: No matching books located.");
                }
            }

            public void BorrowBook(string isbn)
            {
                for (int i = 0; i < this.booksList.Count; i++)
                {
                    Book currentBook = this.booksList[i];

                    if (currentBook.GetBookISBN() == isbn)
                    {
                        if (currentBook.GetAvailability())
                        {
                            currentBook.ChangeAvailability(false);
                            Console.WriteLine("Success: You borrowed " + currentBook.GetBookTitle());
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Notice: " + currentBook.GetBookTitle() + " is already borrowed.");
                            return;
                        }
                    }
                }
                Console.WriteLine("Error: Invalid ISBN.");
            }

            public void ReturnBook(string isbn)
            {
                for (int i = 0; i < this.booksList.Count; i++)
                {
                    Book currentBook = this.booksList[i];

                    if (currentBook.GetBookISBN() == isbn)
                    {
                        currentBook.ChangeAvailability(true);
                        Console.WriteLine("Success: Returned " + currentBook.GetBookTitle());
                        return;
                    }
                }
                Console.WriteLine("Error: Book details mismatch.");
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Library librarySystem = new Library();

                Book book1 = new Book("The C# Player Guide", "RB Whitaker", "1111");
                Book book2 = new Book("Clean Code", "Robert C. Martin", "2222");

                librarySystem.AddBook(book1);
                librarySystem.AddBook(book2);

                librarySystem.SearchBook("Code");
                librarySystem.BorrowBook("2222");
                librarySystem.BorrowBook("2222");
                librarySystem.ReturnBook("2222");

                Console.ReadLine();
            }
        }
    }
}
    }
}
