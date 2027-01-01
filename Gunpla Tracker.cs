class Program
{
    static void Main(string[] args)
    {
        List<GunplaKit> ownedKits = new List<GunplaKit>();

        #region manualData 
        {
            GunplaKit kit1 = new GunplaKit();
            kit1.Name = "Destiny Gundam";
            kit1.Grade = GunplaGrade.HG;
            kit1.Status = BuildStatus.Completed;
            kit1.Type = BuildType.StraightBuild;
            ownedKits.Add(kit1);
        }

        {
            GunplaKit kit2 = new GunplaKit();
            kit2.Name = "Unicorn Gundam";
            kit2.Grade = GunplaGrade.HG;
            kit2.Status = BuildStatus.Completed;
            kit2.Type = BuildType.CustomBuild;
            ownedKits.Add(kit2);
        }
        #endregion

        #region mainLoop
        bool running = true;
        while (running)
        {
            string choice = DisplayMainMenu();
            switch (choice.ToUpper())
            {
                case "A":
                    AddNewGunpla(ownedKits);
                    break;

                case "B":
                    ModifyExistingKit(ownedKits);
                    break;

                case "C":
                    ViewCollection(ownedKits);
                    break;

                case "X":
                    running = false;
                    Console.WriteLine("Have a good day building Gunplas!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please choose from the available options [A, B, C, X].");
                    break;
            }
        }
        #endregion
    }

    static T GetValidEnum<T>(string prompt) where T : struct, Enum //check user input for valid enum 
    {
        while (true)
        {
            Console.WriteLine(prompt);

            string input = Console.ReadLine() ?? "";

            if (Enum.TryParse<T>(input, true, out T result)
                && Enum.IsDefined(typeof(T), result))
            {
                return result;
            }

            Console.WriteLine("Invalid input. Please try again.");
            Console.WriteLine();
        }
    }

    static bool HandleNavigation(string input)
    {
        if (input.Equals("X", StringComparison.OrdinalIgnoreCase)) // if user enter x, exit the application
        {
            Console.WriteLine("Exiting Gunpla Build Tracker... Have a good day building Gunplas!");
            Console.WriteLine();
            Environment.Exit(0);
        }

        if (input.Equals("O", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Returning to the main menu...");
            Console.WriteLine();
            return true;
        }
        // return input.Equals("O", StringComparison.OrdinalIgnoreCase); // if user enter o, return true.
        return false;
    }

    static string DisplayMainMenu()
    {
        Console.WriteLine("==============================");
        Console.WriteLine("Welcome to the Gunpla Build Tracker!");
        Console.WriteLine("What would you like to do today?");
        Console.WriteLine("-- Add a new Gunpla kit to your collection [A]");
        Console.WriteLine("-- Modify an existing kit [B]");
        Console.WriteLine("-- View your collection [C]");
        Console.WriteLine("-- Exit [X]");
        Console.WriteLine("==============================");
        Console.WriteLine("Please select your choice: ");
        string choice = Console.ReadLine() ?? "";
        return choice;

    }
    static void AddNewGunpla(List<GunplaKit> ownedKits)
    {
        GunplaKit newKit = new GunplaKit();
        Console.WriteLine();
        while (true)
        {
            Console.WriteLine("Enter the name of the Gunpla kit: ");
            string kitName = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(kitName))
            {
                Console.WriteLine("Kit name cannot be empty. Please try again.");
                continue;
            }
            newKit.Name = kitName;
            break;
        }


        //grade selection
        Console.WriteLine();
        newKit.Grade = GetValidEnum<GunplaGrade>(
            "Enter the grade of the Gunpla kit (Haro_BearGuy, EG, SD, MGSD, HG, RG, MG, FM, MGEX, PG, Other): " );

        //build status selection
        Console.WriteLine();
        newKit.Status = GetValidEnum<BuildStatus>(
            "Enter the build status (NotStarted, InProgress, Completed): ");

        // Build stage selection
        Console.WriteLine();
        if (newKit.Status == BuildStatus.InProgress)
        {
            newKit.Stage = GetValidEnum<BuildStage>(
                "Enter the current build stage (Build, Paint, PanelLine, Decal, Decoration): ");        
        }

        //build type selection
        Console.WriteLine();
        newKit.Type = GetValidEnum<BuildType>(
            "Enter the build type (StraightBuild, PaintBuild, CustomBuild, ClearKit_SpecialCoating, NotSpecified): ");

        //Add kit to a list
        //static void AddNewGunpla(List<GunplaKit> ownedKits);
        ownedKits.Add(newKit);
        Console.WriteLine();
        Console.WriteLine("=====================================");
        Console.WriteLine("       KIT ADDED SUCCESSFULLY");
        Console.WriteLine("=====================================");
        Console.WriteLine($"Name       : {newKit.Name}");
        Console.WriteLine($"Grade      : {newKit.Grade}");
        Console.WriteLine($"Status     : {newKit.Status}");
        Console.WriteLine($"Stage      : {newKit.Stage}");
        Console.WriteLine($"Build Type : {newKit.Type}");
        Console.WriteLine("=====================================");
        Console.WriteLine("Would you like to continue (Press [X]) to close the application)");
        string ExitOption = Console.ReadLine()  ?? "";
        HandleNavigation(ExitOption);
    }
    static void ModifyExistingKit(List<GunplaKit> ownedKits)
    {   
        if (ownedKits.Count == 0)
        {
            Console.WriteLine("You have no kits. Time to buy more!");
            Console.WriteLine();
            Console.WriteLine("Would you like to continue (Press [X]) to close the application)");
            string ExitOption = Console.ReadLine() ?? "";
            HandleNavigation(ExitOption);
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Which kit would you like to modify? Please enter the name of the kit: ");
        string kitToModify = Console.ReadLine() ?? "";

        int matchCount = 0;
        bool ValidateKitName = false;
        GunplaKit? modifyKit = null;

        //Search for the kit
        while (!ValidateKitName)
        {
            matchCount = 0; //always reset matchCount to 0 before searching for matching kits
            modifyKit = null;
            Console.WriteLine("Search result...");

            List<GunplaKit> matchingKits = new List<GunplaKit>();
            foreach (GunplaKit kit in ownedKits)
            {
                if (kit.Name.Contains(kitToModify, StringComparison.OrdinalIgnoreCase))
                {
                    matchingKits.Add(kit);
                    matchCount++;
                }
            }

            if (matchCount == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No matching kits found. Please enter a valid kit name or press [O] to go back to menu.");
                kitToModify = Console.ReadLine() ?? "";
                if (HandleNavigation(kitToModify))
                {
                    return; 
                }
            }

            else if (matchCount > 1 )
            {   
                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("Multiple matching kits found.");
                    Console.WriteLine("Please select the kit you want to modify from the list below .");
                    for (int i = 0; i < matchingKits.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}) {matchingKits[i].Name} ({matchingKits[i].Grade})");
                    }          
                    Console.WriteLine();
                    Console.WriteLine("Enter the number of the kit you want to modify, or press [O] to go back to menu.");
                    kitToModify = Console.ReadLine() ?? "";
                
                    if (HandleNavigation(kitToModify))
                    {   
                        return; 
                    }
                    else if (int.TryParse(kitToModify, out int selectedIndex) && selectedIndex >= 1 && selectedIndex <= matchingKits.Count)
                    {
                        modifyKit = matchingKits[selectedIndex - 1];
                        ValidateKitName = true;
                        matchCount = 1; 
                        break;
                       
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection. Please try again.");
                    }
                }
            }

            else if (matchCount == 1 )
            {
                modifyKit = matchingKits[0];
                ValidateKitName = true;
            }
        }

        while (modifyKit != null)
            {
                Console.WriteLine();
                Console.WriteLine("=====================================");
                Console.WriteLine("     Modifying kit: " + modifyKit.Name);
                Console.WriteLine("=====================================");
                Console.WriteLine($"Name       : {modifyKit.Name}");
                Console.WriteLine($"Grade      : {modifyKit.Grade}");
                Console.WriteLine($"Status     : {modifyKit.Status}");
                Console.WriteLine($"Stage      : {modifyKit.Stage}");
                Console.WriteLine($"Build Type : {modifyKit.Type}");
                Console.WriteLine("=====================================");
                Console.WriteLine();
                Console.WriteLine("What would you like to modify? [Name, Grade, Status, Stage, Type] or [O] to go back to menu.");
                string continueEdit = Console.ReadLine() ?? "";
                if (HandleNavigation(continueEdit))
                {
                    break;
                }

                switch (continueEdit.ToUpper())
                {
                    case "NAME":
                        Console.WriteLine();
                            
                        while (true)
                        {
                            Console.WriteLine("Enter the new name for the kit: ");
                            string newName = Console.ReadLine() ?? "";
                            if (string.IsNullOrWhiteSpace(newName))
                            {
                                Console.WriteLine("Kit name cannot be empty. Please try again.");
                                continue;
                            }
                            modifyKit.Name = newName;
                            Console.WriteLine($"Name updated to '{modifyKit.Name}' successfully.");
                            break;                                 
                        }
                        break;  


                    case "GRADE":
                        Console.WriteLine();
                        modifyKit.Grade = GetValidEnum<GunplaGrade>(
                            "Enter the new grade for the kit (Haro_BearGuy, EG, SD, MGSD, HG, RG, MG, FM, MGEX, PG, Other): ");
                        Console.WriteLine($"Grade updated to '{modifyKit.Grade}' successfully.");
                        break;
                             

                    case "STATUS":
                        Console.WriteLine();
                        modifyKit.Status = GetValidEnum<BuildStatus>(
                            "Enter the new status for the kit (NotStarted, InProgress, Completed): ");
                        if (modifyKit.Status != BuildStatus.InProgress)
                        {
                            modifyKit.Stage = null;
                            Console.WriteLine("The kit is not InProgress. Build stage has been cleared.");
                        }
                        Console.WriteLine($"Status updated to '{modifyKit.Status}' successfully.");
                        break;


                    case "STAGE":
                        Console.WriteLine();
                        if (modifyKit.Status == BuildStatus.InProgress)
                        {
                            modifyKit.Stage = GetValidEnum<BuildStage>(
                                "Enter the new stage for the kit (Build, Paint, PanelLine, Decal, Decoration): ");
                            Console.WriteLine($"Stage updated to '{modifyKit.Stage}' successfully.");
                        }  
                        else 
                        {
                            Console.WriteLine("Stage can only be modified if the status is InProgress."); 
                            Console.WriteLine();
                        }
                        break;
                            

                    case "TYPE":
                        Console.WriteLine();
                        modifyKit.Type = GetValidEnum<BuildType>(
                            "Enter the new type for the kit (StraightBuild, PaintBuild, CustomBuild, ClearKit_SpecialCoating, NotSpecified): ");
                        Console.WriteLine($"Type updated to '{modifyKit.Type}' successfully.");
                        break;


                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                    
                }
            }
        }


    static List<GunplaKit> FindMatchingKits( List<GunplaKit> ownedKits, string searchTerm)
    {
        List<GunplaKit> matchingKits = new List<GunplaKit>();
        foreach (GunplaKit kit in ownedKits)
        {
            if (kit.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            {
                matchingKits.Add(kit);
            }
        }
    return matchingKits;
}  
    
    static void ViewCollection(List<GunplaKit> ownedKits)
    {
        Console.WriteLine();
        Console.WriteLine("=====================================");
        Console.WriteLine("      YOUR GUNPLA COLLECTION (" + ownedKits.Count + ")");
        Console.WriteLine("=====================================");

        if (ownedKits.Count == 0)
        {
            Console.WriteLine("You have no kits. Time to buy more!");
        }

        foreach (GunplaKit kit in ownedKits)
        {
            Console.WriteLine($"Name       : {kit.Name}");
            Console.WriteLine($"Grade      : {kit.Grade}");
            Console.WriteLine($"Status     : {kit.Status}");
            Console.WriteLine($"Stage      : {kit.Stage}");
            Console.WriteLine($"Build Type : {kit.Type}");
            Console.WriteLine("-------------------------------------");
        }
        Console.WriteLine();
        Console.WriteLine("Would you like to continue (Press [X]) to close the application)");
        string ExitOption = Console.ReadLine()  ?? "";
        HandleNavigation(ExitOption);
    }

    #region stat
    public enum GunplaGrade
    {
        Haro_BearGuy,
        EG,
        SD,
        MGSD,
        HG,
        RG,
        MG,
        FM,
        MGEX,
        PG,
        Other
    }
    public enum BuildStatus
    {
        NotStarted,
        InProgress,
        Completed
    }
    public enum BuildStage
    {
        Build,
        Paint,
        PanelLine,
        Decal,
        Decoration
    }
    public enum BuildType
    {
        StraightBuild,
        PaintBuild,
        CustomBuild,
        ClearKit_SpecialCoating,
        NotSpecified
    }

    #endregion

    #region GunplaKit Class
    public class GunplaKit
    {
        public string Name { get; set; }

        public GunplaGrade Grade { get; set; }

        public BuildStatus Status { get; set; }

        public BuildStage? Stage { get; set; }

        public BuildType Type { get; set; }
    }
    #endregion
}
