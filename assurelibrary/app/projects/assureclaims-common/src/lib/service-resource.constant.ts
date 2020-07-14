
export const baseCodesPath = '/codestable/{codetable}/codes';
export const baseResourcePath = '/resource/pages/{pageid}';
export const baseGridStatePath = '/resource/gridstate/{gridid}';

export enum ServiceRequest {
  CLAIMSERVER = 'CLAIMSERVER',
  CODESERVER = 'CODESERVER',
  RESOURCESERVER = 'RESOURCESERVER',
  UTITILTYSERVER = 'UTITILTYSERVER',
  BASEAPISERVER = 'BASEAPISERVER'
}
