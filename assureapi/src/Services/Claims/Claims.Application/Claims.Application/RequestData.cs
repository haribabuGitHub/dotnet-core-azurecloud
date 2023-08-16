using Claims.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Claims.Application
{
    public class RequestData
    {
        /// <summary>
        /// The system ex data
        /// </summary>
        private dynamic sysExData = default(dynamic);

        /// <summary>
        /// The system ex data IC
        /// </summary>
        private dynamic sysExDataIC = default(dynamic);

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestData"/> class.
        /// </summary>
        /// <param name="isFromUX">if set to <c>true</c> [is from ux].</param>
        public RequestData(bool isFromUX, int clientId)
        {
            IsFromUX = isFromUX;
            ClientId = clientId;
            this.Errors = new List<ApiMessage>();
        }

        /// <summary>
        /// Gets or sets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        [JsonIgnore]
        public int ClientId { get; set; }

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <value>
        /// The function.
        /// </value>
        [JsonIgnore]
        public string Function { get; set; } = "FormDataAdaptor.Navigate";

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from user experience interface.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is from user experience interface; otherwise, <c>false</c>.
        /// </value>
        [JsonIgnore]
        public bool IsFromUX { get; private set; }

        /// <summary>
        /// Gets or sets the child nodes to be killed.
        /// </summary>
        /// <value>
        /// The child nodes to be killed.
        /// </value>
        [JsonIgnore]
        public List<string> KillChildNodes { get; set; }

        /// <summary>
        /// Gets or sets the modified controls list.
        /// </summary>
        /// <value>
        /// The modified controls list.
        /// </value>
        [JsonIgnore]
        public List<Dictionary<string, string>> ModifiedControlsList { get; set; }

        /// <summary>
        /// Gets or sets the modified controls list.
        /// </summary>
        /// <value>
        /// The modified controls list.
        /// </value>
        [JsonIgnore]
        public Dictionary<string, List<ModifycontrolProperty>> ModifyControlProperties { get; set; }

        /// <summary>
        /// Gets or sets the request host.
        /// </summary>
        /// <value>
        /// The request host.
        /// </value>
        [JsonIgnore]
        public string RequestHost { get; set; }

        /// <summary>
        /// Gets or sets the required for navigation.
        /// </summary>
        /// <value>
        /// The required for navigation.
        /// </value>
        [JsonIgnore]
        public List<string> RequiredForNavigation { get; set; }

        /// <summary>
        /// Gets or sets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        [JsonIgnore]
        public string SessionId { get; set; }

        /// <summary>
        /// Gets or sets the name of the system class.
        /// </summary>
        /// <value>
        /// The name of the system class.
        /// </value>
        [JsonIgnore]
        public string SysClassName { get; set; }

        /// <summary>
        /// Gets or sets the system command.
        /// </summary>
        /// <value>
        /// The system command.
        /// </value>
        [JsonIgnore]
        public int SysCmd { get; set; }

        /// <summary>
        /// Gets or sets the system command confirm save.
        /// </summary>
        /// <value>
        /// The system command confirm save.
        /// </value>
        [JsonIgnore]
        public string SysCmdConfirmSave { get; set; }

        /// <summary>
        /// Gets or sets the system command queue.
        /// </summary>
        /// <value>
        /// The system command queue.
        /// </value>
        [JsonIgnore]
        public string SysCmdQueue { get; set; }

        /// <summary>
        /// Gets or sets the system command text.
        /// </summary>
        /// <value>
        /// The system command text.
        /// </value>
        [JsonIgnore]
        public string SysCmdText { get; set; }

        /// <summary>
        /// Gets or sets the system display nodes.
        /// </summary>
        /// <value>
        /// The system display nodes.
        /// </value>
        [JsonIgnore]
        public string SysDisplayNodes { get; set; }

        /// <summary>
        /// Gets or sets the system ex.
        /// </summary>
        /// <value>
        /// The system ex.
        /// </value>
        [JsonIgnore]
        public dynamic SysEx { get; set; }

        /// <summary>
        /// Gets or sets the system ex data.
        /// </summary>
        /// <value>
        /// The system ex data.
        /// </value>
        [JsonIgnore]
        public BetterExpando SysExData
        {
            get
            {
                if (object.ReferenceEquals(sysExData, null))
                {
                    sysExData = new BetterExpando();
                }
                return sysExData;
            }
            set => sysExData = value;
        }

        /// <summary>
        /// Gets or sets the system ex data ic.
        /// </summary>
        /// <value>
        /// The system ex data.
        /// </value>
        [JsonIgnore]
        public BetterExpando SysExDataIC
        {
            get
            {
                if (object.ReferenceEquals(sysExDataIC, null))
                {
                    sysExDataIC = new BetterExpando();
                }
                return sysExDataIC;
            }
            set => sysExDataIC = value;
        }

        /// <summary>
        /// Gets or sets the system filter.
        /// </summary>
        /// <value>
        /// The system filter.
        /// </value>
        [JsonIgnore]
        public string SysFilter { get; set; }

        /// <summary>
        /// Gets or sets the system focus fields.
        /// </summary>
        /// <value>
        /// The system focus fields.
        /// </value>
        [JsonIgnore]
        public string SysFocusFields { get; set; }

        /// <summary>
        /// Gets or sets the system form identifier.
        /// </summary>
        /// <value>
        /// The system form identifier.
        /// </value>
        [JsonIgnore]
        public int SysFormId { get; set; }

        /// <summary>
        /// Gets or sets the name of the system form.
        /// </summary>
        /// <value>
        /// The name of the system form.
        /// </value>
        [JsonIgnore]
        public string SysFormName { get; set; }

        /// <summary>
        /// Gets or sets the system form p form.
        /// </summary>
        /// <value>
        /// The system form p form.
        /// </value>
        [JsonIgnore]
        public string SysFormPForm { get; set; }

        /// <summary>
        /// Gets or sets the system form p identifier.
        /// </summary>
        /// <value>
        /// The system form p identifier.
        /// </value>
        [JsonIgnore]
        public string SysFormPId { get; set; }

        /// <summary>
        /// Gets or sets the name of the system form p identifier.
        /// </summary>
        /// <value>
        /// The name of the system form p identifier.
        /// </value>
        [JsonIgnore]
        public string SysFormPIdName { get; set; }

        /// <summary>
        /// Gets or sets the system invisible.
        /// </summary>
        /// <value>
        /// The system invisible.
        /// </value>
        [JsonIgnore]
        public string SysInvisible { get; set; }

        /// <summary>
        /// Gets or sets the system killed nodes.
        /// </summary>
        /// <value>
        /// The system killed nodes.
        /// </value>
        [JsonIgnore]
        public string SysKilledNodes { get; set; }

        /// <summary>
        /// Gets or sets the system kill field mark node.
        /// </summary>
        /// <value>
        /// The system kill field mark node.
        /// </value>
        [JsonIgnore]
        public string SysKillFieldMarkNode { get; set; }

        /// <summary>
        /// Gets or sets the system lookup attach node path.
        /// </summary>
        /// <value>
        /// The system lookup attach node path.
        /// </value>
        [JsonIgnore]
        public string SysLookupAttachNodePath { get; set; }

        /// <summary>
        /// Gets or sets the system read only Lookup Button nodes.
        /// </summary>
        /// <value>
        /// The system read only Lookup Button nodes.
        /// </value>
        [JsonIgnore]
        public List<string> SysLookUpButtonReadOnlyNodes { get; set; }

        /// <summary>
        /// Gets or sets the system lookup class.
        /// </summary>
        /// <value>
        /// The system lookup class.
        /// </value>
        [JsonIgnore]
        public string SysLookupClass { get; set; }

        /// <summary>
        /// Gets or sets the system read only Lookup Input Field nodes.
        /// </summary>
        /// <value>
        /// The system read only Lookup Input Field nodes.
        /// </value>
        [JsonIgnore]
        public List<string> SysLookUpInputFieldReadOnlyNodes { get; set; }

        /// <summary>
        /// Gets or sets the system lookup record identifier.
        /// </summary>
        /// <value>
        /// The system lookup record identifier.
        /// </value>
        [JsonIgnore]
        public string SysLookupRecordId { get; set; }

        /// <summary>
        /// Gets or sets the system lookup result configuration.
        /// </summary>
        /// <value>
        /// The system lookup result configuration.
        /// </value>
        [JsonIgnore]
        public string SysLookupResultConfig { get; set; }

        /// <summary>
        /// Gets or sets the system not req new.
        /// </summary>
        /// <value>
        /// The system not req new.
        /// </value>
        [JsonIgnore]
        public string SysNotReqNew { get; set; }

        /// <summary>
        /// Gets or sets the system optimistic lockfields.
        /// </summary>
        /// <value>
        /// The system optimistic lockfields.
        /// </value>
        [JsonIgnore]
        public List<string> SysOptimisticLockfields { get; set; }

        /// <summary>
        /// Gets or sets the system p sid.
        /// </summary>
        /// <value>
        /// The system p sid.
        /// </value>
        [JsonIgnore]
        public string SysPSid { get; set; }

        /// <summary>
        /// Gets or sets the system read only field mark node.
        /// </summary>
        /// <value>
        /// The system read only field mark node.
        /// </value>
        [JsonIgnore]
        public List<string> SysReadOnlyFieldMarkNode { get; set; }

        /// <summary>
        /// Gets or sets the system read only nodes.
        /// </summary>
        /// <value>
        /// The system read only nodes.
        /// </value>
        [JsonIgnore]
        public List<string> SysReadOnlyNodes { get; set; }

        /// <summary>
        /// Gets or sets the system read write nodes.
        /// </summary>
        /// <value>
        /// The system read write nodes.
        /// </value>
        [JsonIgnore]
        public List<string> SysReadWriteNodes { get; set; }

        /// <summary>
        /// Gets or sets the system required.
        /// </summary>
        /// <value>
        /// The system required.
        /// </value>
        [JsonIgnore]
        public string SysRequired { get; set; }

        /// <summary>
        /// Gets or sets the system selected tab.
        /// </summary>
        /// <value>
        /// The system selected tab.
        /// </value>
        [JsonIgnore]
        public string SysSelectedTab { get; set; }

        /// <summary>
        /// Gets or sets the system serialization configuration.
        /// </summary>
        /// <value>
        /// The system serialization configuration.
        /// </value>
        [JsonIgnore]
        public List<string> SysSerializationConfig { get; set; }

        /// <summary>
        /// Gets or sets the system sid.
        /// </summary>
        /// <value>
        /// The system sid.
        /// </value>
        [JsonIgnore]
        public int SysSid { get; set; }

        /// <summary>
        /// Gets or sets the system skip bind to control.
        /// </summary>
        /// <value>
        /// The system skip bind to control.
        /// </value>
        [JsonIgnore]
        public string SysSkipBindToControl { get; set; }

        /// <summary>
        /// Gets or sets the system supplemental.
        /// </summary>
        /// <value>
        /// The system supplemental.
        /// </value>
        [JsonIgnore]
        public string SysSupplemental { get; set; }

        /// <summary>
        /// Gets or sets the system view.
        /// </summary>
        /// <value>
        /// The system view.
        /// </value>
        [JsonIgnore]
        public string SysView { get; set; }

        /// <summary>
        /// Gets or sets the system view section.
        /// </summary>
        /// <value>
        /// The system view section.
        /// </value>
        [JsonIgnore]
        public string SysViewSection { get; set; }

        /// <summary>
        /// Gets or sets the type of the system view.
        /// </summary>
        /// <value>
        /// The type of the system view.
        /// </value>
        [JsonIgnore]
        public string SysViewType { get; set; }

        /// <summary>
        /// Gets or sets the update system required.
        /// </summary>
        /// <value>
        /// The update system required.
        /// </value>
        [JsonIgnore]
        public List<string> UpdateSysRequired { get; set; }

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The view.
        /// </value>
        public dynamic View { get; set; }

        /// <summary>
        /// Gets or sets the view model.
        /// </summary>
        /// <value>
        /// The view model.
        /// </value>
        public ViewModel ViewModel { get; set; }

        /// <summary>
        /// Gets or sets the errors.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        public List<ApiMessage> Errors { get; set; }
    }
}