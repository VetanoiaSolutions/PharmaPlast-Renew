namespace Pharmaplast.Domain.Constants
{
    public static class ApplicationConstants
    {
        public const string OrderByAscending = "ASC";
        public const string OrderByDescending = "DESC";
    }

    public static class RoleNames
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";

        /// <summary>For [Authorize(Roles = RoleNames.Staff)] on every admin endpoint.</summary>
        public const string Staff = SuperAdmin + "," + Admin;
    }
}
