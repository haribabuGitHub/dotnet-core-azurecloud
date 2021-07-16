export declare const baseCodesPath = "codestable/{codetable}/codes";
export declare const baseResourcePath = "pages/{pageid}/resources";
export declare const baseGridStatePath = "grids/{gridid}/state";
export declare const baseUsersPath = "users";
export declare const baseGroupsPath = "groups";
export declare const tpacodemappingURL = "generalsystemparameter/tpacodemappings";
export declare const tpacodemappingdeleteURL = "generalsystemparameter/tpacodemappings/{tpaId}";
export declare enum ServiceRequest {
    CLAIMSERVER = "CLAIMSERVER",
    CODESERVER = "CODESERVER",
    ENTITYSERVER = "ENTITYSERVER",
    RESOURCESERVER = "RESOURCESERVER",
    UTITILTYSERVER = "UTITILTYSERVER",
    RMASERVER = "RMASERVER",
    CLAIMSROOTURI = "CLAIMSROOTURI",
    USERSERVER = "USERSERVER"
}
