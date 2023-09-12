using Claims.DataModel;
using System;

namespace Claims.Infrastructure
{
    public class EventXDatedTextForm : DataEntryFormBase
    {
        /// <summary>
        /// The clas s_ name
        /// </summary>
        const string CLASS_NAME = "EventXDatedText";

        /// <summary>
        /// Gets the object dated text.
        /// </summary>
        /// <value>
        /// The object dated text.
        /// </value>
        private EventXDatedText DatedText
        {
            get
            {
                return Data as EventXDatedText;
            }
        }

        /// <summary>
        /// Initializes the new.
        /// </summary>
        public override void InitNew()
        {
            base.InitNew();
            DatedText.EventId = base.GetSysExDataNodeInt("EventId");
            if (DatedText.EventId > 0)
            {
                (Data as INavigation).Filter = "EVENT_ID=" + DatedText.EventId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EventDatedTextForm"/> class.
        /// </summary>
        /// <param name="fda">The fda.</param>
        public EventXDatedTextForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.ClassName = CLASS_NAME;
        }

        /// <summary>
        /// Called when [update form].
        /// </summary>
        public override void OnUpdateForm()
        {
            base.OnUpdateForm();
            string sCaption = string.Empty;
            string sEventNumber = base.GetSysExDataNodeText("EventNumber");
            if (!string.IsNullOrEmpty(sEventNumber))
            {
                sCaption = $"  ({sEventNumber})";
            }

            base.ResetSysExData("EventId", DatedText.EventId);

            if (DatedText.IsNew)
            {
                DatedText.TimeEntered = DateTime.Now.TimeOfDay.ToString();
                DatedText.DateEntered = OverRideDate.Date.ToShortDateString();
                DatedText.EnteredByUser = !string.IsNullOrEmpty(DatedText.Context.RMUser.objUser.LastName) ? DatedText.Context.RMUser.objUser.FirstName + ", " + DatedText.Context.RMUser.objUser.LastName : DatedText.Context.RMUser.objUser.FirstName;
            }

            base.ResetSysExData("SubTitle", sCaption);
            if (DatedText.Context.InternalSettings.SysSettings.UseAcrosoftInterface || DatedText.Context.InternalSettings.SysSettings.UseXybionDocumentInterface)
            {
                string sEventnumber = DatedText.Context.DbConnLookup.ExecuteString("SELECT EVENT_NUMBER FROM EVENT WHERE EVENT_ID=" + DatedText.EventId);
                base.ResetSysExData("EventNumber", sEventnumber);
            }

            base.ModifyControlProperties("datedtext", "readonly", "false");
        }
    }
}