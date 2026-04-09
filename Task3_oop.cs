using System;


class Book
{
    private string title;
    private string author;
    private string isbn;
    private bool isAvailable = true;

    public string Title
    {
        get { return title; }
        set { title = value; }
    }

    public string Author
    {
        get { return author; }
        set { author = value; }
    }

    public string ISBN
    {
        get { return isbn; }
        set { isbn = value; }
    }

    public bool IsAvailable
    {
        get { return isAvailable; }
        set { isAvailable = value; }
    }

    public virtual void DisplayBookInfo()
    {
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("Available: " + IsAvailable);
        Console.WriteLine("----------------");
    }
}

class PrintedBook : Book
{
    public override void DisplayBookInfo()
    {
        Console.WriteLine("Printed Book: "   + Title);
         Console.WriteLine("Available: " + IsAvailable);
       Console.WriteLine("----------------");
    }
}

class Member
{
    private string name;
    private int id;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public Book[] borrowed = new Book[3];
    public int count = 0;

    public void BorrowBook(Book b)
    {
        if (count == 3) { 
        
            Console.WriteLine("Max 3 books!");
            return;
        }

        if (b.IsAvailable) {

        
            borrowed[count] = b;

            count++;
            b.IsAvailable = false;
            Console.WriteLine(Name + " borrowed " + b.Title);
        }
        else
        {
            Console.WriteLine("Book not available");
        }
    }

    public void ReturnBook(Book b) { 
    
        for (int i = 0; i < count; i++) { 
        
            if (borrowed[i] == b) { 
             
                b.IsAvailable = true;

                for (int j = i; j < count - 1; j++)
                {
                    borrowed[j] = borrowed[j + 1];
                }count--;

                               
                Console.WriteLine(Name + " returned " + b.Title);
                break;
            }
        }
    }
}

class Library
{
    public Book[] books = new Book[10];
    public int bookCount = 0;

    public Member[] members = new Member[10];
    public int memberCount = 0;

    public void AddBook(Book b)
    {
        books[bookCount] = b;
        bookCount++;
        Console.WriteLine("Book added: " + b.Title);
    }

    public void RegisterMember(Member m)
    {
         members[memberCount] = m;
        memberCount++;
        Console.WriteLine("Member registered: " + m.Name);
    }

    public void ShowAllBooks()
    {
        Console.WriteLine("\n=== Library Books ===");
        for (int i = 0; i < bookCount; i++) { 
        
            Console.WriteLine("Index: " + i);
            books[i].DisplayBookInfo();
        }
    }

    public void ShowAvailableBooks()
    {
        Console.WriteLine("\n=== Available Books ===");
        for (int i = 0; i < bookCount; i++) { 

        
            if (books[i].IsAvailable)
            {
                Console.WriteLine("Index: " + i);
                books[i].DisplayBookInfo();
            }
        }
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to Library System ");
         Library lib = new Library();
        Member m = new Member();
          m.Name = "Eslam";
        m.Id = 1;
        lib.RegisterMember(m);
          int choice;

        do
        {
            Console.WriteLine("\n1 Add Book");
            Console.WriteLine("2 Show All Books");
            Console.WriteLine("3 Show Available Books");
            Console.WriteLine("4 Borrow Book");
            Console.WriteLine("5 Return Book");
            Console.WriteLine("6 Exit");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Book b = new Book();

                Console.Write("Enter Title: ");
                b.Title = Console.ReadLine();

                Console.Write("Enter Author: ");
                b.Author = Console.ReadLine();

                Console.Write("Enter ISBN: ");
                b.ISBN = Console.ReadLine();

                lib.AddBook(b);
            }

            else if (choice == 2)
            {
                lib.ShowAllBooks();
            }

            else if (choice == 3)
            {
                lib.ShowAvailableBooks();
            }

            else if (choice == 4)
            {
                lib.ShowAvailableBooks();
                Console.Write("Enter book index: ");
                int i = int.Parse(Console.ReadLine());

                if (i < lib.bookCount)
                    m.BorrowBook(lib.books[i]);
            }

            else if (choice == 5)
            {
                lib.ShowAllBooks();
                Console.Write("Enter book index: ");
                int i = int.Parse(Console.ReadLine());

                if (i < lib.bookCount)
                    m.ReturnBook(lib.books[i]);
            }

        } while (choice != 6);
    }
}