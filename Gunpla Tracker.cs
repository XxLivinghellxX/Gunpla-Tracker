class Program
{
    static void Main(string[] args)
    {
        List<GunplaKit> ownedKits = new List<GunplaKit>();

        //#region manualData 
        //{
        //    GunplaKit kit1 = new GunplaKit();
        //    kit1.Name = "Destiny Gundam";
        //    kit1.Grade = GunplaGrade.HG;
        //    kit1.Status = BuildStatus.Completed;
        //    kit1.Type = BuildType.StraightBuild;
        //    ownedKits.Add(kit1);
        //}

        //{
        //    GunplaKit kit2 = new GunplaKit();
        //    kit2.Name = "Unicorn Gundam";
        //    kit2.Grade = GunplaGrade.HG;
        //    kit2.Status = BuildStatus.Completed;
        //    kit2.Type = BuildType.CustomBuild;
        //    ownedKits.Add(kit2);
        //}
        //#endregion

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

    static bool GoBackToMenu(string input)
    {
        if (input.Equals("O", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine();
            return true;
        }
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
        Console.WriteLine("Enter the grade of the Gunpla kit (Haro_BearGuy, EG, SD, MGSD, HG, RG, MG, FM, MGEX, PG, Other): ");
        bool validGrade = false;
        while (!validGrade)
        {

            string gradeInput = Console.ReadLine() ?? "";
            if (Enum.TryParse(gradeInput, true, out GunplaGrade grade)
                && Enum.IsDefined(typeof(GunplaGrade), grade))
            {
                newKit.Grade = grade;
                validGrade = true;
            }
            else
            {
                Console.WriteLine("Invalid grade. Please enter a valid grade (Haro_BearGuy, EG, SD, MGSD, HG, RG, MG, FM, MGEX, PG, Other).");
            }
        }

        //build status selection
        Console.WriteLine();
        Console.WriteLine("Enter the build status of the Gunpla kit (NotStarted, InProgress, Completed): ");
        bool validStatus = false;
        while (!validStatus)
        {
            string statusInput = Console.ReadLine() ?? "";
            if (Enum.TryParse(statusInput, true, out BuildStatus status)
                && Enum.IsDefined(typeof(BuildStatus), status))
            {
                newKit.Status = status;
                validStatus = true;
            }
            else
            {
                Console.WriteLine("Invalid status. Please enter a valid status (NotStarted, InProgress, Completed).");
            }
        }

        // Build stage selection
        if (newKit.Status == BuildStatus.InProgress)
        {
            Console.WriteLine();
            Console.WriteLine("Enter the current build stage (Build, Paint, PanelLine, Decal, Decoration): ");
            bool validStage = false;
            while (!validStage)
            {
                string stageInput = Console.ReadLine() ?? "";
                if (Enum.TryParse(stageInput, true, out BuildStage stage)
                    && Enum.IsDefined(typeof(BuildStage), stage))
                {
                    newKit.Stage = stage;
                    validStage = true;
                }
                else
                {
                    Console.WriteLine("Invalid stage. Please enter a valid stage.");
                }
            }
        }

        //build type selection
        Console.WriteLine();
        Console.WriteLine("Enter the build type of the Gunpla kit (StraightBuild, PaintBuild, CustomBuild, ClearKit_SpecialCoating, NotSpecified): ");
        bool validType = false;
        while (!validType)
        {
            string typeInput = Console.ReadLine() ?? "";
            if (Enum.TryParse(typeInput, true, out BuildType type)
                && Enum.IsDefined(typeof(BuildType), type))
            {
                newKit.Type = type;
                validType = true;
            }
            else
            {
                Console.WriteLine("Invalid type. Please enter a valid type (StraightBuild, PaintBuild, CustomBuild, ClearKit_SpecialCoating, NotSpecified).");
            }
        }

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
        string ExitOption = Console.ReadLine();
        if (ExitOption.Equals("X", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Have a good day building Gunplas!");
            Environment.Exit(0);
        }
    }
    static void ModifyExistingKit(List<GunplaKit> ownedKits)
    {   
        if (ownedKits.Count == 0)
        {
            Console.WriteLine("You have no kits. Time to buy more!");
            Console.WriteLine();
            Console.WriteLine("Would you like to continue (Press [X]) to close the application)");
            string ExitOption = Console.ReadLine();
            if (ExitOption.Equals("X", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Have a good day building Gunplas!");
                Environment.Exit(0);
            }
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
            foreach (GunplaKit kit in ownedKits)
            {
                if (kit.Name.Contains(kitToModify, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(kit.Name);
                    matchCount++;
                    modifyKit = kit;
                }
            }

            if (matchCount == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No matching kits found. Please enter a valid kit name or press [O] to go back to menu.");
                kitToModify = Console.ReadLine() ?? "";
                if (GoBackToMenu(kitToModify))
                {
                    break; // or return test 
                }
            }

            else if (matchCount > 1 && modifyKit != null)
            {
                Console.WriteLine();
                Console.WriteLine("Multiple matching kits found. Please refine your search or press [O] to go back to menu.");
                kitToModify = Console.ReadLine() ?? "";
                if (GoBackToMenu(kitToModify))
                {
                    break;
                }
            }

            else if (matchCount == 1 && modifyKit != null)
            {
                ValidateKitName = true;

                while (true)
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
                    if (GoBackToMenu(continueEdit))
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
                            Console.WriteLine("Enter the new grade for the kit (Haro_BearGuy, EG, SD, MGSD, HG, RG, MG, FM, MGEX, PG, Other): ");
                            bool modifyValidGrade = false;
                            while (!modifyValidGrade)
                            {
                                string gradeInput = Console.ReadLine() ?? "";
                                if (Enum.TryParse(gradeInput, true, out GunplaGrade grade)
                                    && Enum.IsDefined(typeof(GunplaGrade), grade))
                                {
                                    modifyKit.Grade = grade;
                                    modifyValidGrade = true;
                                    Console.WriteLine($"Grade updated to '{modifyKit.Grade}' successfully.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid grade. Please enter a valid grade.");
                                }
                            }
                            break;

                        case "STATUS":
                            Console.WriteLine();
                            Console.WriteLine("Enter the new status for the kit (NotStarted, InProgress, Completed): ");
                            bool modifyValidStatus = false;
                            while (!modifyValidStatus)
                            {
                                string statusInput = Console.ReadLine() ?? "";
                                if (Enum.TryParse(statusInput, true, out BuildStatus status)
                                    && Enum.IsDefined(typeof(BuildStatus), status))
                                {
                                    modifyKit.Status = status;
                                    modifyValidStatus = true;

                                    if (status != BuildStatus.InProgress)
                                    {
                                        modifyKit.Stage = null;
                                    }
                                    Console.WriteLine($"Status updated to '{modifyKit.Status}' successfully.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid status. Please enter a valid status.");
                                }
                            }
                            break;

                        case "STAGE":
                            Console.WriteLine();
                            if (modifyKit.Status == BuildStatus.InProgress)
                            {
                                Console.WriteLine("Enter the new stage for the kit (Build, Paint, PanelLine, Decal, Decoration): ");
                                bool modifyValidStage = false;
                                while (!modifyValidStage)
                                {
                                    string stageInput = Console.ReadLine() ?? "";
                                    if (Enum.TryParse(stageInput, true, out BuildStage stage)
                                        && Enum.IsDefined(typeof(BuildStage), stage))
                                    {
                                        modifyKit.Stage = stage;
                                        modifyValidStage = true;
                                        Console.WriteLine($"Stage updated to '{modifyKit.Stage}' successfully.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid stage. Please enter a valid stage.");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Stage can only be modified if the status is InProgress."); //check if the stage is not null when status is not inprogress, if not null, clear stage to null and inform user that stage has been cleared
                                Console.WriteLine();
                            }
                            break;

                        case "TYPE":
                            Console.WriteLine();
                            Console.WriteLine("Enter the new type for the kit (StraightBuild, PaintBuild, CustomBuild, ClearKit_SpecialCoating, NotSpecified): ");
                            bool modifyValidType = false;
                            while (!modifyValidType)
                            {
                                string typeInput = Console.ReadLine() ?? "";
                                if (Enum.TryParse(typeInput, true, out BuildType type)
                                    && Enum.IsDefined(typeof(BuildType), type))
                                {
                                    modifyKit.Type = type;
                                    modifyValidType = true;
                                    Console.WriteLine($"Type updated to '{modifyKit.Type}' successfully.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid type. Please enter a valid type.");
                                }
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
            }
        }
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
        string ExitOption = Console.ReadLine();
        if (ExitOption.Equals("X", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Have a good day building Gunplas!");
            Environment.Exit(0);
        }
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
