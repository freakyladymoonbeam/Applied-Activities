using System.Text.RegularExpressions; // This is for the Regex class used in ImportTasks().

// Jacqueline Warner-Smith
// A00333799
// Hello! Welcome to my To-Do List Manager! :3 This is an application that takes user input and makes a neat lil to-do list for them.
// There are 6 options: add a task, view all tasks, mark a task as complete, delete a task, view incomplete tasks only, and exit the application.
// Also, the to-do list can have up to 10 items at a time. I worked hard on this, and I'm proud of it! I hope you enjoy it. :3

namespace ToDoListManager
{
    class Program
    {
        static string DisplayMenu()
        {
            Console.Clear(); //  This is to keep the console nice and clean!
            Console.WriteLine("==============================");
            Console.WriteLine("      To-Do List Manager");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Add a task");
            Console.WriteLine("2. View all tasks");
            Console.WriteLine("3. Mark task as complete");
            Console.WriteLine("4. Delete a task");
            Console.WriteLine("5. View incomplete tasks only");
            Console.WriteLine("6. Export To-Do list to file");
            Console.WriteLine("7. Import To-Do list from file");
            Console.WriteLine("8. Exit");
            Console.WriteLine();
            Console.Write("Please select an option (1-8): ");
            string userChoice = Console.ReadLine();
            Console.WriteLine();
            return userChoice;
        }

        static void AddTask(string[] taskList, int taskCount)
        // ^^ "string[] taskList" is the checklist array, and "int taskCount" is the number of items in the checklist. ^^
        {
            Console.Write("Please enter a task to add to your To-Do List: ");
            string userTask = Console.ReadLine();
            switch (userTask)
            {
                case "": // This is to prevent a task with no text from being added.
                    Console.WriteLine();
                    Console.WriteLine("Task cannot be empty!");
                    AddTask(taskList, taskCount); // This will prompt the user to reattempt to add a task.
                    break;
                case "[DONE]": // This is to prevent a task that just says "[DONE]" from being added.
                    Console.WriteLine();
                    Console.WriteLine("Invalid entry!");
                    AddTask(taskList, taskCount);
                    break;
                default:
                    if (userTask.Length < 6) // It kept breaking when I tested MarkTaskComplete() with short tasks.
                    {
                        Console.WriteLine();
                        Console.WriteLine("Task must be at least 6 characters long.");
                        AddTask(taskList, taskCount);
                    }
                    else
                    {
                        taskList[taskCount] = userTask;
                        // ^^ This turns the user input into an item in taskList and indexes it at the current taskCount increment. ^^
                        // For example, if there are 3 items in the checklist, the next item will be indexed at "3" (which is the 4th position).
                        Console.WriteLine();
                        Console.Write("Task successfully added to To-Do List.");
                    }
                    break;
            }
        }

        static void ViewAllTasks(string[] taskList, int taskCount)
        {
            if (taskCount == 0)
            {
                Console.Write("No tasks yet!"); // This is some error handling for when there's nothing in the checklist! I love error handling. :3
            }
            else
            {
                Console.WriteLine("Your To-Do List:");
                for (int i = 0; i < taskCount; i++) // This will display each item in the checklist, up to the current taskCount increment.
                {
                    Console.WriteLine($"{i + 1}. {taskList[i]}"); // The "+ 1" is so the display starts at 1 instead of 0.
                }
            }
        }

