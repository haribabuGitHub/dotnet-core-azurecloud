using Claims.Cache;
using Claims.Common;
using Claims.DataModel;
using Claims.ExceptionTypes;

namespace Claims.Infrastructure
{
    public class AddressForm : DataEntryFormBase
    {
        const string CLASS_NAME = "Address";
        private Address Address { get { return objData as Address; } }
        private LocalCache objCache { get { return objData.Context.LocalCache; } }
        const string FILTER_KEY_NAME = "AddressId";
#pragma warning disable S1450 // Private fields only used as local variables in methods should become local variables
        private int m_iEventId = 0;
#pragma warning restore S1450 // Private fields only used as local variables in methods should become local variables
        private readonly string connectionstring;


        public override void InitNew()
        {
            base.InitNew();
            this.m_iEventId = base.GetSysExDataNodeInt(FILTER_KEY_NAME);
            string sFilter = objData.PropertyNameToField(FILTER_KEY_NAME) + "=" + this.m_iEventId.ToString();
            int iAddressId = base.GetSysExDataNodeInt("PiEid");
            sFilter += " AND ADDRESS_ID=" + iAddressId;
            (objData as INavigation).Filter = sFilter;
            this.Address.AddressId = iAddressId;
        }

        public AddressForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.m_ClassName = CLASS_NAME;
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
            Address.SearchString = SearchStringForAddress(Address, this.objCache);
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
#pragma warning disable CA1822 // Mark members as static
        public string SearchStringForAddress(Address address, LocalCache cache)
#pragma warning restore CA1822 // Mark members as static
        {
            string searchstring = string.Empty;
            string statecode = string.Empty;
            string statedesc = string.Empty;

            if (address != null)
            {
                cache.GetStateInfo(address.State, ref statecode, ref statedesc);
                searchstring = address.Addr1 + address.Addr2 + address.Addr3 + address.Addr4;
                searchstring += address.City + statedesc + cache.GetCodeDesc(address.Country) + address.ZipCode.ToString() + address.AddressSeqNum.ToString(); //Remove "County"

                searchstring = searchstring.Replace(" ", string.Empty).ToLower();
            }

            return searchstring;
        }
    }
}