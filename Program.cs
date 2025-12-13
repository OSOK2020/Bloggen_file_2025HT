using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Remoting.Messaging;
using System.Diagnostics.Eventing.Reader;

namespace Study_Planner_CLI
{
    class Program
    {
        static void Main(string[] args)
        {
            bool runBlog = true;
            string path = "notes.txt"; // saves in the program’s folder
            int searchCount = 0;

            while (runBlog) // Main loop
            {
                Console.Clear();
                Console.WriteLine("Welcome to the StudyPlanner\n\nMenu:\n");
                Console.WriteLine("(1) Input\n(2) Output\n(3) Search\n(4) Edit\n(5) Delete\n(6) Exit\n");
                Console.WriteLine("Choose an option (1-6):");

                Int32.TryParse(Console.ReadLine(), out int menuChoice);

                switch (menuChoice)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        // Title + text + Date
                        var notes = new List<NoteEntry>();
                        Console.WriteLine("How many Notes (Titles + Text) do you want to write in?");
                        Int32.TryParse(Console.ReadLine(), out int numberOfNotes);
                        for (int i = 0; i < numberOfNotes; i++)
                        {
                            Console.Clear();
                            Console.WriteLine("Write in your notes below:\n");
                            Console.WriteLine($"\nNote {i + 1}:");

                            Console.Write("Enter Title: ");
                            string title = Console.ReadLine();

                            Console.Write("Enter Text: ");
                            string text = Console.ReadLine();
                            notes.Add(new NoteEntry
                            {
                                Title = title,
                                Text = text,
                                Date = DateTime.Now
                            });
                        }
                        // Save all notes to file
                        using (StreamWriter sw = new StreamWriter(path, append: true))
                        {
                            foreach (var note in notes)
                            {
                                sw.WriteLine(note.ToString());
                                sw.WriteLine(new string('-', 40)); // separator
                            }
                        }

                        Console.WriteLine($"\nAll {numberOfNotes} notes saved to {path}.");
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        if (File.Exists(path))
                        {
                            Console.WriteLine("\n--- All Notes ---\n");
                            string[] lines = File.ReadAllLines(path);

                            foreach (string line in lines)
                            {
                                Console.WriteLine(line);
                            }
                        }
                        else
                        {
                            Console.WriteLine("No notes found. Please add notes first.");
                        }
                        Console.WriteLine("Press Enter to return.");
                        Console.ReadLine();
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        bool searching = true;

                        while (searching)
                        {
                            ShowSearchCount(searchCount);
                            Console.WriteLine("Choose (1) Search or (2) Exit search:");
                            Int32.TryParse(Console.ReadLine(), out int searchChoice);

                            if (searchChoice == 1)
                            {
                                if (File.Exists(path))
                                {
                                    Console.WriteLine("Enter the title to search:");
                                    string searchTitle = Console.ReadLine().ToUpper();
                                    string[] lines = File.ReadAllLines(path);
                                    for (int j = 0; j < lines.Length; j += 2)
                                    {
                                        Console.WriteLine($"Here are all the titles available: {j},");
                                    }

                                    Console.WriteLine($"\n--- Searching for {searchTitle} ---\n");

                                    for (int i = 0; i < lines.Length; i ++)
                                    {   // Look for lines that contain userInput (case-insensitive): "..."
                                        if (lines[i].ToUpper().Contains(searchTitle))
                                        {
                                            Console.WriteLine($"\nI found your search on line {i + 1} with the following content:\n" +
                                                $"{lines[i]}\n{lines[i + 1]}");
                                            Console.WriteLine(new string('-', 40));
                                        }
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("No notes file found, please add notes first.");
                                }

                                searchCount++;
                            }
                            else if (searchChoice == 2)
                            {
                                Console.WriteLine("Exiting search.");
                                searching = false;
                            }
                            else
                            {
                                Console.WriteLine("Invalid input. Choose 1 or 2.");
                            }
                        }
                        Console.WriteLine("Press Enter to return.");
                        Console.ReadLine();
                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        // 1. Check if file exists
                        if (File.Exists(path))
                        {
                            Console.WriteLine("\n--- Current File Content ---\n");
                            string[] lines = File.ReadAllLines(path);

                            for (int i = 0; i < lines.Length; i++)
                            {
                                Console.WriteLine($"{i + 1}: {lines[i]}");
                            }

                            // 2. Ask user which line to edit
                            bool editErase = true;
                            while (editErase)
                            {
                                Console.WriteLine("\nEnter the line number interval you want to edit (1) or erase (2): ");
                                int.TryParse(Console.ReadLine(), out int editOrErase);

                                if (editOrErase != 1)
                                {
                                    if (editOrErase != 2)
                                    {
                                        Console.WriteLine("Invalid input, please enter 1 or 2.");
                                        editErase = false;
                                    }
                                }
                                Console.WriteLine("From: ");
                                int.TryParse(Console.ReadLine(), out int lineNumberStart);
                                Console.WriteLine("To:");
                                int.TryParse(Console.ReadLine(), out int lineNumberEnd);

                                if (editOrErase == 2 && lineNumberStart <= lineNumberEnd &&
                                    lineNumberStart > 0 && lineNumberEnd > 0 && lineNumberEnd <= lines.Length)
                                {
                                    // Create a new array without that line
                                    var updatedLines = new List<string>(lines);

                                    // Compute 0-based start and count
                                    int startIndex = lineNumberStart - 1;
                                    int count = lineNumberEnd - lineNumberStart + 1;

                                    // Remove the block in one operation
                                    updatedLines.RemoveRange(startIndex, count);

                                    // Save once
                                    File.WriteAllLines(path, updatedLines);

                                    editErase = false;
                                }
                                else if (editOrErase == 1 && lineNumberStart <= lineNumberEnd &&
                                    lineNumberStart > 0 && lineNumberEnd > 0 && lineNumberEnd <= lines.Length)
                                {
                                    for (int i = lineNumberStart - 1; i < lineNumberEnd; i++)
                                    {
                                        Console.WriteLine($"\nCurrent content (line {i + 1}): {lines[i]}");
                                        Console.Write("Enter new content: ");
                                        string newContent = Console.ReadLine();

                                        // Replace the current line
                                        lines[i] = newContent;
                                    }

                                    bool overWriteOrNot = true;
                                    while (overWriteOrNot)
                                    {
                                        // 4. Ask if user wants to save with a different name
                                        Console.Write("\nEnter a new filename to save (or press Enter to overwrite original): ");
                                        string newFileName = Console.ReadLine();
                                        if (string.IsNullOrWhiteSpace(newFileName))
                                        {
                                            Console.WriteLine("Enter 'Y' if you are sure you want to overwrite the original file or press enter 'N' if you don't want to");
                                            string areYouSure = Console.ReadLine();
                                            if (areYouSure.ToUpper() == "N")
                                            {
                                                Console.WriteLine("You did not overwrite the file");
                                                overWriteOrNot = false;
                                            }
                                            else if (areYouSure.ToUpper() == "Y")
                                            {
                                                // Overwrite original
                                                File.WriteAllLines(path, lines);
                                                Console.WriteLine("\nFile updated successfully!");
                                                overWriteOrNot = false;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Wrong user input! Please enter 'Y' to overwrite or 'N' to skip overwriting the file");
                                            }
                                        }
                                        else
                                        {
                                            // Save under new name
                                            File.WriteAllLines(newFileName, lines);
                                            Console.WriteLine($"\nFile saved successfully as {newFileName}!");
                                            overWriteOrNot = false;
                                        }
                                    }
                                    editErase = false;
                                }
                                else
                                    Console.WriteLine("Invalid input, enter either 1 or 2");
                            }
                        }
                        else
                        {
                            Console.WriteLine("File not found. Please create it first.");
                        }
                        break;

                    case 5:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        // Delete file option
                        if (File.Exists(path))
                        {
                            Console.Write("Are you sure you want to delete the file? (y/n): ");
                            string confirm = Console.ReadLine();

                            if (confirm.Equals("y", StringComparison.OrdinalIgnoreCase))
                            {
                                File.Delete(path);
                                Console.WriteLine("\nFile deleted successfully.");
                            }
                            else
                            {
                                Console.WriteLine("\nFile deletion canceled.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("File not found.");
                        }
                        break;

                    case 6:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        Console.WriteLine("Goodbye! Blog is closing (Quitting Study_Planner).");
                        runBlog = false;
                        Console.WriteLine("Press any key to exit.");
                        break;
                    
                    default:
                        Console.WriteLine("Invalid input for the Menu");
                        break;
                }
            }
        }
        public class NoteEntry
        {
            public string Title { get; set; }
            public string Text { get; set; }
            public DateTime Date { get; set; }

            public override string ToString()
            {
                return $"{Date.ToShortDateString()} - {Title}\n{Text}\n";
            }
        }
            static void ShowSearchCount(int count)
        {
            if (count == 0)
                Console.WriteLine("No searches have been made yet.");
            else
                Console.WriteLine($"Search function used {count} times.");
        }
    }
}
