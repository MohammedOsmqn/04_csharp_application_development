using BCrypt.Net;
namespace sess12_advanced_csharp_concepts
{
   public class BcryptDemo
    {
        static void Main(string[] args)
        {
            // Sample hardcoded password
            string password = "Sup#rsecretPass!&";

            // Use bycrpt to hash the password
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt());
            //string hashedPassword = BCrypt

            // display the hashed password
            Console.WriteLine($"Hashed password:{hashedPassword}");

            // Verify the user's password
            Console.WriteLine("Please verify/confirm your password ->");
            string verifyPassword = Console.ReadLine();

            bool isVerified = BCrypt.Net.BCrypt.Verify(verifyPassword, hashedPassword);

            Console.WriteLine(isVerified ? "Password verifeid successful" : "Password verififcation failed.");
        }
    }
}
