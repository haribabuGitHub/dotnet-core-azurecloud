// <copyright file="AutoDiaryTemplateHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.AutoDiary
{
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
                      <DefIndex></DefIndex>
                      <Filters>
                        <AvlFilters></AvlFilters>
                        <SelectedFilters></SelectedFilters>
                      </Filters>
                      <SendDiariesTo>
                        <UserCreated></UserCreated>
                        <UserModified></UserModified>
                        <AdjAssig></AdjAssig>
                        <AdjAssigSupervisor></AdjAssigSupervisor>
                        <EventSuppUser></EventSuppUser>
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
        /// <returns>Input for autodiary.</returns>
        internal static XmlDocument InputDocForAutoDiary()
        {
            XElement templateObject = XElement.Parse(@"
            <WPAAutoDiariesList>
                        <listhead>
                            <AutoName>Auto Name</AutoName>  
                            <RowId>Row Id</RowId>   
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
            XmlElement objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("Escalate_Highestlevel");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.EscalateHighestlevel.ToString());
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("Security_Mgmt_Relationship");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.SecurityRelationship ? "1" : "0");
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("UsersNotified/UsersNotifiedIdList");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.UsersNotifiedIdList);
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("UsersNotified/UsersNotifiedNameList");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.UsersNotifiedNameList);
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("UsersRouted/UsersRoutedIdList");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.UsersRoutedIdList);
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("UsersRouted/UsersRoutedNameList");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.UsersRoutedNameList);
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("UsersRouted/ReRoutedDays");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.ReRoutedDays.ToString());
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("NotificationDays");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.NotificationDays.ToString());
            }
        }

        /// <summary>
        /// Fill Step 5.
        /// </summary>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep5(AutoDiaryInput autoDiaryInput, XmlNode diaryWizardNode)
        {
            XmlElement objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("EstTime");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.EstimationTime.ToString());
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("MinsHrs");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.MinsHrs.ToString());
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("TimeAssoFlag");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.TimeAssoiated.ToString());
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("ExportToEmailFlag");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.ExportToEmail.ToString());
            }
        }

        /// <summary>
        /// Fill Step 6.
        /// </summary>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep6(AutoDiaryInput autoDiaryInput, XmlNode diaryWizardNode)
        {
            XmlElement objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("WorkActivity/WorkActivityIdList");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.WorkActivityIdList);
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("WorkActivity/WorkActivityNameList");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.WorkActivityNameList);
            }

            objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("Instruction");
            if (objXmlSourceElement != null)
            {
                SetInnerText(objXmlSourceElement, autoDiaryInput.Instruction);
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
            XmlElement objXmlSourceElement;
            if (sendDiariesToNode != null)
            {
                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("UserCreated");
                SetInnerText(objXmlSourceElement, autoDiaryInput.UserCreated ? "1" : "0");

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("UserModified");
                SetInnerText(objXmlSourceElement, autoDiaryInput.UserModified ? "1" : "0");

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("AdjAssig");
                SetInnerText(objXmlSourceElement, autoDiaryInput.AdjAssiged ? "1" : "0");

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("AdjAssigSupervisor");
                SetInnerText(objXmlSourceElement, autoDiaryInput.AdjAssigSupervisor ? "1" : "0");

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("SendUsersIdList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.SendUsersIdList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("SendUsersNameList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.SendUsersNameList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("SendGroupsIdList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.SendGroupsIdList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("SendGroupsNameList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.SendGroupsNameList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("GroupsNotifiedIdList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.GroupsNotifiedIdList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("GroupsNotifiedNameList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.GroupsNotifiedNameList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("GroupsRoutedIdList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.GroupsRoutedIdList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("GroupsRoutedNameList");
                SetInnerText(objXmlSourceElement, autoDiaryInput.GroupsRoutedNameList);

                objXmlSourceElement = (XmlElement)sendDiariesToNode.SelectSingleNode("Flag");
                SetInnerText(objXmlSourceElement, autoDiaryInput.FlagValue.ToString());
            }
        }

        /// <summary>
        /// Fill Step 2.
        /// </summary>
        /// <param name="autoDiaryDoc">The autoDiary Document.</param>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        private static void FillStep2(XmlDocument autoDiaryDoc, AutoDiaryInput autoDiaryInput)
        {
            XmlNode selectedFiltersNode = autoDiaryDoc.SelectSingleNode("DiaryWizard/Filters/SelectedFilters");
            XmlDocument hdnSelectedFiltersDoc = new XmlDocument();
            if (!string.IsNullOrEmpty(autoDiaryInput.SelectedFiltersNode))
            {
                hdnSelectedFiltersDoc.LoadXml(autoDiaryInput.SelectedFiltersNode);

                //// hdnSelectedFiltersDoc.LoadXml(AppHelper.HTMLCustomDecode(SelectedFiltersNode.Value));
                XmlNode hdnSelectedNode = hdnSelectedFiltersDoc.SelectSingleNode("SelectedFilters");

                selectedFiltersNode.InnerXml = hdnSelectedNode.InnerXml;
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
            XmlElement objXmlSourceElement;

            // step1
            if (diaryWizardNode != null)
            {
                objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("DefId");
                if (objXmlSourceElement != null)
                {
                    SetInnerText(objXmlSourceElement, autoDiaryInput.DefinationId.ToString());
                }

                objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("DiaryTemplate");
                if (objXmlSourceElement != null)
                {
                    SetAttributes(objXmlSourceElement, "selectedname", autoDiaryInput.DiaryTemplateName);
                    SetAttributes(objXmlSourceElement, "selectedid", autoDiaryInput.DiaryTemplateId.ToString());
                }

                objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("DiaryName");
                if (objXmlSourceElement != null)
                {
                    SetInnerText(objXmlSourceElement, autoDiaryInput.DiaryName);
                }

                objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("DiaryDate");
                if (objXmlSourceElement != null)
                {
                    SetInnerText(objXmlSourceElement, autoDiaryInput.DiaryDate);
                }

                objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("NoOfDays");
                if (objXmlSourceElement != null)
                {
                    SetInnerText(objXmlSourceElement, autoDiaryInput.NumberOfDays.ToString());
                }

                objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("PriorityLevel");
                if (objXmlSourceElement != null)
                {
                    SetAttributes(objXmlSourceElement, "selectedid", autoDiaryInput.PriorityLevel.ToString());
                }

                objXmlSourceElement = (XmlElement)diaryWizardNode.SelectSingleNode("DefIndex");
                if (objXmlSourceElement != null)
                {
                    SetInnerText(objXmlSourceElement, autoDiaryInput.DefinationIndex.ToString());
                }
            }
        }

        /// <summary>
        /// Set inner text.
        /// </summary>
        /// <param name="objXmlSourceElement">XmlSourceElement Object.</param>
        /// <param name="value">Value.</param>
        private static void SetInnerText(XmlElement objXmlSourceElement, string value)
        {
            objXmlSourceElement.InnerText = value;
        }

        /// <summary>
        /// Set Attributes.
        /// </summary>
        /// <param name="objXmlSourceElement">XmlSourceElement Object.</param>
        /// <param name="attributeName">attributeName.</param>
        /// <param name="value">Value.</param>
        private static void SetAttributes(XmlElement objXmlSourceElement, string attributeName, string value)
        {
            objXmlSourceElement.Attributes[attributeName].Value = value;
        }
    }
}