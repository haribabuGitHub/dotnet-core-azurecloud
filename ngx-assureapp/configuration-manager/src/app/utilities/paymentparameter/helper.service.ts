import { Injectable } from '@angular/core';
import { List } from 'immutable';
import { IRequest, EMethod, baseResourcePath, ResourceRequestService } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
const paymentParametersResourcePageId = 576;
const orgHierarchyIds = [1005, 1006, 1007, 1008, 1009, 1010, 1011, 1012];

@Injectable()
export class PaymentParameterService {
    private claimsForm: FormGroup;
    private dupCriteriaList: List<any> = List<any>();
    private orgLevelList: List<any> = List<any>();
    private eftCheckDateList: List<any> = List<any>();
    private timeFrameList: List<any> = List<any>();
    private printerList: List<any> = List<any>();
    private printerPaperBinList: List<any> = List<any>();
    private scheduleCheckList: List<any> = List<any>();
    private printCheckOptionList: List<any> = List<any>();
    private orderBankAccountList: List<any> = List<any>();
    private financialKeyFilterList: List<any> = List<any>();
    private orgBillReviewFeeList: List<any> = List<any>();

    constructor(private _reqResource: ResourceRequestService,
        private fb: FormBuilder) { }

    get duplicateCriteriaOptions() {
        return this.dupCriteriaList;
    }
    set duplicateCriteriaOptions(val: List<any>) {
        this.dupCriteriaList = val
    }

    get orgLevelOptions() {
        return this.orgLevelList;
    }
    set orgLevelOptions(val: List<any>) {
        this.orgLevelList = val
    }


    get eftLevelOptions() {
        return this.eftCheckDateList;
    }
    set eftLevelOptions(val: List<any>) {
        this.eftCheckDateList = val
    }


    get orgBillReviewFeeOptions() {
        return this.orgBillReviewFeeList;
    }
    set orgBillReviewFeeOptions(val: List<any>) {
        this.orgBillReviewFeeList = val
    }

    get financialKeyFilterOptions() {
        return this.financialKeyFilterList;
    }
    set financialKeyFilterOptions(val: List<any>) {
        this.financialKeyFilterList = val
    }

    get orderBankAccountOptions() {
        return this.orderBankAccountList;
    }
    set orderBankAccountOptions(val: List<any>) {
        this.orderBankAccountList = val
    }

    get timeFrameOptions() {
        return this.timeFrameList;
    }
    set timeFrameOptions(val: List<any>) {
        this.timeFrameList = val
    }

    get printerOptions() {
        return this.printerList;
    }
    set printerOptions(val: List<any>) {
        this.printerList = val
    }

    get printerPaperBinOptions() {
        return this.printerPaperBinList;
    }
    set printerPaperBinOptions(val: List<any>) {
        this.printerPaperBinList = val
    }

    get scheduleCheckOptions() {
        return this.scheduleCheckList;
    }
    set scheduleCheckOptions(val: List<any>) {
        this.scheduleCheckList = val
    }

    get printCheckOptions() {
        return this.printCheckOptionList;
    }

    set printCheckOptions(val: List<any>) {
        this.printCheckOptionList = val
    }


