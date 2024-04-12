using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.UI.Extensions;

namespace ZJJ.DVDCentral.UI.Models
{
    public static class Authenticate
    {
        public static bool IsAuthenticated(HttpContext context)
        {
            if (context.Session.GetObject<User>("user") != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}