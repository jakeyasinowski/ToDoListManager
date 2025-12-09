// TODO List Manager
// Written by Jake Yasinowski A00315825

// Declaring Variables and Arrays
int userChoice;
int taskCount = 0;
int incTaskCount = 0;
string userInput;
string[] taskList = new string[10];

// Starting the DisplayMenu Loop
DisplayMenu();

void DisplayMenu()
{
    while (true) // While loop to loop through options menu
    {
        // Clear console and show options menu before asking for user input
        Console.Clear();
        Console.Write($"=== TODO List Manager === \n1. Add a task \n2. View all tasks \n3. Mark task as complete \n4. Delete a task \n5. View incomplete tasks only \n6. Export toDoList to a .txt file \n7. Import toDoList from a .txt file \n8. Exit \nEnter your choice: ");
        UserInputIntVerifier();

        // If else statement to check what option the user chose
        if (userChoice == 1) // Add Task
        {
            AddTask();
            DisplayMenu();
        }
        else if (userChoice == 2) // View tasks
        {
            ViewAllTasks();
            // Waits for user to press a key before going back to options menu
            Console.WriteLine("\nPress any key to go back to the options menu");
            Console.ReadKey();
            DisplayMenu();
        }
        else if (userChoice == 3) // Mark tasks as complete
        {
            MarkTaskCompleted();
            DisplayMenu();
        }
        else if (userChoice == 4) // Delete task
        {
            DeleteTask();
            DisplayMenu();
        }
        else if (userChoice == 5) // View incomplete tasks only
        {
            ViewIncompleteTasks();
            DisplayMenu();
        }
        else if (userChoice == 6) // Export .txt file
        {
            ExportToDoList();
        }
        else if (userChoice == 7) // Import .txt file
        {
            ImportToDoList();
        }
        else if (userChoice == 8) // Exit program
        {
            Console.WriteLine("Exiting the program now");
            Thread.Sleep(1500);
            Environment.Exit(0);
        }
        else
        {
            // Tells user about error and waits for user to press a key before going back to options menu
            Console.WriteLine("\nThis is not a valid input! Press any key to go back to the options menu.");
            Console.ReadKey();
            DisplayMenu();
        }


    }
}




void AddTask() // Add Task
{
    Console.Clear();

    if (taskCount > 9)
    {
        Console.WriteLine("Task limit reached! Delete a task before trying to add another one.");
        Console.WriteLine("Press any key to go back to the options menu");
        Console.ReadKey();
    }
    else
    {
        Console.Write("Enter the name of the task you want to add: ");
        userInput = Console.ReadLine();

        if (string.IsNullOrEmpty(userInput))
        {
            Console.WriteLine("This is not a valid task!");
            Console.WriteLine("Press any key to go back to the options menu");
            Console.ReadKey();
        }
        else
        {
            taskList[taskCount] = userInput;
            taskCount++;
            Console.WriteLine("Press any key to go back to the options menu");
            Console.ReadKey();
        }
    }
}

void ViewAllTasks() // View tasks
{
    Console.Clear();

    if (taskCount == 0)
    {
        Console.WriteLine("No tasks have been added yet, go add some before continuing.");
    }
    else
    {
        Console.WriteLine("=== Task List ===");
        // Loop to go through array and print out each task in the array
        for (int i = 0; i < taskCount; i++)
        {
            Console.WriteLine((i + 1) + ". " + taskList[i]);
        }
    }
}

void MarkTaskCompleted() // Mark tasks as complete
{
    // Shows all tasks and prompts user on which one they want to mark as done
    ViewAllTasks();
    if (taskCount == 0)
        return;

    Console.Write("Select which task you want to mark as done: ");
    UserInputIntVerifier();
    if (userChoice > taskCount || userChoice < 0)
    {
        // Tells user about error and waits for user to press a key before going back to options menu
        Console.WriteLine("\nThis is not a valid input! Press any key to go back to the options menu.");
        Console.ReadKey();
    }
    else
    {
        // Check to see if task is already marked as done
        bool doneCheck = taskList[userChoice - 1].Contains("[DONE]");
        if (doneCheck)
        {
            // Tells user that the task is already marked as done and prompts then to go back to the options menu
            Console.WriteLine("\nThis task is already marked as done.");
            Console.WriteLine("Press any key to go back to the options menu");
            Console.ReadKey();
        }
        else
        {
            // Adds [DONE] to chosen task and prompts user to go back to the options menu
            taskList[userChoice - 1] = ("[DONE] " + taskList[userChoice - 1]);
            Console.WriteLine("\nTask " + userChoice + " marked as done.");
            Console.WriteLine("Press any key to go back to the options menu");
            Console.ReadKey();

        }
    }
}

