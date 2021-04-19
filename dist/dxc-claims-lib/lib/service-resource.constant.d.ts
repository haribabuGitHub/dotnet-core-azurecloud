export declare const baseCodesPath = "codestable/{codetable}/codes";
export declare const baseResourcePath = "pages/{pageid}/resources?format=all";
export declare const baseGridStatePath = "grids/{gridid}/state";
export declare const baseUsersPath = "users";
export declare const baseGroupsPath = "groups";
export declare const tpacodemappingURL = "generalsystemparameter/tpacodemappings";
export declare const tpacodemappingdeleteURL = "generalsystemparameter/tpacodemappings/{tpaId}";
export declare const scheduledateURL = "paymentparameter/scheduledates";
export declare const supplementalfieldsURL = "supplementaltables/grids/{gridId}/fields";
export declare const scheduledatedeleteURL = "paymentparameter/scheduledates/{scheduleId}";
export declare const financialkeyURL = "paymentparameter/financialkeys/{keyId}";
export declare const financialkeyControlDataURL = "paymentparameter/lineofbusiness/{lobId}/financialcriterias";
export declare const financialkeydeleteURL = "paymentparameter/financialkeys/{rowId}";
export declare const financiallistURL = "paymentparameter/financialkeys";
export declare const financialKeySetingURL = "paymentparameter/financialkeytypes/{financialkeytypeId}";
export declare const deductibleMappingURL = "lineofbusinesses/{lobCode}/deductibleReserveMappings";
export declare const deductibleMappingDeleteURL = "lineofbusinesses/{lobCode}/deductibleReserveMappings/{mappingRowId}";
export declare const scriptEditorRoute: {
    base: string;
    delete: string;
    get: string;
};
export declare const scriptEditorTemplateRoute: {
    base: string;
};
export declare const scriptModelsRoute: {
    base: string;
};
export declare const scriptServiceRoute: {
    base: string;
};
export declare const indexListUrl = "{formname}/{tablename}/indexes";
export declare const indexCreateUrl = "{formname}/{tablename}/indexes";
export declare const fieldListUrl = "{formname}/{tablename}/controls";
export declare const fieldCreateUrl = "{formname}/{tablename}/controls/{controlId}";
export declare enum ServiceRequest {
    CLAIMSERVER = "CLAIMSERVER",
    CODESERVER = "CODESERVER",
    ENTITYSERVER = "ENTITYSERVER",
    RESOURCESERVER = "RESOURCESERVER",
    UTITILTYSERVER = "UTITILTYSERVER",
    RMASERVER = "RMASERVER",
    CLAIMSROOTURI = "CLAIMSROOTURI",
    USERSERVER = "USERSERVER",
    WORKFLOW = "WORKFLOWSERVER"
}
