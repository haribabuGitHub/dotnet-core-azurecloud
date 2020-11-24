/**
 * @fileoverview added by tsickle
 * Generated from: lib/service-resource.constant.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
export const baseCodesPath = 'codestable/{codetable}/codes';
/** @type {?} */
export const baseResourcePath = 'pages/{pageid}/resources?format=all';
/** @type {?} */
export const baseGridStatePath = 'grids/{gridid}/state';
/** @type {?} */
export const baseUsersPath = 'users';
/** @type {?} */
export const baseGroupsPath = 'groups';
/** @type {?} */
export const tpacodemappingURL = 'generalsystemparameter/tpacodemappings';
/** @type {?} */
export const tpacodemappingdeleteURL = 'generalsystemparameter/tpacodemappings/{tpaId}';
/** @type {?} */
export const scheduledateURL = 'paymentparameter/scheduledates';
/** @type {?} */
export const scheduledatedeleteURL = 'paymentparameter/scheduledates/{scheduleId}';
/** @type {?} */
export const financialkeyURL = 'paymentparameter/financialkeys/{keyId}';
/** @type {?} */
export const financialkeyControlDataURL = 'paymentparameter/lineofbusiness/{lobId}/financialcriterias';
/** @type {?} */
export const financialkeydeleteURL = 'paymentparameter/financialkeys/{rowId}';
/** @type {?} */
export const financiallistURL = 'paymentparameter/financialkeys';
/** @type {?} */
export const financialKeySetingURL = 'paymentparameter/financialkeytypes/{financialkeytypeId}';
/** @type {?} */
export const deductibleMappingURL = 'lineofbusinesses/{lobCode}/deductibleReserveMappings';
/** @type {?} */
export const deductibleMappingDeleteURL = 'lineofbusinesses/{lobCode}/deductibleReserveMappings/{deductibleMappingId}';
/** @enum {string} */
const ServiceRequest = {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VydmljZS1yZXNvdXJjZS5jb25zdGFudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsTUFBTSxPQUFPLGFBQWEsR0FBRyw4QkFBOEI7O0FBQzNELE1BQU0sT0FBTyxnQkFBZ0IsR0FBRyxxQ0FBcUM7O0FBQ3JFLE1BQU0sT0FBTyxpQkFBaUIsR0FBRyxzQkFBc0I7O0FBQ3ZELE1BQU0sT0FBTyxhQUFhLEdBQUcsT0FBTzs7QUFDcEMsTUFBTSxPQUFPLGNBQWMsR0FBRyxRQUFROztBQUN0QyxNQUFNLE9BQU8saUJBQWlCLEdBQUcsd0NBQXdDOztBQUN6RSxNQUFNLE9BQU8sdUJBQXVCLEdBQUcsZ0RBQWdEOztBQUN2RixNQUFNLE9BQU8sZUFBZSxHQUFHLGdDQUFnQzs7QUFDL0QsTUFBTSxPQUFPLHFCQUFxQixHQUFHLDZDQUE2Qzs7QUFDbEYsTUFBTSxPQUFPLGVBQWUsR0FBRyx3Q0FBd0M7O0FBQ3ZFLE1BQU0sT0FBTywwQkFBMEIsR0FBRyw0REFBNEQ7O0FBQ3RHLE1BQU0sT0FBTyxxQkFBcUIsR0FBRyx3Q0FBd0M7O0FBQzdFLE1BQU0sT0FBTyxnQkFBZ0IsR0FBRyxnQ0FBZ0M7O0FBQ2hFLE1BQU0sT0FBTyxxQkFBcUIsR0FBRyx5REFBeUQ7O0FBQzlGLE1BQU0sT0FBTyxvQkFBb0IsR0FBRyxzREFBc0Q7O0FBQzFGLE1BQU0sT0FBTywwQkFBMEIsR0FBRyw0RUFBNEU7O0FBRXRILE1BQVksY0FBYztJQUN4QixXQUFXLGVBQWdCO0lBQzNCLFVBQVUsY0FBZTtJQUN6QixZQUFZLGdCQUFpQjtJQUM3QixjQUFjLGtCQUFtQjtJQUNqQyxjQUFjLGtCQUFtQjtJQUNqQyxTQUFTLGFBQWM7SUFDdkIsYUFBYSxpQkFBa0I7SUFDL0IsVUFBVSxjQUFlO0VBQzFCIiwic291cmNlc0NvbnRlbnQiOlsiZXhwb3J0IGNvbnN0IGJhc2VDb2Rlc1BhdGggPSAnY29kZXN0YWJsZS97Y29kZXRhYmxlfS9jb2Rlcyc7XHJcbmV4cG9ydCBjb25zdCBiYXNlUmVzb3VyY2VQYXRoID0gJ3BhZ2VzL3twYWdlaWR9L3Jlc291cmNlcz9mb3JtYXQ9YWxsJztcclxuZXhwb3J0IGNvbnN0IGJhc2VHcmlkU3RhdGVQYXRoID0gJ2dyaWRzL3tncmlkaWR9L3N0YXRlJztcclxuZXhwb3J0IGNvbnN0IGJhc2VVc2Vyc1BhdGggPSAndXNlcnMnO1xyXG5leHBvcnQgY29uc3QgYmFzZUdyb3Vwc1BhdGggPSAnZ3JvdXBzJztcclxuZXhwb3J0IGNvbnN0IHRwYWNvZGVtYXBwaW5nVVJMID0gJ2dlbmVyYWxzeXN0ZW1wYXJhbWV0ZXIvdHBhY29kZW1hcHBpbmdzJztcclxuZXhwb3J0IGNvbnN0IHRwYWNvZGVtYXBwaW5nZGVsZXRlVVJMID0gJ2dlbmVyYWxzeXN0ZW1wYXJhbWV0ZXIvdHBhY29kZW1hcHBpbmdzL3t0cGFJZH0nO1xyXG5leHBvcnQgY29uc3Qgc2NoZWR1bGVkYXRlVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvc2NoZWR1bGVkYXRlcyc7XHJcbmV4cG9ydCBjb25zdCBzY2hlZHVsZWRhdGVkZWxldGVVUkwgPSAncGF5bWVudHBhcmFtZXRlci9zY2hlZHVsZWRhdGVzL3tzY2hlZHVsZUlkfSc7XHJcbmV4cG9ydCBjb25zdCBmaW5hbmNpYWxrZXlVUkwgPSAncGF5bWVudHBhcmFtZXRlci9maW5hbmNpYWxrZXlzL3trZXlJZH0nO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsa2V5Q29udHJvbERhdGFVUkwgPSAncGF5bWVudHBhcmFtZXRlci9saW5lb2ZidXNpbmVzcy97bG9iSWR9L2ZpbmFuY2lhbGNyaXRlcmlhcyc7XHJcbmV4cG9ydCBjb25zdCBmaW5hbmNpYWxrZXlkZWxldGVVUkwgPSAncGF5bWVudHBhcmFtZXRlci9maW5hbmNpYWxrZXlzL3tyb3dJZH0nO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsbGlzdFVSTCA9ICdwYXltZW50cGFyYW1ldGVyL2ZpbmFuY2lhbGtleXMnO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsS2V5U2V0aW5nVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvZmluYW5jaWFsa2V5dHlwZXMve2ZpbmFuY2lhbGtleXR5cGVJZH0nO1xyXG5leHBvcnQgY29uc3QgZGVkdWN0aWJsZU1hcHBpbmdVUkwgPSAnbGluZW9mYnVzaW5lc3Nlcy97bG9iQ29kZX0vZGVkdWN0aWJsZVJlc2VydmVNYXBwaW5ncyc7XHJcbmV4cG9ydCBjb25zdCBkZWR1Y3RpYmxlTWFwcGluZ0RlbGV0ZVVSTCA9ICdsaW5lb2ZidXNpbmVzc2VzL3tsb2JDb2RlfS9kZWR1Y3RpYmxlUmVzZXJ2ZU1hcHBpbmdzL3tkZWR1Y3RpYmxlTWFwcGluZ0lkfSc7XHJcblxyXG5leHBvcnQgZW51bSBTZXJ2aWNlUmVxdWVzdCB7XHJcbiAgQ0xBSU1TRVJWRVIgPSAnQ0xBSU1TRVJWRVInLFxyXG4gIENPREVTRVJWRVIgPSAnQ09ERVNFUlZFUicsXHJcbiAgRU5USVRZU0VSVkVSID0gJ0VOVElUWVNFUlZFUicsXHJcbiAgUkVTT1VSQ0VTRVJWRVIgPSAnUkVTT1VSQ0VTRVJWRVInLFxyXG4gIFVUSVRJTFRZU0VSVkVSID0gJ1VUSVRJTFRZU0VSVkVSJyxcclxuICBSTUFTRVJWRVIgPSAnUk1BU0VSVkVSJyxcclxuICBDTEFJTVNST09UVVJJID0gJ0NMQUlNU1JPT1RVUkknLFxyXG4gIFVTRVJTRVJWRVIgPSAnVVNFUlNFUlZFUidcclxufVxyXG4iXX0=