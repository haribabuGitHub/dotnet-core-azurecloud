
namespace Utilities.Application.Models.PowerView
{
    using System.Collections.Generic;

    public class ViewsList
    {
        /// <summary>
        /// ViewList Class constructor
        /// </summary>
        public ViewsList()
        {
            this.PowerViewList = new List<View>();
        }

        public List<View> PowerViewList { get; set; }

    }
}