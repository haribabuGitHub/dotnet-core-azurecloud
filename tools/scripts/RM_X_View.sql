[SQL Server] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD SECTION_NAME VARCHAR(250)
[SQL Server] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD KEYWORDS NVARCHAR(250)
[Oracle] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD SECTION_NAME VARCHAR2(250)
[Oracle] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD KEYWORDS CLOB
[FORGIVE] UPDATE PAGE_INFO SET PAGE_NAME = 'GeneralSystemParameter' WHERE PAGE_ID = 574
[ASSIGN %%1=ADD_GLOBAL_RESOURCE(0,1033,save,4,Save,,,dxc)]
[ASSIGN %%1=ADD_USER_GRID_STATE(0, 0 , codelookuptextnew ,{ "columns":[ { "colId":"shortCode"replacecomma "headerName":"Short Code"replacecomma "field":"shortCode"replacecomma "width": 80 replacecomma "minWidth":80replacecomma "filter":falsereplacecomma "hide":false }replacecomma { "colId":"desc"replacecomma "headerName":"Description"replacecomma "field":"desc"replacecomma "minWidth":80 replacecomma "width": 180replacecomma "hide":falsereplacecomma "cellRenderer":"simpleCellRenderer"replacecomma "enablehiding":truereplacecomma "filter":false }replacecomma { "colId":"parent"replacecomma "headerName":"Parent Code"replacecomma "field":"parent"replacecomma "minWidth":80 replacecomma "width": 180 replacecomma "hide":falsereplacecomma "enablehiding":truereplacecomma "filter":false } ] })]
[ASSIGN %%1=ADD_USER_GRID_STATE(0, 0 , userlookupmultitextnew ,{"columns":[{"colId":"isFavorite"replacecomma"headerName":"Action"replacecomma"field":"isFavorite"replacecomma"minWidth":80replacecomma"width":100replacecomma"filter":falsereplacecomma"hide":falsereplacecomma"cellRenderer":"cellRenderer"}replacecomma{"colId":"loginName"replacecomma"headerName":"Login Name"replacecomma"field":"loginName"replacecomma"minWidth":80replacecomma"width":100replacecomma"hide":falsereplacecomma"enablehiding":truereplacecomma"filter":false}replacecomma{"colId":"Name"replacecomma"headerName":"Name"replacecomma"field":"name"replacecomma"minWidth":80replacecomma"width":100replacecomma"hide":falsereplacecomma"enablehiding":truereplacecomma"filter":false}replacecomma{"colId":"firstName"replacecomma"headerName":"First Name"replacecomma"field":"firstName"replacecomma"minWidth":80replacecomma"width":100replacecomma"hide":falsereplacecomma"enablehiding":truereplacecomma"filter":false}replacecomma{"colId":"lastName"replacecomma"headerName":"Last Name"replacecomma"field":"lastName"replacecomma"minWidth":80replacecomma"width":100replacecomma"hide":falsereplacecomma"enablehiding":truereplacecomma"filter":false}replacecomma{"colId":"type"replacecomma"headerName":"User Type"replacecomma"field":"type"replacecomma"minWidth":80replacecomma"width":100replacecomma"hide":falsereplacecomma"enablehiding":truereplacecomma"filter":false}]})]
[ASSIGN %%1=ADD_USER_GRID_STATE(0, 0 , grouplookupmultitextnew ,{"columns":[{"colId":"Name"replacecomma"headerName":"Group Name"replacecomma"field":"name"replacecomma"minWidth":80replacecomma"width":100replacecomma"hide":falsereplacecomma"enablehiding":truereplacecomma"filter":false}]})]

[ASSIGN %%1=ADD_GLOBAL_RESOURCE(0,1033,ResourceAPI.Get,3,Error occured while accessing ResourceAPI ,,,csc)]
[ASSIGN %%1=ADD_GLOBAL_RESOURCE(0,1033,SystemParameter.IncorrectActivationCode,3,Incorrect activation code. Please contact DXC Assure Claims sales if you are interested in purchasing the DXC Assure Claims General Claim Activation Code.,,,csc)]
[ASSIGN %%1=ADD_GLOBAL_RESOURCE(0,1033,SysSettings.Delete,3,An error occured while clearing System Settings,,,csc)]