    createFormBuilder() {
        this.claimsForm = this.fb.group({

            directToPrinter: [false],
            localPrinter: [false],
            printerName: [''],
            paperBinForChecks: [0],
            printerPaperBinList: [[{ value: 0, label: '' }]],
            paperBinForEobs: [0],

            rollUpChecks: [false],
            printEOBChecks: [false],
            allowPostChecks: [false],
            printEOBStub: [false],
            printAdjusterOnStub: [false],
            printerId: [0],
            printerList: [[{ value: 0, label: '' }]],
            maxAutoChecksBatch: [0],
            prntCheckStubEOB: [false],
            prntAddlCheckDetailsSeparate: [false],
            showcheckmemoofrolledupchecks: [false],
            printClmtEOB: [false],
            printPayeeEOB: [false],
            dupPayCheck: [false],
            prohibitDupSaveCheck: [false],
            duplicateNoOfDays: [0],
            dupCriteria: [0],
            dupCriteriaList: [[{}]],
            preCheckOrgLevel: [0],
            printCheckEFTDate: [0],
            eftCheckDateList: [[{}]],
            orgLevelList: [[{ value: 0, label: '' }]],
            orgBillReviewFeeList: [[{ value: 0, label: '' }]],
            lssPaymentsOnHOLD: [false],
            enableVoidReasonComment: [false],
            createUpdateEntity: [false],
            maxPayees: [0],
            policylevelAccountforLSSpayments: [false],
            includePrefix: [false],
            includeSuffix: [false],
            printEOBDesc: [false],
            useStopPayRollupChecks: [false],
            eobDescNextLine: [false],
            defaultDistributionType: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
            attachEOBClaim: [false],
            //printDistributionMapping: [''],
            //distributionTypeId: [''],
            distributionTypeList: [[{ codeTable: "", desc: "", id: 0, relatedShortCode: "", shortCode: "" }]],
            printDistributionList: [[{ option: "", value: "" }]],
            printCheckToFile: [0],
            printCheckToFileList: [[{}]],
            //printCheckList:[[{ value: 0, label: '' }]],
            payLimitExceed: [false],
            specTranTypeCodes: [false],
            payDetailLimitExceed: [false],
            transactionTypeCodesList: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
            //transactionTypeCodeIds: [['']],
            payNotExist: [false],
            perClaimPayLimitsExceeded: [false],
            perClaimPerPolicyPayLimitsExceeded: [false],
            perClaimPerCoveragePayLimitsExceeded: [false],
            queuePayment: [false],
            supervisoryApproval: [false],
            accessGrpApprove: [false],
            useCurrentAdjSupervisorChain: [false],
            timeFrame: [0],
            timeFrameList: [[{}]],
            daysForApproval: [0],
            zeroEscalationFunds: [false],
            pmtNotifyImmSup: [false],
            diaryToManager: [false],
            disableEmailNotifyForPayment: [false],
            enableCRDiary: [false],
            enableCREmail: [false],
            useSupAppSearch: [false],
            lssCollectionOnHold: [false],
            disableDiaryNotifyForUnapprovedEntity: [false],
            useHoldReserve: [false],
            useSupAppReserves: [false],
            accessGroupApproveReserve: [false],
            timeFrameApproveRes: [0],
            daysToApproveReserves: [0],
            zeroEscalationReserves: [false],
            notifySupReserves: [false],
            useCurrAdjReserves: [false],
            disableEmailNotifyForSuperVsr: [false],
            disableDiaryNotifyForSuperVsr: [false],
            useHoldIncurredLimits: [false],
            deletedPaymentNotificationId: [0],
            paymentNotificationList: [[]],
            automaticChecks: [false],
            nocPayments: [false],
            combPayments: [false],
            scheduleCheck: [0],
            schedulecheckList: [[]],
            scheduleDayList: [[]],
            // Funds Settings
            accOwnrFnds: [false],
            prvntBckDtng: [false],
            subBankAcc: [false],
            prvntModfyngRes: [false],
            assignSubAcc: [false],
            prvntBelowPaidRes: [false],
            accDepositBal: [false],
            fltrOthrPpl: [false],
            useMasterBankAcc: [false],
            accMasterDepositBal: [false],
            showResOrphns: [false],
            autoCrtWrkLossRest: [false],
            useResFilter: [false],
            showLSSInvoice: [false],
            billReviewFee: [false],
            orgBillRevFee: [0],
            allowVoidClearedPmts: [false],
            orgBillLevelEntityId: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
            addPersonInvolvedAsPayeeType: [false],
            lssChecksonHold: [false],
            addOrgHierarchyAsPayeeType: [false],
            isPayeeAddressSelect: [false],
            allowSummaryForBookedReserve: [false],
            autoReadyToPrint: [false],
            checkUserLimit: [false],
            payeeOrder: [false],
            allowMultiSplitReserve: [false],
            orderBankAcct: [0],
            disabledControls: [],
            orderBankAccountList: [[]],
            rowId: [1],
            userNotifyList: [[]],
            lobList: [[]],
            notifyPeriodList: [[]],
            dateCriteriaList: [[]],
            clearEftPymt: [false],
            // financial key setup settings
            filterfinancialkeywithPolicyLOB: [false],
            financialKeyFilterList: [[{ value: 0, label: '' }]],
            financialKeyList: [[]],
            financialKeyHeadList: [[]],
            financialLobList: [[]],
            policyLobList: [[]],
            claimTypesList: [[]],
            usePolicyLOBFilter: [false],
            defaultKeyDefined: [false],
            usePSI: [false],
            selectedLob: [0],
            selectedPolicyLob: [0],
            useClaimaint: [false],
            useReserveType: [false],
            useSubreserveType: [false],
            usePolicyCoverage: [false],
            useLossType: [false],
            fnolReserve: [false],
            useEntityApproval: [false],
            includeColToCovg: [false],
            errors: [],
            _options: []

        });
        return this.claimsForm;
    }

