/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/sub-heading/sub-heading.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from '@angular/core';
var SubHeadingComponent = /** @class */ (function () {
    function SubHeadingComponent() {
    }
    /**
     * @return {?}
     */
    SubHeadingComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    SubHeadingComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-sub-heading',
                    template: "<div *ngIf=\"relationicon\" class=\"row ml-0 mr-0  pt-1 pb-1 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}}\r\n        {{relation}}\r\n    </h6>\r\n    <span class=\"mt-2\">\r\n        <mat-icon class=\"mat-icon material-icons notranslate mat-icon-no-color\" role=\"img\" aria-hidden=\"true\">\r\n            {{relationicon}}</mat-icon>\r\n    </span>\r\n    <h6 class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\"> {{subheading}}</h6>\r\n</div>\r\n<div *ngIf=\"!relationicon\" class=\"row ml-0 mr-0 pt-1 pb-2 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}} {{relation}}\r\n    </h6>\r\n</div>",
                    styles: [".purple-text{font-size:2rem;color:#6f2c91}.codrelhdrbg{background:#d9d9d9}.codeRelMaparrow .mat-icon{position:relative;top:.3rem}"]
                }] }
    ];
    /** @nocollapse */
    SubHeadingComponent.ctorParameters = function () { return []; };
    SubHeadingComponent.propDecorators = {
        heading: [{ type: Input }],
        relation: [{ type: Input }],
        relationicon: [{ type: Input }],
        subheading: [{ type: Input }]
    };
    return SubHeadingComponent;
}());
export { SubHeadingComponent };
if (false) {
    /** @type {?} */
    SubHeadingComponent.prototype.heading;
    /** @type {?} */
    SubHeadingComponent.prototype.relation;
    /** @type {?} */
    SubHeadingComponent.prototype.relationicon;
    /** @type {?} */
    SubHeadingComponent.prototype.subheading;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic3ViLWhlYWRpbmcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zdWItaGVhZGluZy9zdWItaGVhZGluZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBK0MsTUFBTSxlQUFlLENBQUM7QUFFdEc7SUFZRTtJQUFnQixDQUFDOzs7O0lBRWpCLHNDQUFROzs7SUFBUjtJQUNBLENBQUM7O2dCQWZGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsd0JBQXdCO29CQUNsQywrcUNBQTJDOztpQkFFNUM7Ozs7OzBCQUdFLEtBQUs7MkJBQ0wsS0FBSzsrQkFDTCxLQUFLOzZCQUNMLEtBQUs7O0lBT1IsMEJBQUM7Q0FBQSxBQWpCRCxJQWlCQztTQVpZLG1CQUFtQjs7O0lBRTlCLHNDQUF5Qjs7SUFDekIsdUNBQTBCOztJQUMxQiwyQ0FBOEI7O0lBQzlCLHlDQUE0QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgRWxlbWVudFJlZiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLXN1Yi1oZWFkaW5nJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vc3ViLWhlYWRpbmcuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3N1Yi1oZWFkaW5nLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFN1YkhlYWRpbmdDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG5cclxuICBASW5wdXQoKSBoZWFkaW5nOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcmVsYXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSByZWxhdGlvbmljb246IHN0cmluZztcclxuICBASW5wdXQoKSBzdWJoZWFkaW5nOiBzdHJpbmc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbn1cclxuIl19