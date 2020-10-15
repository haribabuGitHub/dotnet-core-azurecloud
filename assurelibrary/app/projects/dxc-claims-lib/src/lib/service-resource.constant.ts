export const baseCodesPath = 'codestable/{codetable}/codes';
export const baseResourcePath = 'pages/{pageid}/resources?format=all';
export const baseGridStatePath = 'grids/{gridid}/state';
export const baseUsersPath = 'users';
export const baseGroupsPath = 'groups';
export const tpacodemappingURL = 'generalsystemparameter/tpacodemappings';
export const tpacodemappingdeleteURL = 'generalsystemparameter/tpacodemappings/{tpaId}';
export const scheduledateURL = 'paymentparameter/scheduledate';
export const scheduledatedeleteURL = 'paymentparameter/scheduledate/{scheduleId}';
export const financialkeyURL = 'paymentparameter/financialkey';
export const financialkeyControlDataURL = 'paymentparameter/financialkey/financialData/{lobId}';
export const financialkeydeleteURL = 'paymentparameter/financialkey/{rowid}';
export const financiallistURL = 'paymentparameter/financialkeys';

export enum ServiceRequest {
  CLAIMSERVER = 'CLAIMSERVER',
  CODESERVER = 'CODESERVER',
  ENTITYSERVER = 'ENTITYSERVER',
  RESOURCESERVER = 'RESOURCESERVER',
  UTITILTYSERVER = 'UTITILTYSERVER',
  RMASERVER = 'RMASERVER',
  CLAIMSROOTURI = 'CLAIMSROOTURI',
  USERSERVER = 'USERSERVER'
}