        static void MarkTaskComplete(string[] taskList, int taskCount)
        {
            ViewAllTasks(taskList, taskCount); // This shows the user the current checklist before they choose a task to mark as complete.
            Console.Write("Enter the number of the task that you want to mark as complete: ");
            if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber >= 1 && taskNumber <= taskCount)
            // ^^ This checks if the number the user entered is valid, and turns it into the variable "taskNumber". ^^
            {
                int index = taskNumber - 1; // The "- 1" is to convert taskNumber to an index number the system can read correctly.
                if (taskList[index].Substring(0, 6) != "[DONE]")
                // ^^ This checks if the task is already marked as completed by checking if the first 6 characters are "[DONE]". ^^
                {
                    taskList[index] = $"[DONE] {taskList[index]}"; // This appends the task with "[DONE]" to mark it as complete.
                    Console.WriteLine($"Task {taskNumber} marked as complete!");
                }
                else
                {
                    Console.WriteLine("Task is already marked as complete.");
                }
            }
            else
            {
                Console.WriteLine("Invalid task number!"); // Heehee I love error handling!!!!!!!!!!
            }
        }

        static void DeleteTask(string[] taskList, int taskCount)
        {
            ViewAllTasks(taskList, taskCount);
            Console.Write("Enter the number of the task that you want to delete: ");
            if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber >= 1 && taskNumber <= taskCount)
            // ^^ This does the same thing that it does in MarkTaskComplete(). ^^
            {
                int index = taskNumber - 1;
                for (int i = index; i < taskCount - 1; i++)
                {
                    taskList[i] = taskList[i + 1];
                }
                taskList[taskCount - 1] = null;
                // ^^ I used "null" further down to check if a task was added successfully, and I wrote that before I wrote this. ^^
                // I was messing around with how to delete items in arrays with maximum grace, and "null" came to me in a flash of brilliance.
                // I'm weirdly excited to use "null" in different applications now?? idk how to explain it lol.
                Console.WriteLine($"Task {taskNumber} deleted successfully!");
            }
            else
            {
                Console.WriteLine("Invalid task number!");
            }
        }

        static void ViewIncompleteTasks(string[] taskList, int taskCount)
        {
            bool hasIncompleteTasks = false;
            // ^^ I'm okay with using longer variable names if I'm only going to use them for a specific method/section and nothing else. ^^
            // Otherwise I try to limit them to two short words. Anyway, this is a nice little flag that changes if there are any incomplete tasks.
            Console.WriteLine("Incomplete Tasks:");
            for (int i = 0; i < taskCount; i++)
            {
                if (taskList[i].Substring(0, 6) != "[DONE]")
                // ^^ This makes it so that it'll only display tasks that aren't marked as complete. ^^
                {
                    Console.WriteLine($"{i + 1}. {taskList[i]}");
                    hasIncompleteTasks = true;
                }
            }
            if (!hasIncompleteTasks)
            {
                Console.WriteLine("All tasks completed! Great job!");
            }
        }

        static void ExportTasks(string[] taskList, int taskCount)
        {
            if (taskCount == 0) // This will prevent exporting if there are no tasks in the checklist.
            {
                Console.WriteLine("No tasks to export.");
                return;
            }

            Console.Write("Enter the filename to export to (e.g., todo.txt): ");
            string filename = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(filename)) // This will prevent the filename from being empty or just spaces.
            {
                Console.WriteLine("Invalid filename.");
                return;
            }

            try
            {
                var numberedTasks = taskList // This will create a numbered list of tasks for exporting.
                    .Take(taskCount) // This ensures only the tasks up to taskCount are taken.
                    .Select((task, index) => $"{index + 1}. {task}"); // This numbers each task.

                File.WriteAllLines(filename, numberedTasks); // This writes the numbered tasks to the specified file.
                Console.WriteLine($"Tasks successfully exported to {filename}");
            }
            catch (Exception ex) // This is some error handling for file writing issues.
            {
                Console.WriteLine($"Error exporting tasks: {ex.Message}");
            }
        }

        static int ImportTasks(string[] taskList, int currentTaskCount)
        {
            Console.Write("Enter the filename to import from (e.g., todo.txt): ");
            string filename = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(filename))
            {
                Console.WriteLine("Invalid filename.");
                return currentTaskCount;
            }

            if (!File.Exists(filename))
            {
                Console.WriteLine("File does not exist.");
                return currentTaskCount;
            }

            try
            {
                string[] importedTasks = File.ReadAllLines(filename);

                int spaceLeft = taskList.Length - currentTaskCount;
                int tasksToImport = Math.Min(spaceLeft, importedTasks.Length);

                // Regex to match leading number and dot with optional spaces, e.g. "1. ", "23. "
                Regex leadingNumberPattern = new Regex(@"^\s*\d+\.\s*");

                for (int i = 0; i < tasksToImport; i++)
                {
                    string task = importedTasks[i];
                    if (!string.IsNullOrWhiteSpace(task))
                    {
                        // Remove leading number and dot if present
                        task = leadingNumberPattern.Replace(task, "");
                        taskList[currentTaskCount + i] = task;
                    }
                }

                Console.WriteLine($"{tasksToImport} tasks imported from {filename}.");
                return currentTaskCount + tasksToImport;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error importing tasks: {ex.Message}");
                return currentTaskCount;
            }

            // sorry my comments aren't as detailed here, I was getting a bit tired while writing this part lol. my brain is soup.
        }

        static void Main(string[] args)
        {
            string[] taskList = new string[11];  // It kept breaking if I put it at 10 and tried to add more than 10 items.
            int taskCount = 0;
            bool checkList = true;
            while (checkList)
            {
                switch (DisplayMenu())
                {
                    case "1":
                        if (taskCount < 10)
                        {
                            AddTask(taskList, taskCount);
                            if (taskList[taskCount] != null && !string.IsNullOrEmpty(taskList[taskCount]))
                            // ^^ We talked about string.IsNullOrEmpty() in class, right? Or am I misremembering? ^^
                            // I just kind of already knew it existed? Maybe I learned it on Codecademy or something.
                            // This checks if there was a task actually added (i.e. it wasn't empty/invalid), and, if so, increments taskCount.
                            {
                                taskCount++;
                            }
                        }
                        else
                        {
                            Console.Write("Task list is full!");
                        }
                        Console.WriteLine();
                        Console.Write("Press Enter to return to the main menu.");
                        Console.ReadLine();
                        // ^^ I put this here because of the Console.Clear() at the start of DisplayMenu(). ^^
                        break;
                    case "2":
                        ViewAllTasks(taskList, taskCount);
                        Console.WriteLine();
                        Console.Write("Press Enter to return to the main menu.");
                        Console.ReadLine();
                        break;
                    case "3":
                        MarkTaskComplete(taskList, taskCount);
                        Console.WriteLine();
                        Console.Write("Press Enter to return to the main menu.");
                        Console.ReadLine();
                        break;
                    case "4":
                        DeleteTask(taskList, taskCount);
                        if (taskCount > 0)
                        {
                            taskCount--;
                            // ^^ This is to decrement taskCount when a task is deleted, so it won't give an error when adding new tasks later. ^^
                        }
                        Console.WriteLine();
                        Console.Write("Press Enter to return to the main menu.");
                        Console.ReadLine();
                        break;
                    case "5":
                        ViewIncompleteTasks(taskList, taskCount);
                        Console.WriteLine();
                        Console.Write("Press Enter to return to the main menu.");
                        Console.ReadLine();
                        break;
                    case "6":
                        ExportTasks(taskList, taskCount);
                        Console.WriteLine();
                        Console.Write("Press Enter to return to the main menu.");
                        Console.ReadLine();
                        break;
                    case "7":
                        taskCount = ImportTasks(taskList, taskCount);
                        Console.WriteLine();
                        Console.Write("Press Enter to return to the main menu.");
                        Console.ReadLine();
                        break;
                    case "8":
                        Console.WriteLine("Exiting the To-Do List. Goodbye!");
                        checkList = false;
                        break;
                    default:
                        Console.Write("Invalid selection! "); // Error handling is my favourite thing. ...Don't tell that to any future employers.
                        Console.Write("Press Enter to return to the menu.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}