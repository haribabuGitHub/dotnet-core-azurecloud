using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Common
{
    public class UserSessionBinaryItem
    {
        public string SessionRowID
        {
            get;
            set;
        } // property SessionRowID

        public string SessionBinaryID
        {
            get;
            set;
        } // property SessionBinaryID

        public string BinaryName
        {
            get;
            set;
        } // property BinaryName

        public byte[] BinaryValue
        {
            get;
            set;
        }//property BinaryValue

        public string LastChanged
        {
            get;
            set;
        } // property LastChanged

    }//class
}