void DeleteTask() // Deletes tasks
{
    // Shows all tasks to user and prompts them to pick which task they want to delete
    ViewAllTasks();
    Console.Write("Select which task you want to delete: ");
    UserInputIntVerifier();
    if (userChoice > taskCount || userChoice < 0)
    {
        // Tells user about error and waits for user to press a key before going back to options menu
        Console.WriteLine("\nThis is not a valid input! Press any key to go back to the options menu.");
        Console.ReadKey();
    }
    else
    {
        // Shifts all values in the array over before decreasing taskCount by 1
        for (int i = userChoice - 1; i < taskCount; i++)
        {
            taskList[i] = taskList[i + 1];
        }
        taskCount--;

        Console.WriteLine("\nTask " + userChoice + " has been deleted.");
        Console.WriteLine("Press any key to go back to the options menu");
        Console.ReadKey();

    }
}

void ViewIncompleteTasks() // Shows user incomplete tasks
{
    Console.Clear();
    // for loop to check which tasks are not done and display them to user
    for (int i = 0; i < taskCount - 1; i++)
    {
        bool doneCheck = taskList[i].Contains("[DONE]");
        if (doneCheck)
        {
        }
        else
        {
            Console.WriteLine(i + ". " + taskList[i]);
            incTaskCount++;
        }
    }

    // Check to see if there are any tasks left to be completed
    if (incTaskCount == 0)
    {
        // Tells user all tasks are completed before prompting them to return to the options menu
        Console.WriteLine("\nAll tasks are completed.");
        Console.WriteLine("Press any key to go back to the options menu");
        Console.ReadKey();
    }
    else
    {
        // Displays all uncompleted tasks to user before prompting them to return to the options menu
        Console.WriteLine("\nThere are " + incTaskCount + " tasks left to be completed.");
        Console.WriteLine("Press any key to go back to the options menu");
        Console.ReadKey();
    }
}

void UserInputIntVerifier() // Verifies if user input can be converted into an integer
{
    userInput = Console.ReadLine();

    // Confirms that the user input can be converted into an integer
    if (int.TryParse(userInput, out userChoice))
    {
        return;
    }
    else
    {
        // Tells user about error and waits for user to press a key before going back to options menu
        Console.WriteLine("\nThis is not a valid input! Press any key to go back to the options menu.");
        Console.ReadKey();
        DisplayMenu();
    }
}

void ExportToDoList()
{
    Console.Clear();

    // Get path to user's Documents folder
    string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    string filePath = Path.Combine(documentsPath, "ToDoList.txt");

    using (StreamWriter writer = new StreamWriter(filePath))
    {
        for (int i = 0; i < taskCount; i++)
        {
            writer.WriteLine(taskList[i]);
        }
    }

    Console.WriteLine($"Tasks exported successfully to {filePath}");
    Console.WriteLine("Press any key to go back to the options menu");
    Console.ReadKey();
}

void ImportToDoList()
{
    Console.Clear();

    // Get path to user's Documents folder
    string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    string filePath = Path.Combine(documentsPath, "ToDoList.txt");

    if (File.Exists(filePath))
    {
        string[] lines = File.ReadAllLines(filePath);
        taskCount = 0;

        for (int i = 0; i < lines.Length && i < taskList.Length; i++)
        {
            taskList[i] = lines[i];
            taskCount++;
        }

        Console.WriteLine("Tasks imported successfully from Documents!");
    }
    else
    {
        Console.WriteLine("No ToDoList.txt file found in Documents to import.");
    }

    Console.WriteLine("Press any key to go back to the options menu");
    Console.ReadKey();
}