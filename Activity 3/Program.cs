using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace MyApp
{
    internal class Program
    {
        class Book
        {
            public string Title { get; private set; }
            public string Author { get; private set; }
            public int Pages { get; private set; }
            public string Genre { get; private set; }
            public int Year { get; private set; }

            public Book()
            {
                this.Title = "Rogger Rabbit";
                this.Author = "John Doe";
                this.Pages = 300;
                this.Genre = "Comedy";
                this.Year = 1985;
            }

            public void display()
            {
                Console.WriteLine($"Title: {Title}, Author: {Author}, Pages: {Pages}, Genre: {Genre}, Year: {Year}");
            }

            public void updateBookName()
            {
                Console.WriteLine("Enter new book title:");
                string? newTitle = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newTitle))
                {
                    this.Title = newTitle;
                    Console.WriteLine("Book title updated successfully.");
                }
                else
                {
                    Console.WriteLine("Invalid title. No changes made.");
                }
            }
        }

        class BanBook : Book
        {
            public string? AgeGroup { get; private set; }
            public string? Reason { get; private set; }

            public string BookTitle
            {
                get { return Title; }
            }
        }

        class EBook : Book
        {
            public double FileSizeMB { get; private set; }
            public string Format { get; private set; }

            public EBook() : base()
            {
                this.FileSizeMB = 2.5;
                this.Format = "PDF";
            }

            public void DisplayEBook()
            {
                Console.WriteLine("Want to see the ebook details? (yes/no)");
                string? answer = Console.ReadLine();
                if (answer != null && answer.ToLower() == "yes")
                {
                    display();
                    Console.WriteLine($"File Size: {FileSizeMB} MB, Format: {Format}");
                }
            }
        }

        class AudioBook : Book
        {
            public double DurationHours { get; private set; }
            public string Narrator { get; private set; }

            public AudioBook() : base()
            {
                this.DurationHours = 7.5;
                this.Narrator = "Jane Smith";
            }

            public void DisplayAudioBook()
            {
                display();
                Console.WriteLine($"Duration: {DurationHours} hours, Narrator: {Narrator}");
            }
        }

        class IllustratedBook : Book
        {
            public int NumberOfIllustrations { get; private set; }
            public string Illustrator { get; private set; }

            public IllustratedBook() : base()
            {
                this.NumberOfIllustrations = 50;
                this.Illustrator = "Alex Brown";
            }

            public void DisplayIllustratedBook()
            {
                display();
                Console.WriteLine($"Number of Illustrations: {NumberOfIllustrations}, Illustrator: {Illustrator}");
            }
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Book Information:");
                Book myBook = new Book();
                myBook.display();

                Console.WriteLine("Want to update the book title? (yes/no)");
                string? response = Console.ReadLine();
                if (response != null && response.ToLower() == "yes")
                {
                    myBook.updateBookName();
                    myBook.display();
                }
                else if (response != null && response.ToLower() == "no")
                {
                    Console.WriteLine("No changes made to the book title.");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
                }
                Console.WriteLine("Do you want to see details of other book types? (yes/no)");
                string? detailAnswer = Console.ReadLine();
                if (detailAnswer != null) detailAnswer = "yes";
                {

                    EBook myEBook = new EBook();
                    myEBook.DisplayEBook();

                    AudioBook myAudioBook = new AudioBook();
                    myAudioBook.DisplayAudioBook();

                    IllustratedBook myIllustratedBook = new IllustratedBook();
                    myIllustratedBook.DisplayIllustratedBook();

                    Console.WriteLine("Do you want to leave the program? (yes/no)");
                    string? exitAnswer = Console.ReadLine();
                    if (exitAnswer != null && exitAnswer.ToLower() == "yes")
                    {
                        Console.WriteLine("Exiting the program. Goodbye!");
                        break;
                    }
                }
            }
        }
    }
}

