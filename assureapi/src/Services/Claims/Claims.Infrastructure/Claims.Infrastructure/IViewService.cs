using Claims.Application;
using Claims.Security;

namespace Claims.Infrastructure
{
    public interface IViewService
    {
        public string GetView(ViewData viewData, UserLogin userLogin);
    }
}