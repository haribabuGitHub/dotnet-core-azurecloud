
export const baseCodesPath = 'codestable/{codetable}/codes';
export const baseResourcePath = 'resource/pages/{pageid}';
export const baseGridStatePath = 'resource/gridstate/{gridid}';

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
