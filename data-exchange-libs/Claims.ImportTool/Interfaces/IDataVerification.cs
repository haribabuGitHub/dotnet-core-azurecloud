using ImportTools.Models;
namespace ImportTools.Interfaces
{
    public interface IDataVerification
    {
        //sbose34 added a parameter of Globals class object
        public void CreateJson(Globals Globals);
    }
}
