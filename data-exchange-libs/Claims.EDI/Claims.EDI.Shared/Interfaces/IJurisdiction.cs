namespace Claims.EDI.Shared.Interfaces
{
    using Claims.Security;
    using System.Collections.Generic;

    public interface IJurisdiction
    {
        public object ProcessJurisValidations(Dictionary<string, object> InputParams, UserLogin userLogin, List<string> ErrorList);
    }
}
