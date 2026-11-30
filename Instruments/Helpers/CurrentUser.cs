using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using УП02.Helpers;

namespace УП02.Helpers
{
    public static class CurrentUser
    {
        public static Users_ User {  get; private set; }
        public static bool IsAuthorized => User != null;
        public static string FullName => User == null ? "Гость" : User.Full_Name;
        public static string RoleName => User?.Roles_?.Name;
        public static bool IsAdmin => RoleName == RolesNames.Administrator;
        public static bool IsManager => RoleName == RolesNames.Manager;
        public static bool CanSearchAndort => IsAdmin || IsManager;
        public static void Login (Users_ user) { User = user; }
        public static void Clear() { User = null; }
    }
}
