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
            SetInnerText(diaryWizardNode, "Escalate_Highestlevel", autoDiaryInput.EscalateHighestlevel.ToString());

            SetInnerText(diaryWizardNode, "Security_Mgmt_Relationship", autoDiaryInput.SecurityRelationship ? "1" : "0");

            SetInnerText(diaryWizardNode, "UsersNotified/UsersNotifiedIdList", autoDiaryInput.UsersNotifiedIdList);

            SetInnerText(diaryWizardNode, "UsersNotified/UsersNotifiedNameList", autoDiaryInput.UsersNotifiedNameList);

            SetInnerText(diaryWizardNode, "UsersRouted/UsersRoutedIdList", autoDiaryInput.UsersRoutedIdList);

            SetInnerText(diaryWizardNode, "UsersRouted/UsersRoutedNameList", autoDiaryInput.UsersRoutedNameList);

            SetInnerText(diaryWizardNode, "UsersRouted/ReRoutedDays", autoDiaryInput.ReRoutedDays.ToString());

            SetInnerText(diaryWizardNode, "NotificationDays", autoDiaryInput.NotificationDays.ToString());
        }

        /// <summary>
        /// Fill Step 5.
        /// </summary>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep5(AutoDiaryInput autoDiaryInput, XmlNode diaryWizardNode)
        {
            SetInnerText(diaryWizardNode, "EstTime", autoDiaryInput.EstimationTime.ToString());

            SetInnerText(diaryWizardNode, "MinsHrs", autoDiaryInput.MinsHrs.ToString());

            SetInnerText(diaryWizardNode, "TimeAssoFlag", autoDiaryInput.TimeAssoiated.ToString());

            SetInnerText(diaryWizardNode, "ExportToEmailFlag", autoDiaryInput.ExportToEmail.ToString());
        }

        /// <summary>
        /// Fill Step 6.
        /// </summary>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <param name="diaryWizardNode">The diaryWizardNode.</param>
        private static void FillStep6(AutoDiaryInput autoDiaryInput, XmlNode diaryWizardNode)
        {
            SetInnerText(diaryWizardNode, "WorkActivity/WorkActivityIdList", autoDiaryInput.WorkActivityIdList);

            SetInnerText(diaryWizardNode, "WorkActivity/WorkActivityNameList", autoDiaryInput.WorkActivityNameList);

            SetInnerText(diaryWizardNode, "Instruction", autoDiaryInput.Instruction);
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
                SetInnerText(sendDiariesToNode, "UserCreated", autoDiaryInput.UserCreated ? "1" : "0");

                SetInnerText(sendDiariesToNode, "UserModified", autoDiaryInput.UserModified ? "1" : "0");

                SetInnerText(sendDiariesToNode, "AdjAssig", autoDiaryInput.AdjAssiged ? "1" : "0");

                SetInnerText(sendDiariesToNode, "AdjAssigSupervisor", autoDiaryInput.AdjAssigSupervisor ? "1" : "0");

                SetInnerText(sendDiariesToNode, "SendUsersIdList", autoDiaryInput.SendUsersIdList);

                SetInnerText(sendDiariesToNode, "SendUsersNameList", autoDiaryInput.SendUsersNameList);

                SetInnerText(sendDiariesToNode, "SendGroupsIdList", autoDiaryInput.SendGroupsIdList);

                SetInnerText(sendDiariesToNode, "SendGroupsNameList", autoDiaryInput.SendGroupsNameList);

                SetInnerText(sendDiariesToNode, "GroupsNotifiedIdList", autoDiaryInput.GroupsNotifiedIdList);

                SetInnerText(sendDiariesToNode, "GroupsNotifiedNameList", autoDiaryInput.GroupsNotifiedNameList);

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

            // step1
            if (diaryWizardNode != null)
            {
                SetInnerText(diaryWizardNode, "DefId", autoDiaryInput.DefinationId.ToString());

                SetAttributes(diaryWizardNode, "DiaryTemplate", "selectedname", autoDiaryInput.DiaryTemplateName);
                SetAttributes(diaryWizardNode, "DiaryTemplate", "selectedid", autoDiaryInput.DiaryTemplateId.ToString());

                SetInnerText(diaryWizardNode, "DiaryName", autoDiaryInput.DiaryName);

                SetInnerText(diaryWizardNode, "DiaryDate", autoDiaryInput.DiaryDate);

                SetInnerText(diaryWizardNode, "NoOfDays", autoDiaryInput.NumberOfDays.ToString());

                SetAttributes(diaryWizardNode, "PriorityLevel", "selectedid", autoDiaryInput.PriorityLevel.ToString());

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