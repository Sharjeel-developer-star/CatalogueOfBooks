using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace CatalogueOfBooks
{
    class Program
    {
        static List<Book> books = new List<Book>();
        static string filePath = "books.txt";

        static void Main(string[] args)
        {
            LoadFromFile();

            while (true)
            {
                Console.WriteLine("\n===== Catalogue Of Books =====");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Remove Book");
                Console.WriteLine("3. Search Book");
                Console.WriteLine("4. Edit Book");
                Console.WriteLine("5. View Sorted Books");
                Console.WriteLine("6. Borrow Book");
                Console.WriteLine("7. Reserved Books");
                Console.WriteLine("8. Borrowed Books");
                Console.WriteLine("9. Quit");

                Console.Write("Choose Option: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddBook();
                        Pause();
                        break;

                    case 2:
                        RemoveBook();
                        Pause();
                        break;

                    case 3:
                        SearchBook();
                        Pause();
                        break;

                    case 4:
                        EditBook();
                        Pause();
                        break;

                    case 5:
                        SortBooks();
                        Pause();
                        break;

                    case 6:
                        BorrowBook();
                        Pause();
                        break;

                    case 7:
                        ReservedBooks();
                        Pause();
                        break;

                    case 8:
                        BorrowedBooks();
                        Pause();
                        break;

                    case 9:
                        return;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        static void AddBook()
        {
            Book book = new Book();

            Console.Write("Enter ISBN: ");
            book.ISBN = Console.ReadLine();

            Console.Write("Enter Title: ");
            book.Title = Console.ReadLine();

            Console.Write("Enter Author: ");
            book.Author = Console.ReadLine();

            Console.Write("Enter Publisher: ");
            book.Publisher = Console.ReadLine();

            Console.Write("Enter Year: ");
            book.Year = Convert.ToInt32(Console.ReadLine());

            books.Add(book);
            SaveToFile();

            Console.WriteLine("Book Added Successfully");
        }

        static void RemoveBook()
        {
            Console.Write("Enter ISBN to Remove: ");
            string isbn = Console.ReadLine();

            Book book = books.Find(b => b.ISBN == isbn);

            if (book != null)
            {
                books.Remove(book);
                SaveToFile();
                Console.WriteLine("Book Removed");
            }
            else
            {
                Console.WriteLine("Book Not Found");
            }
        }

        static void SearchBook()
        {
            Console.WriteLine("1. Search by Title");
            Console.WriteLine("2. Search by Author");
            Console.WriteLine("3. Search by Year");

            int choice = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Search Value: ");
            string search = Console.ReadLine();

            foreach (var book in books)
            {
                if (choice == 1 && book.Title.Contains(search))
                    DisplayBook(book);

                else if (choice == 2 && book.Author.Contains(search))
                    DisplayBook(book);

                else if (choice == 3 && book.Year.ToString() == search)
                    DisplayBook(book);
            }
        }

        static void EditBook()
        {
            Console.Write("Enter ISBN to Edit: ");
            string isbn = Console.ReadLine();

            Book book = books.Find(b => b.ISBN == isbn);

            if (book != null)
            {
                Console.Write("Enter New Title: ");
                book.Title = Console.ReadLine();

                Console.Write("Enter New Author: ");
                book.Author = Console.ReadLine();

                Console.Write("Enter New Publisher: ");
                book.Publisher = Console.ReadLine();

                Console.Write("Enter New Year: ");
                book.Year = Convert.ToInt32(Console.ReadLine());

                SaveToFile();
                Console.WriteLine("Book Updated");
            }
            else
            {
                Console.WriteLine("Book Not Found");
            }
        }

        static void SortBooks()
        {
            var sorted = books.OrderBy(b => b.Year).ThenBy(b => b.Title);

            foreach (var book in sorted)
            {
                DisplayBook(book);
            }
        }

        static void BorrowBook()
        {
            Console.Write("Enter ISBN to Borrow: ");
            string isbn = Console.ReadLine();

            Book book = books.Find(b => b.ISBN == isbn);

            if (book != null)
            {
                if (!book.IsBorrowed)
                {
                    book.IsBorrowed = true;
                    book.BorrowDate = DateTime.Now;
                    SaveToFile();

                    Console.WriteLine("Book Borrowed Successfully");
                }
                else
                {
                    Console.WriteLine("Book already borrowed. Reserved.");
                    book.IsReserved = true;
                    SaveToFile();
                }
            }
            else
            {
                Console.WriteLine("Book Not Found");
            }
        }

        static void BorrowedBooks()
        {
            foreach (var book in books)
            {
                if (book.IsBorrowed)
                {
                    DisplayBook(book);

                    DateTime dueDate = book.BorrowDate.AddDays(10);

                    if (DateTime.Now > dueDate)
                    {
                        int daysLate = (DateTime.Now - dueDate).Days;
                        double fine = daysLate * 0.50;

                        Console.WriteLine("Fine: €" + fine);
                    }
                }
            }
        }

        static void ReservedBooks()
        {
            foreach (var book in books)
            {
                if (book.IsReserved)
                {
                    DisplayBook(book);
                }
            }
        }

        static void DisplayBook(Book book)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine("ISBN: " + book.ISBN);
            Console.WriteLine("Title: " + book.Title);
            Console.WriteLine("Author: " + book.Author);
            Console.WriteLine("Publisher: " + book.Publisher);
            Console.WriteLine("Year: " + book.Year);
        }

        static void SaveToFile()
        {
            List<string> lines = new List<string>();

            foreach (var book in books)
            {
                string line = book.ISBN + "," +
                              book.Title + "," +
                              book.Author + "," +
                              book.Publisher + "," +
                              book.Year + "," +
                              book.IsBorrowed + "," +
                              book.IsReserved + "," +
                              book.BorrowDate;

                lines.Add(line);
            }

            File.WriteAllLines(filePath, lines);
        }

        static void LoadFromFile()
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] data = line.Split(',');

                    Book book = new Book();

                    book.ISBN = data[0];
                    book.Title = data[1];
                    book.Author = data[2];
                    book.Publisher = data[3];
                    book.Year = int.Parse(data[4]);
                    book.IsBorrowed = bool.Parse(data[5]);
                    book.IsReserved = bool.Parse(data[6]);
                    book.BorrowDate = DateTime.Parse(data[7]);

                    books.Add(book);
                }
            }
        }
    }
}
