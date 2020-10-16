export declare const baseCodesPath = "codestable/{codetable}/codes";
export declare const baseResourcePath = "pages/{pageid}/resources?format=all";
export declare const baseGridStatePath = "grids/{gridid}/state";
export declare const baseUsersPath = "users";
export declare const baseGroupsPath = "groups";
export declare const tpacodemappingURL = "generalsystemparameter/tpacodemappings";
export declare const tpacodemappingdeleteURL = "generalsystemparameter/tpacodemappings/{tpaId}";
export declare const scheduledateURL = "paymentparameter/scheduledate";
export declare const scheduledatedeleteURL = "paymentparameter/scheduledate/{scheduleId}";
export declare const financialkeyURL = "paymentparameter/financialkey";
export declare const financialkeyControlDataURL = "paymentparameter/financialkey/financialData/{lobId}";
export declare const financialkeydeleteURL = "paymentparameter/financialkey/{rowid}";
export declare const financiallistURL = "paymentparameter/financialkeys";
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
