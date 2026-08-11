namespace sess09_event_delegates_and_collections
{
    /// <summary>
    /// This class rep a basic user account with info such as userid, username and pasword. can be used for systems requiring authentication like online accounts or POS
    /// </summary>
  public class UserAccount
    {
        private static long initialID = 1001L;

        /// <summary>
        /// Retrieves/fetches the unique identifer for the user account.
        /// This property is read-only and is automatically assigned during accoun creation.
        /// </summary>

        public long UserID { get; }

        public string Username { get; set; }

        public string Password { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAccount"/> class with a specified username and password.
        /// The UserID is automatically assigned from a static counter that increments with each new instance.
        /// </summary>
        /// <param name="username">The username associated with the user account.</param>
        /// <param name="password">The password associated with the user account.</param>

        public UserAccount(string username, string password)
        {
            this.Username = username;
            this.Password = password;
            this.UserID = initialID++;
        }

        public override string ToString()
        {
            return $"User Account Information:" +
                 $"\n--------------------------------" +
                 $"\nUser ID:{this.UserID}" +
                 $"\nUser name:{this.Username}" +
                 $"\nUser Password:{this.Password.Remove(1, (this.Password.Length - 2)).Insert
                   (1, "**********")}" + //hide the password characters
                 $"\n--------------------------------";



        }
    }
}
