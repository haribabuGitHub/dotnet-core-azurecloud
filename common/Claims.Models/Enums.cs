namespace Claims.Models
{
    public class Enums
    {
        public enum RelType
        {
            FETCH,
            CREATE,
            SAVE,
            DELETE
        }

        /// <summary>
        /// Local ResourceType enum.
        /// </summary>
        public enum LocalResourceType
        {
            /// <summary>
            /// The labels.
            /// </summary>
            Lables = 0,

            /// <summary>
            /// The alertmessage.
            /// </summary>
            AlertMessages = 1,

            /// <summary>
            /// The toolbar.
            /// </summary>
            Tooltips = 2,

            /// <summary>
            /// The buttons.
            /// </summary>
            Buttons = 4,

            /// <summary>
            /// The dropdown.
            /// </summary>
            Dropdown = 13,
        }

        /// <summary>
        /// Global ResourceType enum.
        /// </summary>
        public enum GlobalResourceType
        {
            /// <summary>
            /// The inlinemessage.
            /// </summary>
            InlineMessages = 0,

            /// <summary>
            /// The alertmessage.
            /// </summary>
            AlertMessages = 1,

            /// <summary>
            /// The errormessage.
            /// </summary>
            ErrorMessages = 3,

            /// <summary>
            /// The toolbartooltip.
            /// </summary>
            ToolbarTooltip = 4,
        }

        /// <summary>
        /// ResourceType ENUM.
        /// </summary>
        public enum ResType
        {
            /// <summary>
            /// The inlinemessage.
            /// </summary>
            LOCAL = 0,

            /// <summary>
            /// The alertmessage.
            /// </summary>
            GLOBAL = 1,
        }
    }

}
