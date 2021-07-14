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
                    styles: [":host{width:35%;padding:46px 0 20px 65px;overflow-y:auto}:host::-webkit-scrollbar{width:3px}:host::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}:host::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}:host .filesSummary{margin-top:30px}:host .header{display:flex;flex-direction:column}:host .header .uploadedLabel{letter-spacing:.26px;color:#000000DE;margin-bottom:4px}:host .header .successCount{font-size:12px;color:var(--darkGrey,#666)}:host .header .successCount span{font-weight:700}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy10cmFuc2FjdGlvbnMvZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFtQyxLQUFLLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDbEY7SUFBQTtRQU9XLGlCQUFZLEdBQUcsRUFBRSxDQUFDO0lBTzdCLENBQUM7Ozs7SUFKUSwyQ0FBUTs7O0lBQWYsY0FBbUIsQ0FBQzs7OztJQUViLDhDQUFXOzs7SUFBbEIsY0FBNEIsQ0FBQzs7Z0JBWjlCLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsa0JBQWtCO29CQUM1QixpYUFBZ0Q7O2lCQUVqRDs7OytCQUdFLEtBQUs7a0NBQ0wsS0FBSzs7SUFNUiwrQkFBQztDQUFBLEFBZEQsSUFjQztTQVRZLHdCQUF3Qjs7O0lBRW5DLGdEQUEyQjs7SUFDM0IsbURBQXlCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPdXRwdXQsIE9uQ2hhbmdlcywgRXZlbnRFbWl0dGVyLCBJbnB1dCB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10cmFuc2FjdGlvbnNcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10cmFuc2FjdGlvbnMuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQuc2Nzc1wiXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVHJhbnNhY3Rpb25zQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuXHJcbiAgQElucHV0KCkgZmlsZXNTdW1tYXJ5ID0gW107XHJcbiAgQElucHV0KCkgc3VjY2Vzc2Z1bENvdW50O1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7fVxyXG5cclxufVxyXG4iXX0=