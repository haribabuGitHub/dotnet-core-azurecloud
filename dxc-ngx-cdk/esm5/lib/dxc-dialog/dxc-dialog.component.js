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
     * @param {?} inputs
     * @return {?}
     */
    DxcDialogComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 20px;\n              right: 20px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "], ["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ",
            "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 20px;\n              right: 20px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "])), inputs.overlay
            ? css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n                background-color: rgba(0, 0, 0, 0.7);\n              "], ["\n                background-color: rgba(0, 0, 0, 0.7);\n              "]))) : css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n                background-color: transparent;\n              "], ["\n                background-color: transparent;\n              "]))), inputs.isCloseVisible ? css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["min-height: 72px;"], ["min-height: 72px;"]))) : css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject([""], [""]))), this.utils.getPaddings(inputs.padding));
    };
    DxcDialogComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-dialog",
                    template: "<div theme class=\"dialog\">\r\n  <div class=\"backOverlay\" (click) = \"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\"></div>\r\n  <div class=\"container\">\r\n    <div class=\"dialogContainer\">\r\n      <span class=\"closeIcon\" *ngIf=\"isCloseVisible\" (click) = \"onCloseHandler($event)\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"24\"\r\n          height=\"24\"\r\n          viewBox=\"0 0 24 24\"\r\n        >\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n          />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n      <div class=\"content\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWRpYWxvZy9keGMtZGlhbG9nLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sV0FBVyxFQUNYLFlBQVksRUFFYixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQztJQW9CRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFYekIsaUJBQVksR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3ZDLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFJdEQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxPQUFPLEVBQUUsSUFBSTtZQUNiLGNBQWMsRUFBRSxJQUFJO1lBQ3BCLE9BQU8sRUFBRSxJQUFJO1NBQ2QsQ0FBQyxDQUFDO0lBRW1DLENBQUM7Ozs7SUFFaEMscUNBQVE7OztJQUFmO1FBQ0UsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sd0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7O1lBQ2pDLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsVUFBQyxNQUFNLEVBQUUsSUFBSTtZQUN0RCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEdBQUUsRUFBRSxDQUFDO1FBRU4sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLHNCQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEVBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sMkNBQWM7Ozs7SUFBckIsVUFBc0IsTUFBVztRQUMvQixJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUNqQyxDQUFDOzs7OztJQUVNLHFEQUF3Qjs7OztJQUEvQixVQUFnQyxNQUFXO1FBQ3pDLElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDdEMsQ0FBQzs7Ozs7SUFFRCw0Q0FBZTs7OztJQUFmLFVBQWdCLE1BQU07UUFDcEIsT0FBTyxHQUFHLG1nRkFBQSxnVUFlRjtZQU1HLCtkQWVELEVBQXNELHlFQUV0RCxFQUFzQywwa0RBbUQvQyxLQTFFTyxNQUFNLENBQUMsT0FBTztZQUNkLENBQUMsQ0FBQyxHQUFHLG9KQUFBLHlFQUVGLEtBQ0gsQ0FBQyxDQUFDLEdBQUcsNklBQUEsa0VBRUYsSUFBQSxFQWVELE1BQU0sQ0FBQyxjQUFjLENBQUMsQ0FBQyxDQUFDLEdBQUcsOEZBQUEsbUJBQW1CLEtBQUMsQ0FBQyxDQUFDLEdBQUcsNkVBQUEsRUFBRSxJQUFBLEVBRXRELElBQUksQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsRUFtRDlDO0lBQ0osQ0FBQzs7Z0JBdklGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsWUFBWTtvQkFDdEIsbzJCQUEwQztvQkFDMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDO2lCQUN0Qjs7OztnQkFOUSxRQUFROzs7MEJBUWQsS0FBSztpQ0FDTCxLQUFLOzBCQUNMLEtBQUs7K0JBQ0wsTUFBTTtvQ0FDTixNQUFNOzRCQUVOLFdBQVcsU0FBQyxPQUFPOztJQTRIdEIseUJBQUM7Q0FBQSxBQXhJRCxJQXdJQztTQW5JWSxrQkFBa0I7OztJQUM3QixxQ0FBMEI7O0lBQzFCLDRDQUFpQzs7SUFDakMscUNBQXNCOztJQUN0QiwwQ0FBaUQ7O0lBQ2pELCtDQUFzRDs7SUFFdEQsdUNBQWdDOztJQUVoQywyQ0FJRzs7Ozs7SUFFUyxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRpYWxvZ1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWRpYWxvZy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRGlhbG9nQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSBvdmVybGF5OiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuICBAT3V0cHV0KCkgb25DbG9zZUNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIG9uQmFja2dyb3VuZENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBvdmVybGF5OiB0cnVlLFxyXG4gICAgaXNDbG9zZVZpc2libGU6IHRydWUsXHJcbiAgICBwYWRkaW5nOiBudWxsXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG5cclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbG9zZUhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbG9zZUNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkJhY2tncm91bmRDbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25CYWNrZ3JvdW5kQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgLmRpYWxvZyB7XHJcbiAgICAgICAgcG9zaXRpb246IGZpeGVkO1xyXG4gICAgICAgIHotaW5kZXg6IDMzMDA7XHJcbiAgICAgICAgcmlnaHQ6IDBweDtcclxuICAgICAgICBib3R0b206IDBweDtcclxuICAgICAgICB0b3A6IDBweDtcclxuICAgICAgICBsZWZ0OiAwcHg7XHJcbiAgICAgICAgLmJhY2tPdmVybGF5IHtcclxuICAgICAgICAgIHRvcDogMDtcclxuICAgICAgICAgIGxlZnQ6IDA7XHJcbiAgICAgICAgICByaWdodDogMDtcclxuICAgICAgICAgIGJvdHRvbTogMDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBmaXhlZDtcclxuICAgICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgICAke2lucHV0cy5vdmVybGF5XHJcbiAgICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogcmdiYSgwLCAwLCAwLCAwLjcpO1xyXG4gICAgICAgICAgICAgIGBcclxuICAgICAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB0cmFuc3BhcmVudDtcclxuICAgICAgICAgICAgICBgfVxyXG4gICAgICAgICAgdHJhbnNpdGlvbjogb3BhY2l0eSAyMjVtcyBjdWJpYy1iZXppZXIoMC40LCAwLCAwLjIsIDEpIDBtcztcclxuICAgICAgICB9XHJcbiAgICAgICAgLmNvbnRhaW5lciB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgaGVpZ2h0OiAxMDAlO1xyXG4gICAgICAgICAgb3V0bGluZTogbm9uZTtcclxuICAgICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5IDIyNW1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgICAgLmRpYWxvZ0NvbnRhaW5lciB7XHJcbiAgICAgICAgICAgIG92ZXJmbG93OiB1bnNldDtcclxuICAgICAgICAgICAgbWF4LXdpZHRoOiA4MCU7XHJcbiAgICAgICAgICAgIG1pbi13aWR0aDogODAwcHg7XHJcbiAgICAgICAgICAgICR7aW5wdXRzLmlzQ2xvc2VWaXNpYmxlID8gY3NzYG1pbi1oZWlnaHQ6IDcycHg7YCA6IGNzc2BgfVxyXG4gICAgICAgICAgICBib3gtc2hhZG93OiByZ2JhKDAsIDAsIDAsIDAuMikgMHB4IDFweCAzcHg7XHJcbiAgICAgICAgICAgICR7dGhpcy51dGlscy5nZXRQYWRkaW5ncyhpbnB1dHMucGFkZGluZyl9XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAgIG1heC1oZWlnaHQ6IGNhbGMoMTAwJSAtIDk2cHgpO1xyXG4gICAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAgICBtYXJnaW46IDQ4cHg7XHJcbiAgICAgICAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuICAgICAgICAgICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgICBjb2xvcjogcmdiYSgwLCAwLCAwLCAwLjg3KTtcclxuICAgICAgICAgICAgdHJhbnNpdGlvbjogYm94LXNoYWRvdyAzMDBtcyBjdWJpYy1iZXppZXIoMC40LCAwLCAwLjIsIDEpIDBtcztcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0td2hpdGUpO1xyXG4gICAgICAgICAgICAuY2xvc2VJY29uIHtcclxuICAgICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICAgICAgICAgIHRvcDogMjBweDtcclxuICAgICAgICAgICAgICByaWdodDogMjBweDtcclxuICAgICAgICAgICAgICBzdmcge1xyXG4gICAgICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgICAgICAgd2lkdGg6IDM0cHg7XHJcbiAgICAgICAgICAgICAgICBoZWlnaHQ6IDM0cHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIC5jb250ZW50IHtcclxuICAgICAgICAgICAgICBvdmVyZmxvdy15OiBhdXRvO1xyXG4gICAgICAgICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyIHtcclxuICAgICAgICAgICAgICAgIHdpZHRoOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRyYWNrIHtcclxuICAgICAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSk7XHJcbiAgICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRodW1iIHtcclxuICAgICAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWRhcmtHcmV5KTtcclxuICAgICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgOjotd2Via2l0LXNjcm9sbGJhciB7XHJcbiAgICAgICAgICAgICAgICB3aWR0aDogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICA6Oi13ZWJraXQtc2Nyb2xsYmFyLXRyYWNrIHtcclxuICAgICAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSk7XHJcbiAgICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIDo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZGFya0dyZXkpO1xyXG4gICAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19