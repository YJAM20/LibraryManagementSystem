using System;

class Book
{
    private string title;
    private string author;
    private bool isBorrowed;

    public string Title { get { return title; } set { title = value; } }
    public string Author { get { return author; } set { author = value; } }
    public bool IsBorrowed { get { return isBorrowed; } }

    public Book(string t, string a)
    {
        title = t;
        author = a;
        isBorrowed = false;
    }

    public void Borrow()
    {
        isBorrowed = true;
    }

    public void Return()
    {
        isBorrowed = false;
    }
}

interface IBorrowable
{
    void BorrowBook(Book b);
    void ReturnBook(Book b);
}

abstract class Member
{
    protected string name;
    protected string id;

    public string Name { get { return name; } }
    public string Id { get { return id; } }

    public Member(string n, string i)
    {
        name = n;
        id = i;
    }

    public abstract double CalcLateFee(int days);
}

class StudentMember : Member, IBorrowable
{
    public StudentMember(string n, string i) : base(n, i) { }

    public void BorrowBook(Book b)
    {
        if (!b.IsBorrowed)
        {
            b.Borrow();
            Console.WriteLine(name + " borrowed " + b.Title);
        }
    }

    public void ReturnBook(Book b)
    {
        if (b.IsBorrowed)
        {
            b.Return();
            Console.WriteLine(name + " returned " + b.Title);
        }
    }

    public override double CalcLateFee(int days)
    {
        return days * 0.5;
    }
}

class TeacherMember : Member, IBorrowable
{
    public TeacherMember(string n, string i) : base(n, i) { }

    public void BorrowBook(Book b)
    {
        if (!b.IsBorrowed)
        {
            b.Borrow();
            Console.WriteLine(name + " borrowed " + b.Title);
        }
    }

    public void ReturnBook(Book b)
    {
        if (b.IsBorrowed)
        {
            b.Return();
            Console.WriteLine(name + " returned " + b.Title);
        }
    }

    public override double CalcLateFee(int days)
    {
        return days * 0.3;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Book b1 = new Book("C# Basics", "John Doe");
        Book b2 = new Book("OOP in Depth", "Jane Smith");

        StudentMember s = new StudentMember("Ahmed", "S1");
        TeacherMember t = new TeacherMember("Sara", "T1");

        s.BorrowBook(b1);
        s.ReturnBook(b1);
        Console.WriteLine("Late fee for Ahmed: " + s.CalcLateFee(3));

        t.BorrowBook(b2);
        t.ReturnBook(b2);
        Console.WriteLine("Late fee for Sara: " + t.CalcLateFee(2));
    }
}
