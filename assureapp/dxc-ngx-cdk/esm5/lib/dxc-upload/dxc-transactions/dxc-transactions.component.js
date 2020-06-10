/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-transactions/dxc-transactions.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from "@angular/core";
var DxcTransactionsComponent = /** @class */ (function () {
    function DxcTransactionsComponent() {
        this.filesSummary = [];
    }
    /**
     * @return {?}
     */
    DxcTransactionsComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () { };
    /**
     * @return {?}
     */
    DxcTransactionsComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () { };
    DxcTransactionsComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-transactions",
                    template: "<div class=\"header\">\r\n  <span class=\"uploadedLabel\">Files uploaded</span>\r\n  <span class=\"successCount\"\r\n    ><span>{{ successfulCount }}</span> documents uploaded in total</span\r\n  >\r\n</div>\r\n<div *ngFor=\"let file of filesSummary; index as i\" class=\"filesSummary\">\r\n  <dxc-transaction  matTooltip=\"{{file.errorMessage}}\" [file]=\"file\" id=\"i\"></dxc-transaction>\r\n</div>\r\n",
                    styles: [":host{width:35%;padding:46px 0 20px 65px;overflow-y:auto}:host::-webkit-scrollbar{width:3px}:host::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}:host::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}:host .filesSummary{margin-top:30px}:host .header{display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column}:host .header .uploadedLabel{letter-spacing:.26px;color:#000000DE;margin-bottom:4px}:host .header .successCount{font-size:12px;color:var(--darkGrey)}:host .header .successCount span{font-weight:700}"]
                }] }
    ];
    DxcTransactionsComponent.propDecorators = {
        filesSummary: [{ type: Input }],
        successfulCount: [{ type: Input }]
    };
    return DxcTransactionsComponent;
}());
export { DxcTransactionsComponent };
if (false) {
    /** @type {?} */
    DxcTransactionsComponent.prototype.filesSummary;
    /** @type {?} */
    DxcTransactionsComponent.prototype.successfulCount;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtdHJhbnNhY3Rpb25zL2R4Yy10cmFuc2FjdGlvbnMuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBbUMsS0FBSyxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ2xGO0lBQUE7UUFPVyxpQkFBWSxHQUFHLEVBQUUsQ0FBQztJQU83QixDQUFDOzs7O0lBSlEsMkNBQVE7OztJQUFmLGNBQW1CLENBQUM7Ozs7SUFFYiw4Q0FBVzs7O0lBQWxCLGNBQTRCLENBQUM7O2dCQVo5QixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGtCQUFrQjtvQkFDNUIsaWFBQWdEOztpQkFFakQ7OzsrQkFHRSxLQUFLO2tDQUNMLEtBQUs7O0lBTVIsK0JBQUM7Q0FBQSxBQWRELElBY0M7U0FUWSx3QkFBd0I7OztJQUVuQyxnREFBMkI7O0lBQzNCLG1EQUF5QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT3V0cHV0LCBPbkNoYW5nZXMsIEV2ZW50RW1pdHRlciwgSW5wdXQgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdHJhbnNhY3Rpb25zXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdHJhbnNhY3Rpb25zLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy10cmFuc2FjdGlvbnMuY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RyYW5zYWN0aW9uc0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcblxyXG4gIEBJbnB1dCgpIGZpbGVzU3VtbWFyeSA9IFtdO1xyXG4gIEBJbnB1dCgpIHN1Y2Nlc3NmdWxDb3VudDtcclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge31cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCk6IHZvaWQge31cclxuXHJcbn1cclxuIl19