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
export var scheduledateURL = 'paymentparameter/scheduledate';
/** @type {?} */
export var scheduledatedeleteURL = 'paymentparameter/scheduledate/{scheduleId}';
/** @type {?} */
export var financialkeyURL = 'paymentparameter/financialkey';
/** @type {?} */
export var financialkeyControlDataURL = 'paymentparameter/financialkey/financialData/{lobId}';
/** @type {?} */
export var financialkeydeleteURL = 'paymentparameter/financialkey/{rowid}';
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VydmljZS1yZXNvdXJjZS5jb25zdGFudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsTUFBTSxLQUFPLGFBQWEsR0FBRyw4QkFBOEI7O0FBQzNELE1BQU0sS0FBTyxnQkFBZ0IsR0FBRyxxQ0FBcUM7O0FBQ3JFLE1BQU0sS0FBTyxpQkFBaUIsR0FBRyxzQkFBc0I7O0FBQ3ZELE1BQU0sS0FBTyxhQUFhLEdBQUcsT0FBTzs7QUFDcEMsTUFBTSxLQUFPLGNBQWMsR0FBRyxRQUFROztBQUN0QyxNQUFNLEtBQU8saUJBQWlCLEdBQUcsd0NBQXdDOztBQUN6RSxNQUFNLEtBQU8sdUJBQXVCLEdBQUcsZ0RBQWdEOztBQUN2RixNQUFNLEtBQU8sZUFBZSxHQUFHLCtCQUErQjs7QUFDOUQsTUFBTSxLQUFPLHFCQUFxQixHQUFHLDRDQUE0Qzs7QUFDakYsTUFBTSxLQUFPLGVBQWUsR0FBRywrQkFBK0I7O0FBQzlELE1BQU0sS0FBTywwQkFBMEIsR0FBRyxxREFBcUQ7O0FBQy9GLE1BQU0sS0FBTyxxQkFBcUIsR0FBRyx1Q0FBdUM7O0FBQzVFLE1BQU0sS0FBTyxnQkFBZ0IsR0FBRyxnQ0FBZ0M7O0FBRWhFLElBQVksY0FBYztJQUN4QixXQUFXLGVBQWdCO0lBQzNCLFVBQVUsY0FBZTtJQUN6QixZQUFZLGdCQUFpQjtJQUM3QixjQUFjLGtCQUFtQjtJQUNqQyxjQUFjLGtCQUFtQjtJQUNqQyxTQUFTLGFBQWM7SUFDdkIsYUFBYSxpQkFBa0I7SUFDL0IsVUFBVSxjQUFlO0VBQzFCIiwic291cmNlc0NvbnRlbnQiOlsiZXhwb3J0IGNvbnN0IGJhc2VDb2Rlc1BhdGggPSAnY29kZXN0YWJsZS97Y29kZXRhYmxlfS9jb2Rlcyc7XHJcbmV4cG9ydCBjb25zdCBiYXNlUmVzb3VyY2VQYXRoID0gJ3BhZ2VzL3twYWdlaWR9L3Jlc291cmNlcz9mb3JtYXQ9YWxsJztcclxuZXhwb3J0IGNvbnN0IGJhc2VHcmlkU3RhdGVQYXRoID0gJ2dyaWRzL3tncmlkaWR9L3N0YXRlJztcclxuZXhwb3J0IGNvbnN0IGJhc2VVc2Vyc1BhdGggPSAndXNlcnMnO1xyXG5leHBvcnQgY29uc3QgYmFzZUdyb3Vwc1BhdGggPSAnZ3JvdXBzJztcclxuZXhwb3J0IGNvbnN0IHRwYWNvZGVtYXBwaW5nVVJMID0gJ2dlbmVyYWxzeXN0ZW1wYXJhbWV0ZXIvdHBhY29kZW1hcHBpbmdzJztcclxuZXhwb3J0IGNvbnN0IHRwYWNvZGVtYXBwaW5nZGVsZXRlVVJMID0gJ2dlbmVyYWxzeXN0ZW1wYXJhbWV0ZXIvdHBhY29kZW1hcHBpbmdzL3t0cGFJZH0nO1xyXG5leHBvcnQgY29uc3Qgc2NoZWR1bGVkYXRlVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvc2NoZWR1bGVkYXRlJztcclxuZXhwb3J0IGNvbnN0IHNjaGVkdWxlZGF0ZWRlbGV0ZVVSTCA9ICdwYXltZW50cGFyYW1ldGVyL3NjaGVkdWxlZGF0ZS97c2NoZWR1bGVJZH0nO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsa2V5VVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvZmluYW5jaWFsa2V5JztcclxuZXhwb3J0IGNvbnN0IGZpbmFuY2lhbGtleUNvbnRyb2xEYXRhVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvZmluYW5jaWFsa2V5L2ZpbmFuY2lhbERhdGEve2xvYklkfSc7XHJcbmV4cG9ydCBjb25zdCBmaW5hbmNpYWxrZXlkZWxldGVVUkwgPSAncGF5bWVudHBhcmFtZXRlci9maW5hbmNpYWxrZXkve3Jvd2lkfSc7XHJcbmV4cG9ydCBjb25zdCBmaW5hbmNpYWxsaXN0VVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvZmluYW5jaWFsa2V5cyc7XHJcblxyXG5leHBvcnQgZW51bSBTZXJ2aWNlUmVxdWVzdCB7XHJcbiAgQ0xBSU1TRVJWRVIgPSAnQ0xBSU1TRVJWRVInLFxyXG4gIENPREVTRVJWRVIgPSAnQ09ERVNFUlZFUicsXHJcbiAgRU5USVRZU0VSVkVSID0gJ0VOVElUWVNFUlZFUicsXHJcbiAgUkVTT1VSQ0VTRVJWRVIgPSAnUkVTT1VSQ0VTRVJWRVInLFxyXG4gIFVUSVRJTFRZU0VSVkVSID0gJ1VUSVRJTFRZU0VSVkVSJyxcclxuICBSTUFTRVJWRVIgPSAnUk1BU0VSVkVSJyxcclxuICBDTEFJTVNST09UVVJJID0gJ0NMQUlNU1JPT1RVUkknLFxyXG4gIFVTRVJTRVJWRVIgPSAnVVNFUlNFUlZFUidcclxufVxyXG4iXX0=