using AmplifiedDemoFramework.Models;

namespace AmplifiedDemoFramework.TestData
{
    public static class Users
    {
        public static User ValidUser()
        {
            return new User
            {
                Username = "standard_user",
                Password = "secret_sauce"
            };
        }

        public static User InvalidUser()
        {
            return new User
            {
                Username = "locked_out_user",
                Password = "secret_sauce"
            };
        }
    }
}
