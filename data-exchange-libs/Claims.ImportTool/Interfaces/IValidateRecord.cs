
using ImportTools.Models;

namespace ImportTools.Interfaces
{
   public interface IValidateRecord
    {
        //sbose34 added a parameter of Globals class object
        public void ValidateData(Globals Globals);
    }
}
