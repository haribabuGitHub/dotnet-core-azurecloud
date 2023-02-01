using System.Collections.Generic;

namespace Claims.Common
{
    public class UserSession
    {
        public string SessionID
        {
            get;
            set;
        }//property SessionID

        public string SessionRowID
        {
            get;
            set;
        } // property SessionRowID


        public string LoginName
        {
            get;
            set;
        } // property LoginName

        public string Data
        {
            get;
            set;
        } // property Data

        /// <summary>
        /// Used to get/set the UserData.
        /// </summary>
        public int UserData1
        {
            get;
            set;
        }

        public Dictionary<string, UserSessionBinaryItem> BinaryItems
        {
            get;
            set;
        }


        /// <summary>
        /// Used to get/set the time when the Session was last changed.
        /// </summary>
        public string LastChanged
        {
            get;
            set;
        }

        public string DsnId
        {
            get;
            set;
        }

        public string ProtectedToken
        {
            get;
            set;
        }
    } // class
}
