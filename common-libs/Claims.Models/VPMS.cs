namespace Claims.Models
{
    using System.Collections.Generic;
    using System.Net.Http;

    public class VPMSInputModel
    {
        public List<VPMSInputobject> Inputobject { get; set; }
        public string FunctionToCall { get; set; }
        public string VPMFileName { get; set; }
    }

    public class VPMSInputobject
    {
        public string InputObjectName { get; set; }
        public string InputObjectValue { get; set; }
    }

    public class LoginRequest
    {
        public string EncryptedLicenseKey { get; set; }
    }

    public class LoginResponse
    {
        public LoginResponse()
        {

            this.Token = string.Empty;
            this.responseMsg = new HttpResponseMessage() { StatusCode = System.Net.HttpStatusCode.Unauthorized };
        }

        public string Token { get; set; }
        public HttpResponseMessage responseMsg { get; set; }

    }
}