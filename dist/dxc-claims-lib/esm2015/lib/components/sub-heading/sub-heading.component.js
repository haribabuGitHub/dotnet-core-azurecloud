/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/sub-heading/sub-heading.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from '@angular/core';
export class SubHeadingComponent {
    constructor() { }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
SubHeadingComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-sub-heading',
                template: "<div *ngIf=\"relationicon\" class=\"row ml-0 mr-0  pt-1 pb-1 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}}\r\n        {{relation}}\r\n    </h6>\r\n    <span class=\"mt-2\">\r\n        <mat-icon class=\"mat-icon material-icons notranslate mat-icon-no-color\" role=\"img\" aria-hidden=\"true\">\r\n            {{relationicon}}</mat-icon>\r\n    </span>\r\n    <h6 class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\"> {{subheading}}</h6>\r\n</div>\r\n<div *ngIf=\"!relationicon\" class=\"row ml-0 mr-0 pt-1 pb-2 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}} {{relation}}\r\n    </h6>\r\n</div>",
                styles: [".purple-text{font-size:2rem;color:#6f2c91}.codrelhdrbg{background:#d9d9d9}.codeRelMaparrow .mat-icon{position:relative;top:.3rem}"]
            }] }
];
/** @nocollapse */
SubHeadingComponent.ctorParameters = () => [];
SubHeadingComponent.propDecorators = {
    heading: [{ type: Input }],
    relation: [{ type: Input }],
    relationicon: [{ type: Input }],
    subheading: [{ type: Input }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic3ViLWhlYWRpbmcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zdWItaGVhZGluZy9zdWItaGVhZGluZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBK0MsTUFBTSxlQUFlLENBQUM7QUFPdEcsTUFBTSxPQUFPLG1CQUFtQjtJQU85QixnQkFBZ0IsQ0FBQzs7OztJQUVqQixRQUFRO0lBQ1IsQ0FBQzs7O1lBZkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSx3QkFBd0I7Z0JBQ2xDLCtxQ0FBMkM7O2FBRTVDOzs7OztzQkFHRSxLQUFLO3VCQUNMLEtBQUs7MkJBQ0wsS0FBSzt5QkFDTCxLQUFLOzs7O0lBSE4sc0NBQXlCOztJQUN6Qix1Q0FBMEI7O0lBQzFCLDJDQUE4Qjs7SUFDOUIseUNBQTRCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgVmlld0NoaWxkLCBFbGVtZW50UmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtc3ViLWhlYWRpbmcnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9zdWItaGVhZGluZy5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vc3ViLWhlYWRpbmcuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgU3ViSGVhZGluZ0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpIGhlYWRpbmc6IHN0cmluZztcclxuICBASW5wdXQoKSByZWxhdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlbGF0aW9uaWNvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHN1YmhlYWRpbmc6IHN0cmluZztcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=