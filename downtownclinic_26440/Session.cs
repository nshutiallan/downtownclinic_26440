namespace downtownclinic_26440
{
    public static class Session
    {
        public enum UserRole { Patient, Doctor, Manager }

        public static int UserID { get; set; }
        public static string? UserName { get; set; }
        public static UserRole Role { get; set; }

        public static void Clear()
        {
            UserID = 0;
            UserName = null;
            Role = UserRole.Patient;
        }
    }
}
