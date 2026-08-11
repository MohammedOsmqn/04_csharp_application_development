namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    /// Class with aprogram that demonstrates various Disk, Directory/Folder and file operations
    /// </summary>
    public class FileOperations
    {
        static void Main(string[] args)
        {
            string appFolder = Directory.GetCurrentDirectory();
            string fileFolder = appFolder.ReplaceLineEndings("\\bin\\debug\net8.0");
            string fileName = "\\ADSE2309.txt";
            string filePath = fileFolder + fileName;

            // Display the executing application's current loction/path
            Console.WriteLine("The application was launched from " + appFolder);
            Console.WriteLine($"Where we all be creating our file:\n{filePath}");

            // Check and dispaly whether the file exists or not
            Console.WriteLine((File.Exists(filePath) ? $"The file  {fileName} exists" :
                $"The file {fileName} doesnt exist"));

            // Check if the file exists and create it if not
            if (File.Exists(filePath))
                Console.WriteLine($"The file  {fileName}was not created as it already exists.");
            else
            {
                Console.WriteLine(@"Please write .....\nCreating the file");
                File.Create(filePath);
            }

            // Display the properties of the created file
            DisplayFileProperties(filePath);

            // Prompt the user foer string to be appended to the file
            Console.WriteLine($"Please eneter the text to be written to the {fileName} ");
            string content2Write = Environment.NewLine + Console.ReadLine();

            // Write the string from the user to the file 
            bool success = writeToFile(filePath, content2Write);
        }
        private static void DisplayFileContents(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string fileContents = Environment.NewLine + File.ReadAllText(filePath);
                    Console.WriteLine(fileContents);
                }
                else
                {
                    throw new FileNotFoundException();
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("The file " + filePath + "\n" +
                    "doesn\'t exist. \nPlease create it then try again");
            }
            catch (Exception e)
            {
                Console.WriteLine("The error \n" +
                       e.Message + "\noccured!");
            }
        }

        private static bool writeToFile(string filePath, string contentToWrite)
        {
            bool operationStatus = false;
            try
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException();
                else
                {
                    File.AppendAllText(filePath, contentToWrite);
                    operationStatus = true;
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("The file " + filePath + "\n" +
                    "doesn\'t exist. \nPlease create it then try again");
            }
            catch (Exception e)
            {
                Console.WriteLine("The error \n" +
                       e.Message + "\noccured!");
            }
            return operationStatus;
        }
        public static void DisplayFileProperties(String filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException();
                else
                {
                    long sizeInBytes = new FileInfo(filePath).Length;
                    string dateCreated = File.GetCreationTime(filePath).ToString();
                    string lastAccessed = File.GetLastAccessTime(filePath).ToString();
                    string lastWrite = File.GetLastWriteTime(filePath).ToString();
                    //Display the file properties and contents
                    Console.WriteLine("Properties of the file\n" +
                        "-------------------------------------\n" +
                        "Size : {0} Bytes\n" +
                        "Date created: {1}\n" +
                        "Last access date: {2}\n" +
                        "Last modification date: {3}\n" +
                        "-------------------------------------\n",
                        sizeInBytes, dateCreated, lastAccessed, lastWrite);
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("The file " + filePath + "\n" +
                    "doesn\'t exist. \nPlease create it then try again");
            }
            catch (Exception e)
            {
                Console.WriteLine("The error \n" +
                       e.Message + "\noccured!");
            }
        }
        private static void DisplayDriveInfo()
        {
            // Get information about each fixed disk drive
            Console.WriteLine("Drive Information:");
            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                if (d.DriveType == DriveType.Fixed)
                {
                    Console.WriteLine("---------------------------------");
                    Console.WriteLine("Drive Name: {0}", d.Name);
                    Console.WriteLine("Drive Size: {0} KB ", d.TotalSize / 1024);
                    Console.WriteLine("Free Space: {0} KB", d.TotalFreeSpace / 1024);
                    Console.WriteLine("Drive Type: {0}", d.DriveType);
                    Console.WriteLine("---------------------------------");
                }
            }
        }
    }
}
