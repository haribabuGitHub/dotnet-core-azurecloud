
export const baseCodesPath = 'codestable/{codetable}/codes';
export const baseResourcePath = 'pages/{pageid}/resources';
export const baseGridStatePath = 'grids/{gridid}';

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
