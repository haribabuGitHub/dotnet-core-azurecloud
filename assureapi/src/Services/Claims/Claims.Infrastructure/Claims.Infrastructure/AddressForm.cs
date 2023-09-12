using Claims.Cache;
using Claims.Common;
using Claims.DataModel;
using Claims.ExceptionTypes;

namespace Claims.Infrastructure
{
    public class AddressForm : DataEntryFormBase
    {
        const string CLASS_NAME = "Address";
        private Address Address { get { return Data as Address; } }
        const string FILTER_KEY_NAME = "AddressId";
        private readonly string connectionstring;


        public override void InitNew()
        {
            base.InitNew();
            int eventId = base.GetSysExDataNodeInt(FILTER_KEY_NAME);
            string sFilter = $"{Data.PropertyNameToField(FILTER_KEY_NAME)}={eventId}";
            int iAddressId = base.GetSysExDataNodeInt("PiEid");
            sFilter += " AND ADDRESS_ID=" + iAddressId;
            (Data as INavigation).Filter = sFilter;
            this.Address.AddressId = iAddressId;
        }

        public AddressForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.ClassName = CLASS_NAME;
            connectionstring = fda.ConnectionString;
        }

        public override void AfterSave()
        {
            base.ResetSysExData("dupeoverride", string.Empty);
            base.ResetSysExData("HdnIsDupAddr", string.Empty);
            base.ResetSysExData("HdnDupAddrId", string.Empty);
        }

        public override void OnUpdateForm()
        {
            base.OnUpdateForm();
            base.AddKillNode("AddressLookup");

            if (string.IsNullOrEmpty(base.GetSysExDataNodeText("dupeoverride")))
            {
                base.ResetSysExData("dupeoverride", "");
            }
            if (string.IsNullOrEmpty(base.GetSysExDataNodeText("HdnIsDupAddr")))
            {
                base.ResetSysExData("HdnIsDupAddr", "");
            }
            if (string.IsNullOrEmpty(base.GetSysExDataNodeText("HdnDupAddrId")))
            {
                base.ResetSysExData("HdnDupAddrId", "");
            }
            if (!Address.Context.RMUser.IsAllowedEx(FormBase.RMO_LOOKUP, FormBase.RMO_ADDRESS_MAINTENANCE_SEARCH))
            {
                base.AddKillNode("lookupux");
            }
        }

        public override void OnUpdateObject()
        {
            base.OnUpdateObject();
            Address.SearchString = SearchStringForAddress(Address);
            int iAddressID = Address.AddressId;
            Address.AddressId = CommonFunctions.CheckAddressDuplication(Address.SearchString, this.connectionstring);
            if ((iAddressID != 0 && iAddressID == Address.AddressId) || (Address.AddressId == 0))
            {
                Address.AddressId = iAddressID;
            }
            else
            {
                throw new RMAppException(Globalization.GetString("AddressAlreadyExists", base.ClientId));
            }
        }

        /// <summary>
        /// This used to Create SearchString 
        /// </summary>
        /// <param name="address">Address object</param>
        /// <param name="cache"></param>
        /// <returns></returns>
        public string SearchStringForAddress(Address address)
        {
            string searchstring = string.Empty;
            string statecode = string.Empty;
            string statedesc = string.Empty;

            if (address != null)
            {
                Cache.GetStateInfo(address.State, ref statecode, ref statedesc);
                searchstring = address.Addr1 + address.Addr2 + address.Addr3 + address.Addr4;
                searchstring += address.City + statedesc + Cache.GetCodeDesc(address.Country) + address.ZipCode.ToString() + address.AddressSeqNum.ToString(); //Remove "County"

                searchstring = searchstring.Replace(" ", string.Empty).ToLower();
            }

            return searchstring;
        }
    }
}