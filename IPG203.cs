using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    // 4. Delegate Definition
    public delegate void TransactionFailedHandler(string itemId, string reason);

    // 1. Interface - Abstraction
    public interface IBorrowable
    {
        string GetId();
        void Borrow(string borrowerName);
        void Return();
        bool IsBorrowed();
        void DisplayDetails();
    }

    // 2. Abstract Class - Abstraction & Base for Inheritance
    public abstract class LibraryItem : IBorrowable
    {
        private string _id;
        private string _title;
        protected bool _isBorrowed { get; set; }
        protected string _borrower { get; set; }

        // 4.1 Event (using '?' to resolve C# 8 Nullable warning)
        public event TransactionFailedHandler? TransactionFailed;

        // 3. Encapsulation: ID (Read-Only after construction)
        public string Id
        {
            get => _id;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ID cannot be empty.");
                _id = value;
            }
        }

        // 3. Encapsulation: Title (Read-Only after construction, consistent with _title field)
        public string Title
        {
            get => _title;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                _title = value;
            }
        }

        public bool IsBorrowed() => _isBorrowed;

        // Correct Protected Constructor
        protected LibraryItem(string id, string title)
        {
            Id = id;
            Title = title;
            _isBorrowed = false;
            _borrower = string.Empty;
        }

        public string GetId() => Id;

        // Helper method to raise the event
        protected virtual void OnTransactionFailed(string reason)
        {
            TransactionFailed?.Invoke(this.Id, reason);
        }

        // 4.2 Borrow method
        public virtual void Borrow(string borrowerName)
        {
            if (!_isBorrowed)
            {
                _isBorrowed = true;
                _borrower = borrowerName;
                Console.WriteLine($"Item '{Title}' borrowed by {borrowerName}.");
            }
            else
            {
                string reason = $"Already borrowed by {_borrower}.";
                Console.WriteLine($"Item '{Title}' is already borrowed by {_borrower}");
                OnTransactionFailed(reason);
            }
        }

        public virtual void Return()
        {
            if (_isBorrowed)
            {
                Console.WriteLine($"Item '{Title}' returned by {_borrower}.");
                _isBorrowed = false;
                _borrower = string.Empty;
            }
            else
            {
                Console.WriteLine($"Item '{Title}' is currently not borrowed.");
            }
        }

        public abstract void DisplayDetails();
    }

    // 3. Derived Class: Book
    public class Book : LibraryItem
    {
        public string Author { get; set; }
        public int PageCount { get; set; }

        public Book(string id, string title, string author, int pageCount)
            : base(id, title)
        {
            // 5. Use the Static Class for validation
            if (!DataValidator.IsPositive(pageCount))
            {
                throw new ArgumentOutOfRangeException(nameof(PageCount), "Page count must be positive.");
            }
            Author = author;
            this.PageCount = pageCount;
        }

        public override void DisplayDetails()
        {
            Console.WriteLine("\n--- Book Details ---");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Pages: {PageCount}");
            Console.WriteLine($"Status: {(_isBorrowed ? $"Borrowed by {_borrower}" : "Available")}");
        }

        public override void Borrow(string borrowerName)
        {
            Console.WriteLine("📚 Borrowing Book...");
            base.Borrow(borrowerName);
        }
    }

    // 3. Derived Class: Magazine
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public DateTime PublicationDate { get; set; }

        public Magazine(string id, string title, int issueNumber, DateTime publicationDate)
            : base(id, title)
        {
            this.IssueNumber = issueNumber;
            this.PublicationDate = publicationDate;
        }

        public override void DisplayDetails()
        {
            Console.WriteLine("\n--- Magazine Details ---");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Issue No: {IssueNumber}");
            Console.WriteLine($"Date: {PublicationDate.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Status: {(_isBorrowed ? $"Borrowed by {_borrower}" : "Available")}");
        }

        public override void Borrow(string borrowerName)
        {
            Console.WriteLine("📰 Borrowing Magazine...");
            base.Borrow(borrowerName);
        }
    }

    // 3. Derived Class: DVD
    public class DVD : LibraryItem
    {
        public string Genre { get; set; }
        public int DurationMinutes { get; set; }

        public DVD(string id, string title, string genre, int durationMinutes)
            : base(id, title)
        {
            this.Genre = genre;
            this.DurationMinutes = durationMinutes;
        }

        public override void DisplayDetails()
        {
            Console.WriteLine("\n--- DVD Details ---");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Genre: {Genre}");
            Console.WriteLine($"Duration: {DurationMinutes} minutes");
            Console.WriteLine($"Status: {(_isBorrowed ? $"Borrowed by {_borrower}" : "Available")}");
        }

        public override void Borrow(string borrowerName)
        {
            Console.WriteLine("💿 Borrowing DVD...");
            base.Borrow(borrowerName);
        }

        public override void Return()
        {
            Console.WriteLine("💿 Returning DVD...");
            base.Return();
        }
    }

    // 5. Static Class for Data Validation
    public static class DataValidator
    {
        public static bool IsValidId(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && id.Length <= 10;
        }

        public static bool IsPositive(int value)
        {
            return value > 0;
        }
    }

    // Library Class
    public class Library
    {
        private List<LibraryItem> _items;
        public string LibraryName { get; set; }

        // 5.2 Static Property to track the total item count
        private static int _totalItemCount = 0;

        public static int TotalItemCount
        {
            get { return _totalItemCount; }
        }

        public Library(string name)
        {
            LibraryName = name;
            _items = new List<LibraryItem>();
        }

        public void AddItem(LibraryItem item)
        {
            _items.Add(item);
            // 5. Increment the static counter
            _totalItemCount++;
            Console.WriteLine($"✓ Added item '{item.Title}' to the library.");

            // 4.3 Subscribe to the failure event
            item.TransactionFailed += HandleFailedTransaction;
        }

        // 4.3 Event Handler (Responder to the event)
        public void HandleFailedTransaction(string id, string reason)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[SYSTEM LOG] Transaction failed (ID: {id}), Reason: {reason}");
            Console.ResetColor();
        }

        public void DisplayAllItems()
        {
            Console.WriteLine($"\n{'═',60}");
            Console.WriteLine($"Contents of Library: {LibraryName}");
            Console.WriteLine($"{'═',60}");

            foreach (var item in _items)
            {
                item.DisplayDetails();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("🏛️  Library Management System - OOP Project");
            Console.WriteLine($"{'═',60}\n");

            Library mainLibrary = new Library("Central Library");

            Book book1 = new Book("B001", "Programming in C#", "Ahmed Mohamed", 450);
            Book book2 = new Book("B002", "Data Algorithms", "Fatima Ali", 380);
            Magazine mag1 = new Magazine("M001", "Tech Magazine", 42, new DateTime(2025, 10, 1));
            DVD dvd1 = new DVD("D001", "Programming Course", "Educational", 180);

            mainLibrary.AddItem(book1);
            mainLibrary.AddItem(book2);
            mainLibrary.AddItem(mag1);
            mainLibrary.AddItem(dvd1);

            Console.WriteLine($"\n{'═',60}");
            Console.WriteLine($"5. Total Items in System: {Library.TotalItemCount}");
            Console.WriteLine($"{'═',60}\n");

            book1.Borrow("Mohamed Khalid");
            Console.WriteLine();
            book1.Borrow("Layla Omar");

            Console.WriteLine($"\n{'═',60}");
            Console.WriteLine("✓ Program finished successfully");
            Console.WriteLine($"{'═',60}");
        }
    }
}

