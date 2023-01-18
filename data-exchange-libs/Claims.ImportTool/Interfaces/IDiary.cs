
using ImportTools.Models;

namespace ImportTools.Interfaces
{
  public  interface IDiary
    {
        //sbose34 added a parameter of Globals class object
        void CreateDiary(Globals Globals);
    }
}
