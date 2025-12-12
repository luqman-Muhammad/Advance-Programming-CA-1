using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, string> files = new Dictionary<string, string>();

    static void Main()
    {
        LoadFiles();

        while (true)
        {
            Console.WriteLine("\n1: Search Extension");
            Console.WriteLine("2: Show All");
            Console.WriteLine("0: Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Search();
            }
            else if (choice == "2")
            {
                ShowAll();
            }
            else if (choice == "0")
            {
                break;
            }
        }
    }

    static void LoadFiles()
    {
        files.Add(".mp4", "Video file");
        files.Add(".mov", "Apple video");
        files.Add(".avi", "Video file");
        files.Add(".mkv", "Video file");
        files.Add(".webm", "Web video");
        files.Add(".mp3", "Music file");
        files.Add(".wav", "Audio file");
        files.Add(".flac", "Audio file");
        files.Add(".aac", "Audio file");
        files.Add(".jpg", "Image file");
        files.Add(".png", "Image file");
        files.Add(".gif", "Image file");
        files.Add(".bmp", "Image file");
        files.Add(".pdf", "PDF document");
        files.Add(".docx", "Word file");
        files.Add(".xlsx", "Excel file");
        files.Add(".pptx", "PowerPoint file");
        files.Add(".txt", "Text file");
        files.Add(".html", "Web page");
        files.Add(".css", "Style file");
        files.Add(".js", "JavaScript");
        files.Add(".py", "Python file");
        files.Add(".java", "Java file");
        files.Add(".cs", "C# file");
    }

    static void Search()
    {
        Console.Write("Enter extension: ");
        string ext = Console.ReadLine().ToLower();

        if (!ext.StartsWith("."))
        {
            ext = "." + ext;
        }

        if (files.ContainsKey(ext))
        {
            Console.WriteLine(ext + " - " + files[ext]);
        }
        else
        {
            Console.WriteLine("Not found!");
        }
    }

    static void ShowAll()
    {
        Console.WriteLine("\nAll Extensions:");
        foreach (var item in files)
        {
            Console.WriteLine(item.Key + " - " + item.Value);
        }
    }
}