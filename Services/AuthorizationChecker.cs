using Microsoft.AspNetCore.Mvc;

namespace StudentExit.Services
{
    public static class AuthorizationChecker
    {
        public static bool IsWithinWindow(DateTime scanTime, DateTime startTime, DateTime endTime)
        {
            return scanTime >= startTime && scanTime <= endTime;
        }
    }
}