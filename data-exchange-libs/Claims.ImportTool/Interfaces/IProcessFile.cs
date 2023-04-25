using ImportTools.Models;

namespace ImportTools.Interfaces
{
    public interface IProcessFile
    {
        //sbose34 added a parameter of Globals class object
        public bool ProcessData(char separator, Globals Globals);
    }
}
