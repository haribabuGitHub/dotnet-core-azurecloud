using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.JwtAuthenticator
{
    public class JWTModel
    {

        private string m_audience;
        private string m_issued_utc;
        private string m_expires_utc;
        private string m_protected_token;
        private string m_signing_key;
        private string m_client_id;

        public string AUDIENCE
        {
            set { m_audience = value; }
            get { return m_audience; }
        }

        public string CLIENT_ID
        {
            set { m_client_id = value; }
            get { return m_client_id; }
        }

        public string ISSUED_UTC
        {
            set { m_issued_utc = value; }
            get { return m_issued_utc; }
        }

        public string EXPIRES_UTC
        {
            set { m_expires_utc = value; }
            get { return m_expires_utc; }
        }


        public string PROTECTED_TOKEN
        {
            set { m_protected_token = value; }
            get { return m_protected_token; }
        }

        public string SIGNING_KEY
        {
            set { m_signing_key = value; }
            get { return m_signing_key; }
        }
    }
}