    setFormBuilder(value) {
        this.claimsForm.setValue(value);
    }

    getCheckList(resource) {
        const checkList = List<any>([
            { name: 'checkoutput', title: resource.subtabCheckOutput.description },
            { name: 'eob', title: resource.subtabEob.description },
            { name: 'paymentnotification', title: resource.subtabPaymentNotification.description },
            { name: 'printer', title: resource.subtabPrinter.description },
            { name: 'rollup', title: resource.subtabRollup.description },
            { name: 'scheduledate', title: resource.subtabScheduleDate.description },
        ]);
        return checkList;
    }

    getReservesList(resource) {
        const reservesList = List<any>([
            { name: 'reserveoptions', title: resource.subtabOptions.description },
            { name: 'supapproval', title: resource.subtabSupApproval.description },
            { name: 'supapprovalnotification', title: resource.subtabSupApprovalNotification.description },
        ]);
        return reservesList;
    }

    getPaymentList(resource) {
        const paymentList = List<any>([
            { name: 'bankacount', title: resource.subtabBankAcount.description },
            { name: 'billreviewfee', title: resource.subtabBillReviewFee.description },
            { name: 'paymentoptions', title: resource.subtabOptions.description },
            { name: 'duplicatecheck', title: resource.subtabDuplicateCheck.description },
            { name: 'lss', title: resource.subtabLss.description },
            { name: 'payee', title: resource.subtabPayee.description },
            { name: 'paymentsupapproval', title: resource.subtabPaymentSupApproval.description },
            { name: 'paymentsupapprovalnoti', title: resource.subtabPaymentSupApprovalNoti.description },
            { name: 'void', title: resource.subtabVoid.description },
        ]);
        return paymentList;
    }

    getFundsList(resource) {
        const fundsList = List<any>([
            { name: 'financialkeysetup', title: resource.subtabFinancialKeySetup.description },
        ]);
        return fundsList;
    }

    getFundsDormancyList(resource) {
        const fundsDormancySetupList = List<any>([
            { name: 'fundsdormancysetup', title: resource.tabFundsDormancy?.description },
        ]);
        return fundsDormancySetupList;
    }

    getFundsDormancy(): Observable<any> {
        const _request: IRequest = {
            url: 'fundsdormancy',
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    getSettings(): Observable<any> {
        const _request: IRequest = {
            url: 'paymentparameter/',
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    getPaperbinList(printerName: string): Observable<any> {
        const _request: IRequest = {
            url: 'lineofbusinesses/paperbins?printerName=' + printerName,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    getResource(): Observable<any> {
        const _request: IRequest = {
            url: baseResourcePath.replace('{pageid}', paymentParametersResourcePageId.toString()),
            methodtype: EMethod.GET
        };
        return this._reqResource.multiLingualResource(_request);
    }

    getOrgHierarchyIds() {
        return orgHierarchyIds;
    }

    save(setting): Observable<any> {
        const _request: IRequest = {
            url: 'paymentparameter/',
            methodtype: EMethod.PUT,
            body: setting
        };
        return this._reqResource.utilityResource(_request);
    }

    getResourcePath(href: string): string {
        return this._reqResource.createResourcePath(href);
    }

    getCodesPath(href: string): string {
        return this._reqResource.createCodePath(href);
    }

    getUtilityPath(href: string): string {
        return this._reqResource.createUtiltyPath(href);
    }

    getFinancialKeyControlData(request: IRequest, id): Observable<any> {
        request.url = request.url.replace('{lobId}', id);
        return this._reqResource.utilityResource(request, true);
    }

    getFinancialKey(request: IRequest): Observable<any> {
        return this._reqResource.utilityResource(request, true);
    }

    saveFinancialSetting(request: IRequest): Observable<any> {
        return this._reqResource.utilityResource(request, true);
    }
}
