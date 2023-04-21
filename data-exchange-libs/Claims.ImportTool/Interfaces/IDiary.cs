
using Claims.Models;
using ImportTools.Models;

namespace ImportTools.Interfaces
{
  public  interface IDiary
    {
        //sbose34 added a parameter of Globals class object
        void CreateDiaryDataVerification(Globals Globals);
       
        //psable added for RMA-102437
        void CreateDiaryForValidation(Globals Globals, ConnectionStrings connectionStrings);
    }
}
