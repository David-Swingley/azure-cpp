namespace CPP.Data.Business.Sessions
{
    public class SessionUser
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public ushort LoginType { get; set; }

        public string DataJson { get; set; }
    }
}
