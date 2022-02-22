namespace Claims.JwtAuthenticator
{
    public class JwtModel
    {
        public string AUDIENCE { get; set; }

        public string CLIENT_ID { get; set; }

        public string ISSUED_UTC { get; set; }

        public string EXPIRES_UTC { get; set; }

        public string PROTECTED_TOKEN { get; set; }

        public string SIGNING_KEY { get; set; }
    }
}