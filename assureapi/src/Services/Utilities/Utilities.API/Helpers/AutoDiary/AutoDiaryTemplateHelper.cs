// <copyright file="AutoDiaryTemplateHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.AutoDiary
{
    using System.Linq;
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Application.Models.AutoDiary;

    /// <summary>
    /// AutoDiaryTemplateHelper.
    /// </summary>
    public static class AutoDiaryTemplateHelper
    {
        /// <summary>
        /// Get AutoDiaryFilterTemplate.
        /// </summary>
        /// <returns>Get autodiary template.</returns>
        internal static string GetAutoDiaryFilterTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                    <DiaryWizard name='WPAAutoDiarySetup'>
                      <DefId />
                      <DiaryTemplate selectedid='' selectedname=''></DiaryTemplate>
                      <DiaryName></DiaryName>
                      <DiaryDate></DiaryDate>
                      <NoOfDays></NoOfDays>
                      <PriorityLevel selectedid=''></PriorityLevel>
                      <Recurringflag></Recurringflag>
                      <DefIndex></DefIndex>
                      <Filters>
                        <AvlFilters></AvlFilters>
                        <SelectedFilters></SelectedFilters>
                      </Filters>
                      <SendDiariesTo>
                        <UserCreated>0</UserCreated>
                        <UserModified>0</UserModified>
                        <AdjAssig>0</AdjAssig>
                        <AdjAssigSupervisor>0</AdjAssigSupervisor>
                        <EventSuppUser>0</EventSuppUser>
                        <SuppField selectedid='' selectedname=''></SuppField>
                        <OtherUsers></OtherUsers>
                        <OtherGroups></OtherGroups>
                        <SendUsers></SendUsers>
                        <SendUsersIdList></SendUsersIdList>
                        <SendUsersNameList></SendUsersNameList>
                        <SendGroups></SendGroups>
                        <SendGroupsIdList></SendGroupsIdList>
                        <SendGroupsNameList></SendGroupsNameList>
                        <GroupsNotified></GroupsNotified>
                        <GroupsNotifiedIdList></GroupsNotifiedIdList>
                        <GroupsNotifiedNameList></GroupsNotifiedNameList>
                        <GroupsRouted></GroupsRouted>
                        <GroupsRoutedIdList></GroupsRoutedIdList>
                        <GroupsRoutedNameList></GroupsRoutedNameList>
                        <Flag></Flag>
                      </SendDiariesTo>
                      <Escalate_Highestlevel></Escalate_Highestlevel>
                      <Security_Mgmt_Relationship></Security_Mgmt_Relationship>
                      <UsersNotified>
                        <UsersNotifiedLevelList></UsersNotifiedLevelList>
                        <UsersNotifiedIdList></UsersNotifiedIdList>
                        <UsersNotifiedNameList></UsersNotifiedNameList>
                      </UsersNotified>
                      <NotificationDays></NotificationDays>
                      <UsersRouted>
                        <UsersRoutedLevels></UsersRoutedLevels>
                        <UsersRoutedIdList></UsersRoutedIdList>
                        <UsersRoutedNameList></UsersRoutedNameList>
                        <ReRoutedDays></ReRoutedDays>
                      </UsersRouted>
                      <EstTime></EstTime>
                      <MinsHrs></MinsHrs>
                      <TimeAssoFlag></TimeAssoFlag>                      
                      <ExportToEmailFlag></ExportToEmailFlag>   
                      <WorkActivity>
                        <WorkActivityLevelList></WorkActivityLevelList>
                        <WorkActivityIdList></WorkActivityIdList>
                        <WorkActivityNameList></WorkActivityNameList>
                      </WorkActivity>
                      <Instruction></Instruction>
                    </DiaryWizard>
                    ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// Get AddEditAutoDiaryFilterTemplate.
        /// </summary>
        /// <returns>Get autodiary Filters.</returns>
        internal static string GetAddEditAutoDiaryFilterTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                <WPAAutoDiaryFilterSetup>
                  <AvlBodyParts></AvlBodyParts>
                  <SelBodyParts></SelBodyParts>
                  <templateid>0</templateid>
                  <id>0</id>
                  <filtername></filtername>
                  <SQLFill></SQLFill>
                  <FilterType>0</FilterType>
                  <DefValue></DefValue>
                  <data></data>
                  <mode></mode>
                  <Database></Database>
                </WPAAutoDiaryFilterSetup>
            ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// Get AutodiaryWorkActivities Template.
        /// </summary>
        /// <returns>Get autodiary workactivities template.</returns>
        internal static string GetAutodiaryWorkActivitiesTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                <AutoDiaryWorkActivites>
                  <DiaryId></DiaryId >
                  <AvailableActivities></AvailableActivities>
                  <SelectedActivities ></SelectedActivities>
                  <WebserviceData></WebserviceData>
                </AutoDiaryWorkActivites>
            ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// InputDocForSupplementalField.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">view Type.</param>
        /// <returns>Input XML</returns>
        internal static XmlDocument InputDocForAutoDiary(int pageSize, int start, string viewType)
        {
            XElement templateObject = XElement.Parse($@"
            <WPAAutoDiariesList>
                        <listhead>
                            <AutoName>Auto Name</AutoName>  
                            <PageSize>{pageSize}</PageSize>
                            <PageNo>{start}</PageNo>
                            <ViewType>{viewType}</ViewType>
                        </listhead>
                    </WPAAutoDiariesList>
            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// FillFilterData.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="level">The level Input.</param>
        internal static void FillFilterData(ref XmlDocument autoDiaryDoc, Level level)
        {
            FillDiaryFilterData(autoDiaryDoc, level);
        }

        /// <summary>
        /// Step 2.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        internal static void FillStepsData(ref XmlDocument autoDiaryDoc, AutoDiaryInput autoDiaryInput)
        {
            // step 1
            FillStep1(autoDiaryDoc, autoDiaryInput, out _);

            // step 2
            FillStep2(autoDiaryDoc, autoDiaryInput);

            // step3
            FillStep3(autoDiaryDoc, autoDiaryInput);

            // step4
            FillStep4(autoDiaryDoc, autoDiaryInput, out _);
        }

        /// <summary>
        /// Fill Step 4.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep4(XmlDocument autoDiaryDoc, AutoDiaryInput autoDiaryInput, out XmlNode diaryWizardNode)
        {
            diaryWizardNode = autoDiaryDoc.SelectSingleNode("DiaryWizard");
            if (diaryWizardNode != null)
            {
                // step 4
                Fill4Step(autoDiaryInput, diaryWizardNode);

                // step5
                FillStep5(autoDiaryInput, diaryWizardNode);

                // step 6
                FillStep6(autoDiaryInput, diaryWizardNode);
            }
        }

        /// <summary>
        /// Fill Step.
        /// </summary>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void Fill4Step(AutoDiaryInput autoDiaryInput, XmlNode diaryWizardNode)
        {
            SetInnerText(diaryWizardNode, "Escalate_Highestlevel", autoDiaryInput.EscalationLevel.ToString());

            SetInnerText(diaryWizardNode, "Security_Mgmt_Relationship", autoDiaryInput.NotifyUser == 1 ? "1" : "0");

            autoDiaryInput.UsersNotifiedIdList = string.Join(",", autoDiaryInput.SelectedUser.Where(s => s.Type.ToLower() == "user").Select(p => p.Id));
            autoDiaryInput.UsersNotifiedNameList = string.Join("###", autoDiaryInput.SelectedUser.Where(s => s.Type.ToLower() == "user").Select(p => p.Name));

            SetInnerText(diaryWizardNode, "UsersNotified/UsersNotifiedIdList", autoDiaryInput.UsersNotifiedIdList);

            SetInnerText(diaryWizardNode, "UsersNotified/UsersNotifiedNameList", autoDiaryInput.UsersNotifiedNameList);

            autoDiaryInput.UsersRoutedIdList = string.Join(",", autoDiaryInput.RerouteUser.Where(s => s.Type.ToLower() == "user").Select(p => p.Id));
            autoDiaryInput.UsersRoutedNameList = string.Join("###", autoDiaryInput.RerouteUser.Where(s => s.Type.ToLower() == "user").Select(p => p.Name));

            SetInnerText(diaryWizardNode, "UsersRouted/UsersRoutedIdList", autoDiaryInput.UsersRoutedIdList);

            SetInnerText(diaryWizardNode, "UsersRouted/UsersRoutedNameList", autoDiaryInput.UsersRoutedNameList);

            SetInnerText(diaryWizardNode, "UsersRouted/ReRoutedDays", autoDiaryInput.RerouteDays.ToString());

            SetInnerText(diaryWizardNode, "NotificationDays", autoDiaryInput.NotificationDays.ToString());
        }

        /// <summary>
        /// Fill Step 5.
        /// </summary>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep5(AutoDiaryInput autoDiaryInput, XmlNode diaryWizardNode)
        {
            SetInnerText(diaryWizardNode, "EstTime", autoDiaryInput.TotalTasktime.ToString());

            SetInnerText(diaryWizardNode, "MinsHrs", autoDiaryInput.SelectedInterval.ToString());

            SetInnerText(diaryWizardNode, "TimeAssoFlag", autoDiaryInput.BillableDiaryTime.ToString());

            SetInnerText(diaryWizardNode, "ExportToEmailFlag", autoDiaryInput.EmailDiary.ToString());
        }

        /// <summary>
        /// Fill Step 6.
        /// </summary>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep6(AutoDiaryInput autoDiaryInput, XmlNode diaryWizardNode)
        {
            autoDiaryInput.WorkActivityIdList = string.Join("|", autoDiaryInput.WorkActivityList.Select(p => p.Id));
            autoDiaryInput.WorkActivityNameList = string.Join("|", autoDiaryInput.WorkActivityList.Select(p => p.Text));

            SetInnerText(diaryWizardNode, "WorkActivity/WorkActivityIdList", autoDiaryInput.WorkActivityIdList);

            SetInnerText(diaryWizardNode, "WorkActivity/WorkActivityNameList", autoDiaryInput.WorkActivityNameList);

            SetInnerText(diaryWizardNode, "Instruction", autoDiaryInput.AutoDiaryInstruction);
        }

        /// <summary>
        /// Fill Step 3.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="level">The level Input.</param>
        private static void FillDiaryFilterData(XmlDocument autoDiaryDoc, Level level)
        {
            XmlNode filterDiariesNode = autoDiaryDoc.SelectSingleNode("WPAAutoDiaryFilterSetup");
            if (filterDiariesNode != null)
            {
                SetInnerText(filterDiariesNode, "templateid", level.Templateid.ToString());

                SetInnerText(filterDiariesNode, "id", level.Id.ToString());

                SetInnerText(filterDiariesNode, "filtername", level.Name);

                SetInnerText(filterDiariesNode, "recurrflag", level.recurrflag);

                SetInnerText(filterDiariesNode, "SQLFill", level.SQLFill);

                SetInnerText(filterDiariesNode, "FilterType", level.FilterType.ToString());

                SetInnerText(filterDiariesNode, "DefValue", level.DefValue);

                SetInnerText(filterDiariesNode, "data", level.Data);

                SetInnerText(filterDiariesNode, "mode", level.Mode);

                SetInnerText(filterDiariesNode, "Database", level.Database);
            }
        }

        /// <summary>
        /// Fill Step 3.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        private static void FillStep3(XmlDocument autoDiaryDoc, AutoDiaryInput autoDiaryInput)
        {
            XmlNode sendDiariesToNode = autoDiaryDoc.SelectSingleNode("DiaryWizard/SendDiariesTo");
            if (sendDiariesToNode != null)
            {
                SetInnerText(sendDiariesToNode, "UserCreated", autoDiaryInput.SendDiaryFlag ? "1" : "0");

                SetInnerText(sendDiariesToNode, "UserModified", autoDiaryInput.SendlastDiaryFlag ? "1" : "0");

                SetInnerText(sendDiariesToNode, "AdjAssig", autoDiaryInput.SendAdjusterDiaryFlag ? "1" : "0");

                SetInnerText(sendDiariesToNode, "AdjAssigSupervisor", autoDiaryInput.SendSupervisorDiaryFlag ? "1" : "0");

                SetInnerText(sendDiariesToNode, "EventSuppUser", autoDiaryInput.EventSuppUser ? "1" : "0");

                if (autoDiaryInput.EventSuppUser)
                {
                    SetAttributes(sendDiariesToNode, "SuppField", "selectedname", autoDiaryInput.EventSuppplementalName);
                    SetAttributes(sendDiariesToNode, "SuppField", "selectedid", autoDiaryInput.SuppEventFields.ToString());
                }

                autoDiaryInput.SendUsersIdList = string.Join(",", autoDiaryInput.TmUsersList.Where(s => s.Type.ToLower() == "user").Select(o => o.Id));
                autoDiaryInput.SendUsersNameList = string.Join("###", autoDiaryInput.TmUsersList.Where(s => s.Type.ToLower() == "user").Select(p => p.Name));

                SetInnerText(sendDiariesToNode, "SendUsersIdList", autoDiaryInput.SendUsersIdList);

                SetInnerText(sendDiariesToNode, "SendUsersNameList", autoDiaryInput.SendUsersNameList);

                autoDiaryInput.SendGroupsIdList = string.Join(",", autoDiaryInput.TmUsersList.Where(s => s.Type.ToLower() == "group").Select(o => o.Id));
                autoDiaryInput.SendGroupsNameList = string.Join("###", autoDiaryInput.TmUsersList.Where(s => s.Type.ToLower() == "group").Select(p => p.Name));

                SetInnerText(sendDiariesToNode, "SendGroupsIdList", autoDiaryInput.SendGroupsIdList);

                SetInnerText(sendDiariesToNode, "SendGroupsNameList", autoDiaryInput.SendGroupsNameList);

                autoDiaryInput.GroupsNotifiedIdList = string.Join(",", autoDiaryInput.SelectedUser.Where(s => s.Type.ToLower() == "group").Select(o => o.Id));
                autoDiaryInput.GroupsNotifiedNameList = string.Join("###", autoDiaryInput.SelectedUser.Where(s => s.Type.ToLower() == "group").Select(p => p.Name));

                SetInnerText(sendDiariesToNode, "GroupsNotifiedIdList", autoDiaryInput.GroupsNotifiedIdList);

                SetInnerText(sendDiariesToNode, "GroupsNotifiedNameList", autoDiaryInput.GroupsNotifiedNameList);

                autoDiaryInput.GroupsRoutedIdList = string.Join(",", autoDiaryInput.RerouteUser.Where(s => s.Type.ToLower() == "group").Select(o => o.Id));
                autoDiaryInput.GroupsRoutedNameList = string.Join("###", autoDiaryInput.RerouteUser.Where(s => s.Type.ToLower() == "group").Select(p => p.Name));

                SetInnerText(sendDiariesToNode, "GroupsRoutedIdList", autoDiaryInput.GroupsRoutedIdList);

                SetInnerText(sendDiariesToNode, "GroupsRoutedNameList", autoDiaryInput.GroupsRoutedNameList);

                SetInnerText(sendDiariesToNode, "Flag", autoDiaryInput.FlagValue.ToString());
            }
        }

        /// <summary>
        /// Fill Step 2.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        private static void FillStep2(XmlDocument autoDiaryDoc, AutoDiaryInput autoDiaryInput)
        {
            XmlElement objSelFltrs = (XmlElement)autoDiaryDoc.SelectSingleNode("//Filters/SelectedFilters");
            for (int iCtr = 0; iCtr <= autoDiaryInput.SelectedFiltersList.Count - 1; iCtr++)
            {
                XmlElement objNewElm = autoDiaryDoc.CreateElement("level");
                objNewElm.SetAttribute("id", autoDiaryInput.SelectedFiltersList[iCtr].Id.ToString());
                objNewElm.SetAttribute("templateid", autoDiaryInput.SelectedFiltersList[iCtr].Templateid.ToString());
                objNewElm.SetAttribute("name", autoDiaryInput.SelectedFiltersList[iCtr].Name.ToString());
                objNewElm.SetAttribute("recuurflag", autoDiaryInput.SelectedFiltersList[iCtr].recurrflag != null ? autoDiaryInput.SelectedFiltersList[iCtr].recurrflag : string.Empty);
                objNewElm.SetAttribute("number", autoDiaryInput.SelectedFiltersList[iCtr].Data != null ? autoDiaryInput.SelectedFiltersList[iCtr].Data.ToString() : string.Empty);
                objNewElm.SetAttribute("data", autoDiaryInput.SelectedFiltersList[iCtr].Data != null ? autoDiaryInput.SelectedFiltersList[iCtr].Data.ToString() : string.Empty);
                objNewElm.SetAttribute("SQLFill", autoDiaryInput.SelectedFiltersList[iCtr].SQLFill.ToString());
                objNewElm.SetAttribute("FilterType", autoDiaryInput.SelectedFiltersList[iCtr].FilterType.ToString());
                objNewElm.SetAttribute("DefValue", autoDiaryInput.SelectedFiltersList[iCtr].DefValue.ToString());
                objNewElm.SetAttribute("Database", autoDiaryInput.SelectedFiltersList[iCtr].Database.ToString());

                objSelFltrs.AppendChild(objNewElm);
            }
        }

        /// <summary>
        /// Fill Step 1.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep1(XmlDocument autoDiaryDoc, AutoDiaryInput autoDiaryInput, out XmlNode diaryWizardNode)
        {
            diaryWizardNode = autoDiaryDoc.SelectSingleNode("DiaryWizard");

            // step1
            if (diaryWizardNode != null)
            {
                SetInnerText(diaryWizardNode, "DefId", autoDiaryInput.DefinationId.ToString());

                SetAttributes(diaryWizardNode, "DiaryTemplate", "selectedname", autoDiaryInput.DiaryTemplateName);
                SetAttributes(diaryWizardNode, "DiaryTemplate", "selectedid", autoDiaryInput.DiaryTemplate.ToString());

                SetInnerText(diaryWizardNode, "DiaryName", autoDiaryInput.AutoDiaryName);

                SetInnerText(diaryWizardNode, "DiaryDate", autoDiaryInput.DiaryDate);

                SetInnerText(diaryWizardNode, "NoOfDays", autoDiaryInput.DueDays.ToString());

                SetAttributes(diaryWizardNode, "PriorityLevel", "selectedid", autoDiaryInput.PriorityLevel.ToString());

                SetInnerText(diaryWizardNode, "Recurringflag", autoDiaryInput.RecurringDiary.ToString());

                SetInnerText(diaryWizardNode, "DefIndex", autoDiaryInput.DefinationIndex.ToString());
            }
        }

        /// <summary>
        /// Set Inner Text.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <param name="path">The Path.</param>
        /// <param name="value">The Value.</param>
        private static void SetInnerText(XmlNode node, string path, string value)
        {
            XmlElement objXmlSourceElement = (XmlElement)node.SelectSingleNode(path);
            if (objXmlSourceElement is object)
            {
                objXmlSourceElement.InnerText = value;
            }
        }

        /// <summary>
        /// Set Attributes.
        /// </summary>
        /// <param name="node">The Node.</param>
        /// <param name="path">The Path.</param>
        /// <param name="attributeName">The Attribute Names.</param>
        /// <param name="value">The Value.</param>
        private static void SetAttributes(XmlNode node, string path, string attributeName, string value)
        {
            XmlElement objXmlSourceElement = (XmlElement)node.SelectSingleNode(path);
            if (objXmlSourceElement is object)
            {
                objXmlSourceElement.Attributes[attributeName].Value = value;
            }
        }
    }
}