;General System Parameter Setup
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,incidentCollection:option1,13,Off,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,incidentCollection:option2,13,Evaluation,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,incidentCollection:option3,13,Licensed,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option1,13,None,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option2,13,Client,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option3,13,Company,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option4,13,Operation,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option5,13,Region,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option6,13,Division,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option7,13,Location,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option8,13,Facility,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,orgLevel:option9,13,Department,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,claimLob:option1,13,--Please Select--,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,claimLob:option2,13,General Claim,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,claimLob:option3,13,Vehicle Accident,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,ehnNotesSortList:option1,13,None,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,ehnNotesSortList:option2,13,Activity Date,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,ehnNotesSortList:option3,13,Date Time Created,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,ehnNotesSortList:option4,13,Note Type,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,finHistoryEvalList:option1,13,Transaction Date,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,finHistoryEvalList:option2,13,Date of Check,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,autoPopulateClaimList:option0,13,None,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,autoPopulateClaimList:option1,13,Populate Claim Date Reported with Date of Claim,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,autoPopulateClaimList:option2,13,Populate Claim Date Reported with Date of System,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,searchExternalPolicyList:option1,13,Search External Policies Based on Claim Date,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,searchExternalPolicyList:option2,13,Search External Policies Based on Event Date,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,taskManagerEmailList:option0,13,None,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,taskManagerEmailList:option1,13,For tasks executed with error,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,taskManagerEmailList:option2,13,For all Task Status,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,jurisInPolicyTrackingList:option0,13,None,,,csc)
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,jurisInPolicyTrackingList:option1,13,Event State,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,jurisInPolicyTrackingList:option2,13,Jurisdiction,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,autoAssignAdjusterList:option0,13,None,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,autoAssignAdjusterList:option1,13,Date/Time Assigned,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,autoAssignAdjusterList:option2,13,Work Items,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,fasSystemList:option0,13,DXC Fraud Analytics,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,fasSystemList:option1,13,IBM FCII,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,fasLocationList:option0,13,None,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,fasLocationList:option1,13,FTP ,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(574,0,1033,fasLocationList:option2,13,Shared,,,csc)]
;General System Parameter Setup

;Lob Parameter Setup
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,closeReserve:option1,13,Do Nothing:,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,closeReserve:option2,13,Close Reserve and Set Negative Reserve Balance to Zero:,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,closeReserve:option3,13,Close Reserve and Set Reserve Balance to Zero:,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,includeYear:option1,13,Claim Year:,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,includeYear:option2,13,Event Year:,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,dupClaimCriteria:option1,13,0 - No Additional Criteria,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,dupClaimCriteria:option2,13,1 - Department and Event Date within X Days,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,dupClaimCriteria:option3,13,2 - Operation Org Level<replacecomma> Claimant Last Name and Event Date within X Days,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,dupClaimCriteria:option4,13,3 - Department<replacecomma> Claim Type<replacecomma> Claimant SS#<replacecomma> and Event Date within X days,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,dupClaimCriteria:option5,13,4 - Policy Number<replacecomma> Claim Type and Event Date within X days,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,polClaimDuplicateCriteria:option1,13,1 - Policy Name and Date of Loss within X Days,,,csc)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(575,0,1033,printerList:option1,13,-- Please Select --,,,csc)]
;Lob Parameter Setup

;Payment Parameter Setup
[ASSIGN %%1=ADD_LOCAL_RESOURCE(576,0,1033,eftChkDate_TransDate,13,Transaction Date,,,csc,,)]
[ASSIGN %%1=ADD_LOCAL_RESOURCE(576,0,1033,eftChkDate_ActualDate,13,Check Printing Date,,,csc,,)]
;Payment Parameter Setup