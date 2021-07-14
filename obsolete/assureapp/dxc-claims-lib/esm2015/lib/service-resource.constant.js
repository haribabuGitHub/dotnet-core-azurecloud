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
export const supplementalfieldsURL = 'supplementaltables/grids/{gridId}/fields';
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
export const deductibleMappingDeleteURL = 'lineofbusinesses/{lobCode}/deductibleReserveMappings/{mappingRowId}';
/** @type {?} */
export const scriptEditorRoute = { base: 'scripts', delete: '{scriptId}', get: '{scriptId}' };
/** @type {?} */
export const scriptEditorTemplateRoute = { base: 'scripttemplates' };
/** @type {?} */
export const scriptModelsRoute = { base: 'scriptmodels' };
/** @type {?} */
export const scriptServiceRoute = { base: 'scriptservice' };
/** @type {?} */
export const indexListUrl = '{formname}/{tablename}/indexes';
/** @type {?} */
export const indexCreateUrl = '{formname}/{tablename}/indexes';
/** @type {?} */
export const fieldListUrl = '{formname}/{tablename}/controls';
/** @type {?} */
export const fieldCreateUrl = '{formname}/{tablename}/controls/{controlId}';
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
    WORKFLOW: "WORKFLOWSERVER",
};
export { ServiceRequest };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VydmljZS1yZXNvdXJjZS5jb25zdGFudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsTUFBTSxPQUFPLGFBQWEsR0FBRyw4QkFBOEI7O0FBQzNELE1BQU0sT0FBTyxnQkFBZ0IsR0FBRyxxQ0FBcUM7O0FBQ3JFLE1BQU0sT0FBTyxpQkFBaUIsR0FBRyxzQkFBc0I7O0FBQ3ZELE1BQU0sT0FBTyxhQUFhLEdBQUcsT0FBTzs7QUFDcEMsTUFBTSxPQUFPLGNBQWMsR0FBRyxRQUFROztBQUN0QyxNQUFNLE9BQU8saUJBQWlCLEdBQUcsd0NBQXdDOztBQUN6RSxNQUFNLE9BQU8sdUJBQXVCLEdBQUcsZ0RBQWdEOztBQUN2RixNQUFNLE9BQU8sZUFBZSxHQUFHLGdDQUFnQzs7QUFDL0QsTUFBTSxPQUFPLHFCQUFxQixHQUFHLDBDQUEwQzs7QUFDL0UsTUFBTSxPQUFPLHFCQUFxQixHQUFHLDZDQUE2Qzs7QUFDbEYsTUFBTSxPQUFPLGVBQWUsR0FBRyx3Q0FBd0M7O0FBQ3ZFLE1BQU0sT0FBTywwQkFBMEIsR0FBRyw0REFBNEQ7O0FBQ3RHLE1BQU0sT0FBTyxxQkFBcUIsR0FBRyx3Q0FBd0M7O0FBQzdFLE1BQU0sT0FBTyxnQkFBZ0IsR0FBRyxnQ0FBZ0M7O0FBQ2hFLE1BQU0sT0FBTyxxQkFBcUIsR0FBRyx5REFBeUQ7O0FBQzlGLE1BQU0sT0FBTyxvQkFBb0IsR0FBRyxzREFBc0Q7O0FBQzFGLE1BQU0sT0FBTywwQkFBMEIsR0FBRyxxRUFBcUU7O0FBQy9HLE1BQU0sT0FBTyxpQkFBaUIsR0FBRyxFQUFFLElBQUksRUFBRSxTQUFTLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxHQUFHLEVBQUUsWUFBWSxFQUFFOztBQUM3RixNQUFNLE9BQU8seUJBQXlCLEdBQUcsRUFBRSxJQUFJLEVBQUUsaUJBQWlCLEVBQUU7O0FBQ3BFLE1BQU0sT0FBTyxpQkFBaUIsR0FBRyxFQUFFLElBQUksRUFBRSxjQUFjLEVBQUU7O0FBQ3pELE1BQU0sT0FBTyxrQkFBa0IsR0FBRyxFQUFFLElBQUksRUFBRSxlQUFlLEVBQUU7O0FBQzNELE1BQU0sT0FBTyxZQUFZLEdBQUcsZ0NBQWdDOztBQUM1RCxNQUFNLE9BQU8sY0FBYyxHQUFHLGdDQUFnQzs7QUFDOUQsTUFBTSxPQUFPLFlBQVksR0FBRyxpQ0FBaUM7O0FBQzdELE1BQU0sT0FBTyxjQUFjLEdBQUcsNkNBQTZDOztBQUUzRSxNQUFZLGNBQWM7SUFDeEIsV0FBVyxlQUFnQjtJQUMzQixVQUFVLGNBQWU7SUFDekIsWUFBWSxnQkFBaUI7SUFDN0IsY0FBYyxrQkFBbUI7SUFDakMsY0FBYyxrQkFBbUI7SUFDakMsU0FBUyxhQUFjO0lBQ3ZCLGFBQWEsaUJBQWtCO0lBQy9CLFVBQVUsY0FBZTtJQUN6QixRQUFRLGtCQUFtQjtFQUM1QiIsInNvdXJjZXNDb250ZW50IjpbImV4cG9ydCBjb25zdCBiYXNlQ29kZXNQYXRoID0gJ2NvZGVzdGFibGUve2NvZGV0YWJsZX0vY29kZXMnO1xyXG5leHBvcnQgY29uc3QgYmFzZVJlc291cmNlUGF0aCA9ICdwYWdlcy97cGFnZWlkfS9yZXNvdXJjZXM/Zm9ybWF0PWFsbCc7XHJcbmV4cG9ydCBjb25zdCBiYXNlR3JpZFN0YXRlUGF0aCA9ICdncmlkcy97Z3JpZGlkfS9zdGF0ZSc7XHJcbmV4cG9ydCBjb25zdCBiYXNlVXNlcnNQYXRoID0gJ3VzZXJzJztcclxuZXhwb3J0IGNvbnN0IGJhc2VHcm91cHNQYXRoID0gJ2dyb3Vwcyc7XHJcbmV4cG9ydCBjb25zdCB0cGFjb2RlbWFwcGluZ1VSTCA9ICdnZW5lcmFsc3lzdGVtcGFyYW1ldGVyL3RwYWNvZGVtYXBwaW5ncyc7XHJcbmV4cG9ydCBjb25zdCB0cGFjb2RlbWFwcGluZ2RlbGV0ZVVSTCA9ICdnZW5lcmFsc3lzdGVtcGFyYW1ldGVyL3RwYWNvZGVtYXBwaW5ncy97dHBhSWR9JztcclxuZXhwb3J0IGNvbnN0IHNjaGVkdWxlZGF0ZVVSTCA9ICdwYXltZW50cGFyYW1ldGVyL3NjaGVkdWxlZGF0ZXMnO1xyXG5leHBvcnQgY29uc3Qgc3VwcGxlbWVudGFsZmllbGRzVVJMID0gJ3N1cHBsZW1lbnRhbHRhYmxlcy9ncmlkcy97Z3JpZElkfS9maWVsZHMnO1xyXG5leHBvcnQgY29uc3Qgc2NoZWR1bGVkYXRlZGVsZXRlVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvc2NoZWR1bGVkYXRlcy97c2NoZWR1bGVJZH0nO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsa2V5VVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvZmluYW5jaWFsa2V5cy97a2V5SWR9JztcclxuZXhwb3J0IGNvbnN0IGZpbmFuY2lhbGtleUNvbnRyb2xEYXRhVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvbGluZW9mYnVzaW5lc3Mve2xvYklkfS9maW5hbmNpYWxjcml0ZXJpYXMnO1xyXG5leHBvcnQgY29uc3QgZmluYW5jaWFsa2V5ZGVsZXRlVVJMID0gJ3BheW1lbnRwYXJhbWV0ZXIvZmluYW5jaWFsa2V5cy97cm93SWR9JztcclxuZXhwb3J0IGNvbnN0IGZpbmFuY2lhbGxpc3RVUkwgPSAncGF5bWVudHBhcmFtZXRlci9maW5hbmNpYWxrZXlzJztcclxuZXhwb3J0IGNvbnN0IGZpbmFuY2lhbEtleVNldGluZ1VSTCA9ICdwYXltZW50cGFyYW1ldGVyL2ZpbmFuY2lhbGtleXR5cGVzL3tmaW5hbmNpYWxrZXl0eXBlSWR9JztcclxuZXhwb3J0IGNvbnN0IGRlZHVjdGlibGVNYXBwaW5nVVJMID0gJ2xpbmVvZmJ1c2luZXNzZXMve2xvYkNvZGV9L2RlZHVjdGlibGVSZXNlcnZlTWFwcGluZ3MnO1xyXG5leHBvcnQgY29uc3QgZGVkdWN0aWJsZU1hcHBpbmdEZWxldGVVUkwgPSAnbGluZW9mYnVzaW5lc3Nlcy97bG9iQ29kZX0vZGVkdWN0aWJsZVJlc2VydmVNYXBwaW5ncy97bWFwcGluZ1Jvd0lkfSc7XHJcbmV4cG9ydCBjb25zdCBzY3JpcHRFZGl0b3JSb3V0ZSA9IHsgYmFzZTogJ3NjcmlwdHMnLCBkZWxldGU6ICd7c2NyaXB0SWR9JywgZ2V0OiAne3NjcmlwdElkfScgfTtcclxuZXhwb3J0IGNvbnN0IHNjcmlwdEVkaXRvclRlbXBsYXRlUm91dGUgPSB7IGJhc2U6ICdzY3JpcHR0ZW1wbGF0ZXMnIH07XHJcbmV4cG9ydCBjb25zdCBzY3JpcHRNb2RlbHNSb3V0ZSA9IHsgYmFzZTogJ3NjcmlwdG1vZGVscycgfTtcclxuZXhwb3J0IGNvbnN0IHNjcmlwdFNlcnZpY2VSb3V0ZSA9IHsgYmFzZTogJ3NjcmlwdHNlcnZpY2UnIH07XHJcbmV4cG9ydCBjb25zdCBpbmRleExpc3RVcmwgPSAne2Zvcm1uYW1lfS97dGFibGVuYW1lfS9pbmRleGVzJztcclxuZXhwb3J0IGNvbnN0IGluZGV4Q3JlYXRlVXJsID0gJ3tmb3JtbmFtZX0ve3RhYmxlbmFtZX0vaW5kZXhlcyc7XHJcbmV4cG9ydCBjb25zdCBmaWVsZExpc3RVcmwgPSAne2Zvcm1uYW1lfS97dGFibGVuYW1lfS9jb250cm9scyc7XHJcbmV4cG9ydCBjb25zdCBmaWVsZENyZWF0ZVVybCA9ICd7Zm9ybW5hbWV9L3t0YWJsZW5hbWV9L2NvbnRyb2xzL3tjb250cm9sSWR9JztcclxuXHJcbmV4cG9ydCBlbnVtIFNlcnZpY2VSZXF1ZXN0IHtcclxuICBDTEFJTVNFUlZFUiA9ICdDTEFJTVNFUlZFUicsXHJcbiAgQ09ERVNFUlZFUiA9ICdDT0RFU0VSVkVSJyxcclxuICBFTlRJVFlTRVJWRVIgPSAnRU5USVRZU0VSVkVSJyxcclxuICBSRVNPVVJDRVNFUlZFUiA9ICdSRVNPVVJDRVNFUlZFUicsXHJcbiAgVVRJVElMVFlTRVJWRVIgPSAnVVRJVElMVFlTRVJWRVInLFxyXG4gIFJNQVNFUlZFUiA9ICdSTUFTRVJWRVInLFxyXG4gIENMQUlNU1JPT1RVUkkgPSAnQ0xBSU1TUk9PVFVSSScsXHJcbiAgVVNFUlNFUlZFUiA9ICdVU0VSU0VSVkVSJyxcclxuICBXT1JLRkxPVyA9ICdXT1JLRkxPV1NFUlZFUidcclxufVxyXG4iXX0=