// <copyright file="AutoDiaryInput.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using System.Collections.Generic;

namespace Utilities.Application.Models.AutoDiary
{

    /// <summary>
    /// The AutoDiaryInput Class.
    /// </summary>
    public class AutoDiaryInput
    {
        /// <summary>
        /// Gets or sets DiaryId.
        /// </summary>
        public int DiaryId { get; set; }

        /// <summary>
        /// Gets or sets Diary TemplateName.
        /// </summary>
        public string DiaryTemplateName { get; set; }

        /// <summary>
        /// Gets or sets Diary Name.
        /// </summary>
        public string AutoDiaryName { get; set; }

        /// <summary>
        /// Gets or sets Diary TemplateId.
        /// </summary>
        public int DiaryTemplate { get; set; }

        /// <summary>
        /// Gets or sets Diary Name.
        /// </summary>
        public string DiaryName { get; set; }

        /// <summary>
        /// Gets or sets Diary Date.
        /// </summary>
        public string DiaryDate { get; set; }

        /// <summary>
        /// Gets or sets Number of Days.
        /// </summary>
        public int DueDays { get; set; }

        /// <summary>
        /// Gets or sets Priority Level.
        /// </summary>
        public int PriorityLevel { get; set; }

        /// <summary>
        /// Gets or sets ReccuringDiary flag.
        /// </summary>
        public bool RecurringDiary { get; set; }

        /// <summary>
        /// Gets or sets Defination Id.
        /// </summary>
        public int DefinationId { get; set; }

        /// <summary>
        /// Gets or sets Defination Index.
        /// </summary>
        public int DefinationIndex { get; set; }

        /// <summary>
        /// Gets or sets user Created.
        /// </summary>
        public bool SendDiaryFlag { get; set; }

        /// <summary>
        /// Gets or sets User Modified.
        /// </summary>
        public bool SendlastDiaryFlag { get; set; }

        /// <summary>
        /// Gets or sets Adjuster Assigned.
        /// </summary>
        public bool SendAdjusterDiaryFlag { get; set; }

        /// <summary>
        /// Gets or sets AdjAssigned Supervisor.
        /// </summary>
        public bool SendSupervisorDiaryFlag { get; set; }

        /// <summary>
        /// Gets or sets EventSuppplemental User.
        /// </summary>
        public bool EventSuppUser { get; set; }

        /// <summary>
        /// Gets or sets EventSuppplemental Id.
        /// </summary>
        public int SuppEventFields { get; set; }

        /// <summary>
        /// Gets or sets EventSuppplemental Name.
        /// </summary>
        public string EventSuppplementalName { get; set; }

        /// <summary>
        /// Gets or sets Send UserID List.
        /// </summary>
        public string SendUsersIdList { get; set; }

        /// <summary>
        /// Gets or sets Send UserName List.
        /// </summary>
        public string SendUsersNameList { get; set; }

        /// <summary>
        /// Gets or sets Send GroupId List.
        /// </summary>
        public string SendGroupsIdList { get; set; }

        /// <summary>
        /// Gets or sets SendGroup Name List.
        /// </summary>
        public string SendGroupsNameList { get; set; }

        /// <summary>
        /// Gets or sets GroupsNotifiedIdList.
        /// </summary>
        public string GroupsNotifiedIdList { get; set; }

        /// <summary>
        /// Gets or sets GroupsNotified Name List.
        /// </summary>
        public string GroupsNotifiedNameList { get; set; }

        /// <summary>
        /// Gets or sets GroupsRoutedIdList.
        /// </summary>
        public string GroupsRoutedIdList { get; set; }

        /// <summary>
        /// Gets or sets GroupsRouted NameList.
        /// </summary>
        public string GroupsRoutedNameList { get; set; }

        /// <summary>
        /// Gets or sets FlagValue.
        /// </summary>
        public int FlagValue { get; set; }

        /// <summary>
        /// Gets or sets notifyUser.
        /// </summary>
        public int NotifyUser { get; set; }

        /// <summary>
        /// Gets or sets EscalateHighestlevel.
        /// </summary>
        public int EscalationLevel { get; set; }

        /// <summary>
        /// Gets or sets SecurityRelationship.
        /// </summary>
        public bool SecurityRelationship { get; set; }

        /// <summary>
        /// Gets or sets SecurityRelationshipLevel.
        /// </summary>
        public int SecurityRelationshipLevel { get; set; }

        /// <summary>
        /// Gets or sets Notification Days.
        /// </summary>
        public int NotificationDays { get; set; }

        /// <summary>
        /// Gets or set UsersRoutedIdList.
        /// </summary>
        public string UsersRoutedIdList { get; set; }

        /// <summary>
        /// Gets or sets UsersRoutedNameList.
        /// </summary>
        public string UsersRoutedNameList { get; set; }

        /// <summary>
        /// Gets or sets UsersNotifiedIdList.
        /// </summary>
        public string UsersNotifiedIdList { get; set; }

        /// <summary>
        /// Gets or sets UsersNotifiedNameList.
        /// </summary>
        public string UsersNotifiedNameList { get; set; }

        /// <summary>
        /// Gets or sets ReRoutedDays.
        /// </summary>
        public int RerouteDays { get; set; }

        /// <summary>
        /// Gets or sets EstimationTime.
        /// </summary>
        public int TotalTasktime { get; set; }

        /// <summary>
        /// Gets or sets Minimum Hours.
        /// </summary>
        public int SelectedInterval { get; set; }

        /// <summary>
        /// Gets or sets Time Associated.
        /// </summary>
        public int BillableDiaryTime { get; set; }

        /// <summary>
        /// Gets or sets Export to Email.
        /// </summary>
        public int EmailDiary { get; set; }

        /// <summary>
        /// Gets or sets Selected Filters Node.
        /// </summary>
        public string SelectedFiltersNode { get; set; }

        /// <summary>
        /// Gets or sets WorkActivityIdList.
        /// </summary>
        public string WorkActivityIdList { get; set; }

        /// <summary>
        /// Gets or sets WorkActivityNameList.
        /// </summary>
        public string WorkActivityNameList { get; set; }

        /// <summary>
        /// Gets or sets Instruction.
        /// </summary>
        public string AutoDiaryInstruction { get; set; }

        /// <summary>
        /// Gets or sets TmUsersList.
        /// </summary>
        public List<UserGroup> TmUsersList { get; set; }

        /// <summary>
        /// Gets or sets SelectedUser.
        /// </summary>
        public List<UserGroup> SelectedUser { get; set; }

        /// <summary>
        /// Gets or sets RerouteUser.
        /// </summary>
        public List<UserGroup> RerouteUser { get; set; }

        /// <summary>
        /// Gets or sets WorkActivityList.
        /// </summary>
        public List<Level> WorkActivityList { get; set; }

        /// <summary>
        /// Gets or sets SelectedFiltersList.
        /// </summary>
        public List<Level> SelectedFiltersList { get; set; }
    }
}