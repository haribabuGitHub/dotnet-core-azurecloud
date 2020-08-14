[SQL Server] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD SECTION_NAME VARCHAR(250)
[SQL Server] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD KEYWORDS NVARCHAR(250)
[Oracle] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD SECTION_NAME VARCHAR2(250)
[Oracle] [FORGIVE_ALTER] ALTER TABLE LOCAL_RESOURCE ADD KEYWORDS CLOB
[FORGIVE] UPDATE PAGE_INFO SET PAGE_NAME = 'GeneralSystemParameter' WHERE PAGE_ID = 574
[ASSIGN %%1=ADD_GLOBAL_RESOURCE(0,1033,save,4,Save,,,dxc)]
[ASSIGN %%1=ADD_USER_GRID_STATE(0, 0 , codelookuptextnew ,{ "columns":[ { "colId":"shortCode"replacecomma "headerName":"Short Code"replacecomma "field":"shortCode"replacecomma "width": 80 replacecomma "minWidth":80replacecomma "filter":falsereplacecomma "hide":false }replacecomma { "colId":"desc"replacecomma "headerName":"Description"replacecomma "field":"desc"replacecomma "minWidth":80 replacecomma "width": 180replacecomma "hide":falsereplacecomma "cellRenderer":"simpleCellRenderer"replacecomma "enablehiding":truereplacecomma "filter":false }replacecomma { "colId":"parentDesc"replacecomma "headerName":"Parent Code"replacecomma "field":"parentDesc"replacecomma "minWidth":80 replacecomma "width": 180 replacecomma "hide":falsereplacecomma "enablehiding":truereplacecomma "filter":false } ] })]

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