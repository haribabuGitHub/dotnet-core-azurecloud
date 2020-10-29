/**
 * @fileoverview added by tsickle
 * Generated from: lib/service-resource.constant.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
export var baseCodesPath = 'codestable/{codetable}/codes';
/** @type {?} */
export var baseResourcePath = 'pages/{pageid}/resources?format=all';
/** @type {?} */
export var baseGridStatePath = 'grids/{gridid}/state';
/** @type {?} */
export var baseUsersPath = 'users';
/** @type {?} */
export var baseGroupsPath = 'groups';
/** @type {?} */
export var tpacodemappingURL = 'generalsystemparameter/tpacodemappings';
/** @type {?} */
export var tpacodemappingdeleteURL = 'generalsystemparameter/tpacodemappings/{tpaId}';
/** @type {?} */
export var scheduledateURL = 'paymentparameter/scheduledates';
/** @type {?} */
export var scheduledatedeleteURL = 'paymentparameter/scheduledates/{scheduleId}';
/** @type {?} */
export var financialkeyURL = 'paymentparameter/financialkeys/{keyId}';
/** @type {?} */
export var financialkeyControlDataURL = 'paymentparameter/lineofbusiness/{lobId}/financialcriterias';
/** @type {?} */
export var financialkeydeleteURL = 'paymentparameter/financialkeys/{rowId}';
/** @type {?} */
export var financiallistURL = 'paymentparameter/financialkeys';
/** @enum {string} */
var ServiceRequest = {
    CLAIMSERVER: "CLAIMSERVER",
    CODESERVER: "CODESERVER",
    ENTITYSERVER: "ENTITYSERVER",
    RESOURCESERVER: "RESOURCESERVER",
    UTITILTYSERVER: "UTITILTYSERVER",
    RMASERVER: "RMASERVER",
    CLAIMSROOTURI: "CLAIMSROOTURI",
    USERSERVER: "USERSERVER",
};
export { ServiceRequest };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VydmljZS1yZXNvdXJjZS5jb25zdGFudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsTUFBTSxLQUFPLGFBQWEsR0FBRyw4QkFBOEI7O0FBQzNELE1BQU0sS0FBTyxnQkFBZ0IsR0FBRyxxQ0FBcUM7O0FBQ3JFLE1BQU0sS0FBTyxpQkFBaUIsR0FBRyxzQkFBc0I7O0FBQ3ZELE1BQU0sS0FBTyxhQUFhLEdBQUcsT0FBTzs7QUFDcEMsTUFBTSxLQUFPLGNBQWMsR0FBRyxRQUFROztBQUN0QyxNQUFNLEtBQU8saUJBQWlCLEdBQUcsd0NBQXdDOztBQUN6RSxNQUFNLEtBQU8sdUJBQXVCLEdBQUcsZ0RBQWdEOztBQUN2RixNQUFNLEtBQU8sZUFBZSxHQUFHLGdDQUFnQzs7QUFDL0QsTUFBTSxLQUFPLHFCQUFxQixHQUFHLDZDQUE2Qzs7QUFDbEYsTUFBTSxLQUFPLGVBQWUsR0FBRyx3Q0FBd0M7O0FBQ3ZFLE1BQU0sS0FBTywwQkFBMEIsR0FBRyw0REFBNEQ7O0FBQ3RHLE1BQU0sS0FBTyxxQkFBcUIsR0FBRyx3Q0FBd0M7O0FBQzdFLE1BQU0sS0FBTyxnQkFBZ0IsR0FBRyxnQ0FBZ0M7O0FBRWhFLElBQVksY0FBYztJQUN4QixXQUFXLGVBQWdCO0lBQzNCLFVBQVUsY0FBZTtJQUN6QixZQUFZLGdCQUFpQjtJQUM3QixjQUFjLGtCQUFtQjtJQUNqQyxjQUFjLGtCQUFtQjtJQUNqQyxTQUFTLGFBQWM7SUFDdkIsYUFBYSxpQkFBa0I7SUFDL0IsVUFBVSxjQUFlO0VBQzFCIiwic291cmNlc0NvbnRlbnQiOlsiZXhwb3J0IGNvbnN0IGJhc2VDb2Rlc1BhdGggPSAnY29kZXN0YWJsZS97Y29kZXRhYmxlfS9jb2Rlcyc7XHJcbmV4cG9ydCBjb25zdCBiYXNlUmVzb3VyY2VQYXRoID0gJ3BhZ2VzL3twYWdlaWR9L3Jlc291cmNlcz9mb3JtYXQ9YWxsJztcclxuZXhwb3J0IGNvbnN0IGJhc2VHcmlkU3RhdGVQYXRoID0gJ2dyaWRzL3tncmlkaWR9L3N0YXRlJztcclxuZXhwb3J0IGNvbnN0IGJhc2VVc2Vyc1BhdGggPSAndXNlcnMnO1xyXG5leHBvcnQgY29uc3QgYmFzZUdyb3Vwc1BhdGggPSAnZ3JvdXBzJztcclxuZXhwb3J0IGNvbnN0IHRwYWNvZGVtYXBwaW5nVVJMID0gJ2dlbmVyYWxzeXN0ZW1wYXJhbWV0ZXIvdHBhY29kZW1hcHBpbmdzJztcclxuZXhwb3J0IGNvbnN0IHRwYWNvZGVtYXBwaW5nZGVsZXRlVVJMID0gJ2dlbmVyYWxzeXN0ZW1wYXJhbWV0ZXIvdHBhY29kZW1hcHBpbmdzL3t0cGFJZH0nO1xyXG5leHBvcnQgY29uc3Qgc2NoZWR1bGVkYXRlVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvc2NoZWR1bGVkYXRlcyc7XHJcbmV4cG9ydCBjb25zdCBzY2hlZHVsZWRhdGVkZWxldGVVUkwgPSAncGF5bWVudHBhcmFtZXRlci9zY2hlZHVsZWRhdGVzL3tzY2hlZHVsZUlkfSc7XHJcbmV4cG9ydCBjb25zdCBmaW5hbmNpYWxrZXlVUkwgPSAncGF5bWVudHBhcmFtZXRlci9maW5hbmNpYWxrZXlzL3trZXlJZH0nO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsa2V5Q29udHJvbERhdGFVUkwgPSAncGF5bWVudHBhcmFtZXRlci9saW5lb2ZidXNpbmVzcy97bG9iSWR9L2ZpbmFuY2lhbGNyaXRlcmlhcyc7XHJcbmV4cG9ydCBjb25zdCBmaW5hbmNpYWxrZXlkZWxldGVVUkwgPSAncGF5bWVudHBhcmFtZXRlci9maW5hbmNpYWxrZXlzL3tyb3dJZH0nO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsbGlzdFVSTCA9ICdwYXltZW50cGFyYW1ldGVyL2ZpbmFuY2lhbGtleXMnO1xyXG5cclxuZXhwb3J0IGVudW0gU2VydmljZVJlcXVlc3Qge1xyXG4gIENMQUlNU0VSVkVSID0gJ0NMQUlNU0VSVkVSJyxcclxuICBDT0RFU0VSVkVSID0gJ0NPREVTRVJWRVInLFxyXG4gIEVOVElUWVNFUlZFUiA9ICdFTlRJVFlTRVJWRVInLFxyXG4gIFJFU09VUkNFU0VSVkVSID0gJ1JFU09VUkNFU0VSVkVSJyxcclxuICBVVElUSUxUWVNFUlZFUiA9ICdVVElUSUxUWVNFUlZFUicsXHJcbiAgUk1BU0VSVkVSID0gJ1JNQVNFUlZFUicsXHJcbiAgQ0xBSU1TUk9PVFVSSSA9ICdDTEFJTVNST09UVVJJJyxcclxuICBVU0VSU0VSVkVSID0gJ1VTRVJTRVJWRVInXHJcbn1cclxuIl19