/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-transactions/dxc-transactions.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from "@angular/core";
export class DxcTransactionsComponent {
    constructor() {
        this.filesSummary = [];
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @return {?}
     */
    ngOnChanges() { }
}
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
if (false) {
    /** @type {?} */
    DxcTransactionsComponent.prototype.filesSummary;
    /** @type {?} */
    DxcTransactionsComponent.prototype.successfulCount;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtdHJhbnNhY3Rpb25zL2R4Yy10cmFuc2FjdGlvbnMuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBbUMsS0FBSyxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBTWxGLE1BQU0sT0FBTyx3QkFBd0I7SUFMckM7UUFPVyxpQkFBWSxHQUFHLEVBQUUsQ0FBQztJQU83QixDQUFDOzs7O0lBSlEsUUFBUSxLQUFJLENBQUM7Ozs7SUFFYixXQUFXLEtBQVUsQ0FBQzs7O1lBWjlCLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsa0JBQWtCO2dCQUM1QixpYUFBZ0Q7O2FBRWpEOzs7MkJBR0UsS0FBSzs4QkFDTCxLQUFLOzs7O0lBRE4sZ0RBQTJCOztJQUMzQixtREFBeUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE91dHB1dCwgT25DaGFuZ2VzLCBFdmVudEVtaXR0ZXIsIElucHV0IH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXRyYW5zYWN0aW9uc1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtdHJhbnNhY3Rpb25zLmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUcmFuc2FjdGlvbnNDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG5cclxuICBASW5wdXQoKSBmaWxlc1N1bW1hcnkgPSBbXTtcclxuICBASW5wdXQoKSBzdWNjZXNzZnVsQ291bnQ7XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHt9XHJcblxyXG59XHJcbiJdfQ==