export const baseCodesPath = 'codestable/{codetable}/codes';
export const baseResourcePath = 'pages/{pageid}/resources';
export const baseGridStatePath = 'grids/{gridid}/state';
export const baseUsersPath = 'users';
export const baseGroupsPath = 'groups';
export const tpacodemappingURL = 'generalsystemparameter/tpacodemappings';
export const tpacodemappingdeleteURL = 'generalsystemparameter/tpacodemapping/{tpaId}';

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
