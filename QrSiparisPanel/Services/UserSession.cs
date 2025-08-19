namespace QrSiparisPanel.Services
{
    public class UserSession
    {
        private static UserSession _instance;

        public static UserSession Instance => _instance ??= new UserSession();

        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int CompanyId { get; set; }
        public string? UserName { get; set; }
        public string? RoleName { get; set; }
        public string? ProfilImg { get; set; }

        public string? Name { get; set; }
        public string? SurName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public int Password { get; set; }
        public int TitleId { get; set; }
        
        private UserSession() { }

        public void Clear()
        {
            UserId = 0;
            UserName = null;
            RoleName = null;
            ProfilImg = null;
            RoleId = 0;
            CompanyId = 0;
            Name = null;
            SurName = null;
            PhoneNumber = null;
            Password = 0;
            EmailAddress = null;
            TitleId = 0;

        }
    }
}
