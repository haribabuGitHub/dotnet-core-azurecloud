/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-dialog/dxc-dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, HostBinding, EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcDialogComponent = /** @class */ (function () {
    function DxcDialogComponent(utils) {
        this.utils = utils;
        this.overlay = true;
        this.isCloseVisible = true;
        this.closeTitle = 'Close';
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            overlay: true,
            isCloseVisible: true,
            padding: null
        });
    }
    /**
     * @return {?}
     */
    DxcDialogComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcDialogComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        /** @type {?} */
        var inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        function (result, item) {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(tslib_1.__assign({}, this.defaultInputs.getValue(), inputs));
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcDialogComponent.prototype.onCloseHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onCloseClick.emit($event);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcDialogComponent.prototype.onBackgroundClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onBackgroundClick.emit($event);
    };
    /**
     * @private
     * @param {?} overlay
     * @return {?}
     */
    DxcDialogComponent.prototype.overlayStyle = /**
     * @private
     * @param {?} overlay
     * @return {?}
     */
    function (overlay) {
        if (overlay === true) {
            return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n        background-color: rgba(0, 0, 0, 0.7);\n      "], ["\n        background-color: rgba(0, 0, 0, 0.7);\n      "])));
        }
        else
            return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n        background-color: transparent;\n      "], ["\n        background-color: transparent;\n      "])));
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcDialogComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 7px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "], ["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 7px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "])), this.overlayStyle(inputs.overlay), inputs.isCloseVisible ? css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["min-height: 72px;"], ["min-height: 72px;"]))) : css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject([""], [""]))), this.utils.getPaddings(inputs.padding));
    };
    DxcDialogComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-dialog",
                    template: "<div class=\"dialog\">\r\n  <div class=\"backOverlay\" role=\"overlay\" (click) = \"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\"></div>\r\n  <div class=\"container\">\r\n    <div class=\"dialogContainer\">\r\n      <span role=\"link\" tabindex=\"0\" [attr.aria-label]=\"closeTitle\" class=\"closeIcon\" [matTooltip]=\"closeTitle\"  *ngIf=\"isCloseVisible\" (click)=\"onCloseHandler($event)\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"24\"\r\n          height=\"24\"\r\n          viewBox=\"0 0 24 24\"\r\n        >\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n          />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n      <div class=\"content\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                    providers: [CssUtils]
                }] }
    ];
    /** @nocollapse */
    DxcDialogComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcDialogComponent.propDecorators = {
        overlay: [{ type: Input }],
        isCloseVisible: [{ type: Input }],
        closeTitle: [{ type: Input }],
        padding: [{ type: Input }],
        onCloseClick: [{ type: Output }],
        onBackgroundClick: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }]
    };
    return DxcDialogComponent;
}());
export { DxcDialogComponent };
if (false) {
    /** @type {?} */
    DxcDialogComponent.prototype.overlay;
    /** @type {?} */
    DxcDialogComponent.prototype.isCloseVisible;
    /** @type {?} */
    DxcDialogComponent.prototype.closeTitle;
    /** @type {?} */
    DxcDialogComponent.prototype.padding;
    /** @type {?} */
    DxcDialogComponent.prototype.onCloseClick;
    /** @type {?} */
    DxcDialogComponent.prototype.onBackgroundClick;
    /** @type {?} */
    DxcDialogComponent.prototype.className;
    /** @type {?} */
    DxcDialogComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcDialogComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtZGlhbG9nL2R4Yy1kaWFsb2cuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBQ1gsWUFBWSxFQUViLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDO0lBcUJFLDRCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQWYxQixZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3hCLG1CQUFjLEdBQVksSUFBSSxDQUFDO1FBQy9CLGVBQVUsR0FBRyxPQUFPLENBQUM7UUFFcEIsaUJBQVksR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3ZDLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFJdEQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxPQUFPLEVBQUUsSUFBSTtZQUNiLGNBQWMsRUFBRSxJQUFJO1lBQ3BCLE9BQU8sRUFBRSxJQUFJO1NBQ2QsQ0FBQyxDQUFDO0lBRW9DLENBQUM7Ozs7SUFFakMscUNBQVE7OztJQUFmO1FBQ0UsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sd0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7O1lBQ2pDLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsVUFBQyxNQUFNLEVBQUUsSUFBSTtZQUN0RCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEdBQUUsRUFBRSxDQUFDO1FBRU4sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLHNCQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEVBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sMkNBQWM7Ozs7SUFBckIsVUFBc0IsTUFBVztRQUMvQixJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUNqQyxDQUFDOzs7OztJQUVNLHFEQUF3Qjs7OztJQUEvQixVQUFnQyxNQUFXO1FBQ3pDLElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDdEMsQ0FBQzs7Ozs7O0lBRU8seUNBQVk7Ozs7O0lBQXBCLFVBQXFCLE9BQWdCO1FBQ25DLElBQUksT0FBTyxLQUFLLElBQUksRUFBRTtZQUNwQixPQUFPLEdBQUcsb0lBQUEseURBRVQsS0FBQztTQUNIOztZQUVDLE9BQU8sR0FBRyw2SEFBQSxrREFFVCxLQUFDO0lBQ04sQ0FBQzs7Ozs7SUFFRCw0Q0FBZTs7OztJQUFmLFVBQWdCLE1BQU07UUFDcEIsT0FBTyxHQUFHLDRpRkFBQSxnVUFlRixFQUFpQywrZEFlL0IsRUFBc0QseUVBRXRELEVBQXNDLG1uREFtRC9DLEtBcEVPLElBQUksQ0FBQyxZQUFZLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxFQWUvQixNQUFNLENBQUMsY0FBYyxDQUFDLENBQUMsQ0FBQyxHQUFHLDhGQUFBLG1CQUFtQixLQUFDLENBQUMsQ0FBQyxHQUFHLDZFQUFBLEVBQUUsSUFBQSxFQUV0RCxJQUFJLENBQUMsS0FBSyxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLEVBbUQ5QztJQUNKLENBQUM7O2dCQTlJRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLFlBQVk7b0JBQ3RCLHc4QkFBMEM7b0JBQzFDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQztpQkFDdEI7Ozs7Z0JBTlEsUUFBUTs7OzBCQVFkLEtBQUs7aUNBQ0wsS0FBSzs2QkFDTCxLQUFLOzBCQUNMLEtBQUs7K0JBQ0wsTUFBTTtvQ0FDTixNQUFNOzRCQUVOLFdBQVcsU0FBQyxPQUFPOztJQWtJdEIseUJBQUM7Q0FBQSxBQS9JRCxJQStJQztTQTFJWSxrQkFBa0I7OztJQUM3QixxQ0FBaUM7O0lBQ2pDLDRDQUF3Qzs7SUFDeEMsd0NBQThCOztJQUM5QixxQ0FBc0I7O0lBQ3RCLDBDQUFpRDs7SUFDakQsK0NBQXNEOztJQUV0RCx1Q0FBZ0M7O0lBRWhDLDJDQUlHOzs7OztJQUVTLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZGlhbG9nXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZGlhbG9nLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEaWFsb2dDb21wb25lbnQge1xyXG4gIEBJbnB1dCgpIG92ZXJsYXk6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoKSBjbG9zZVRpdGxlID0gJ0Nsb3NlJztcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQE91dHB1dCgpIG9uQ2xvc2VDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBvbkJhY2tncm91bmRDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgb3ZlcmxheTogdHJ1ZSxcclxuICAgIGlzQ2xvc2VWaXNpYmxlOiB0cnVlLFxyXG4gICAgcGFkZGluZzogbnVsbFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykgeyB9XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsb3NlQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQmFja2dyb3VuZENsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkJhY2tncm91bmRDbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIG92ZXJsYXlTdHlsZShvdmVybGF5OiBib29sZWFuKSB7XHJcbiAgICBpZiAob3ZlcmxheSA9PT0gdHJ1ZSkge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHJnYmEoMCwgMCwgMCwgMC43KTtcclxuICAgICAgYDtcclxuICAgIH1cclxuICAgIGVsc2VcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB0cmFuc3BhcmVudDtcclxuICAgICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5kaWFsb2cge1xyXG4gICAgICAgIHBvc2l0aW9uOiBmaXhlZDtcclxuICAgICAgICB6LWluZGV4OiAzMzAwO1xyXG4gICAgICAgIHJpZ2h0OiAwcHg7XHJcbiAgICAgICAgYm90dG9tOiAwcHg7XHJcbiAgICAgICAgdG9wOiAwcHg7XHJcbiAgICAgICAgbGVmdDogMHB4O1xyXG4gICAgICAgIC5iYWNrT3ZlcmxheSB7XHJcbiAgICAgICAgICB0b3A6IDA7XHJcbiAgICAgICAgICBsZWZ0OiAwO1xyXG4gICAgICAgICAgcmlnaHQ6IDA7XHJcbiAgICAgICAgICBib3R0b206IDA7XHJcbiAgICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgICAgJHt0aGlzLm92ZXJsYXlTdHlsZShpbnB1dHMub3ZlcmxheSl9XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5IDIyNW1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgIH1cclxuICAgICAgICAuY29udGFpbmVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgICBvdXRsaW5lOiBub25lO1xyXG4gICAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICAgIHRyYW5zaXRpb246IG9wYWNpdHkgMjI1bXMgY3ViaWMtYmV6aWVyKDAuNCwgMCwgMC4yLCAxKSAwbXM7XHJcbiAgICAgICAgICAuZGlhbG9nQ29udGFpbmVyIHtcclxuICAgICAgICAgICAgb3ZlcmZsb3c6IHVuc2V0O1xyXG4gICAgICAgICAgICBtYXgtd2lkdGg6IDgwJTtcclxuICAgICAgICAgICAgbWluLXdpZHRoOiA4MDBweDtcclxuICAgICAgICAgICAgJHtpbnB1dHMuaXNDbG9zZVZpc2libGUgPyBjc3NgbWluLWhlaWdodDogNzJweDtgIDogY3NzYGB9XHJcbiAgICAgICAgICAgIGJveC1zaGFkb3c6IHJnYmEoMCwgMCwgMCwgMC4yKSAwcHggMXB4IDNweDtcclxuICAgICAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgbWF4LWhlaWdodDogY2FsYygxMDAlIC0gOTZweCk7XHJcbiAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgICAgIG1hcmdpbjogNDhweDtcclxuICAgICAgICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICAgICAgICBvdmVyZmxvdy15OiBhdXRvO1xyXG4gICAgICAgICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIGNvbG9yOiByZ2JhKDAsIDAsIDAsIDAuODcpO1xyXG4gICAgICAgICAgICB0cmFuc2l0aW9uOiBib3gtc2hhZG93IDMwMG1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgICAuY2xvc2VJY29uIHtcclxuICAgICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICAgICAgICAgIHRvcDogNHB4O1xyXG4gICAgICAgICAgICAgIHJpZ2h0OiA3cHg7XHJcbiAgICAgICAgICAgICAgc3ZnIHtcclxuICAgICAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgICAgICAgIHdpZHRoOiAzNHB4O1xyXG4gICAgICAgICAgICAgICAgaGVpZ2h0OiAzNHB4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAuY29udGVudCB7XHJcbiAgICAgICAgICAgICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgICAgICAgICAgICAmOjotd2Via2l0LXNjcm9sbGJhciB7XHJcbiAgICAgICAgICAgICAgICB3aWR0aDogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10cmFjayB7XHJcbiAgICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpO1xyXG4gICAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10aHVtYiB7XHJcbiAgICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kYXJrR3JleSwgIzY2NjY2Nik7XHJcbiAgICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIDo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgICAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgOjotd2Via2l0LXNjcm9sbGJhci10cmFjayB7XHJcbiAgICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpO1xyXG4gICAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICA6Oi13ZWJraXQtc2Nyb2xsYmFyLXRodW1iIHtcclxuICAgICAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWRhcmtHcmV5LCAjNjY2NjY2KTtcclxuICAgICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==