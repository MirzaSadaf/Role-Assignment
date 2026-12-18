using ShopEase.Models;

namespace ShopEase.Utils
{
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}