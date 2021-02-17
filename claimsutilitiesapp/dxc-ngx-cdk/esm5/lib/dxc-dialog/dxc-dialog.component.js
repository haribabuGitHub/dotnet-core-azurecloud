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
        var _this = this;
        this.utils = utils;
        this.overlay = true;
        this.isCloseVisible = true;
        this.closeTitle = 'Close';
        this.minimizeTitle = 'Minimize';
        this.maximizeTitle = 'Maximize';
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
        this.isMinimize = false;
        this.cdkDragDisabled = false;
        this.defaultInputs = new BehaviorSubject({
            overlay: true,
            isCloseVisible: true,
            padding: null,
            dragtop: '350px',
            dragleft: '200px'
        });
        this.cdkDragEnded = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            /** @type {?} */
            var element = event.source.getRootElement();
            /** @type {?} */
            var coordinate = element.getBoundingClientRect();
            /** @type {?} */
            var inputs = { dragtop: (300 + (coordinate.y)) + 'px', dragleft: (110 + (coordinate.x) + 'px') };
            _this.defaultInputs.next(tslib_1.__assign({}, _this.defaultInputs.getValue(), inputs));
            _this.className = "" + _this.getDynamicStyle(_this.defaultInputs.getValue());
        });
    }
    ;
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
    DxcDialogComponent.prototype.onMinimizeHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.isMinimize = true;
        this.cdkDragDisabled = true;
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcDialogComponent.prototype.onMaxmimizeHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.isMinimize = false;
        this.cdkDragDisabled = false;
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
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n    .minimizedialog{\n      position: absolute !important;\n      left: calc(100vw - ", ");\n      top: calc(100vh - ", ");\n      width: 12% !important;\n      z-index: 99999;\n    }\n    .dialog {\n        position: fixed;\n        z-index: 200;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 7px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .miniIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 32px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .maxIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 6px;\n              right: 6px;\n              svg {\n                cursor: pointer;\n                width: 28px;\n                height: 26px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "], ["\n    .minimizedialog{\n      position: absolute !important;\n      left: calc(100vw - ", ");\n      top: calc(100vh - ", ");\n      width: 12% !important;\n      z-index: 99999;\n    }\n    .dialog {\n        position: fixed;\n        z-index: 200;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 7px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .miniIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 32px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .maxIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 6px;\n              right: 6px;\n              svg {\n                cursor: pointer;\n                width: 28px;\n                height: 26px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "])), inputs.dragleft, inputs.dragtop, this.overlayStyle(inputs.overlay), inputs.isCloseVisible ? css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["min-height: 72px;"], ["min-height: 72px;"]))) : css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject([""], [""]))), this.utils.getPaddings(inputs.padding));
    };
    DxcDialogComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-dialog",
                    template: "<div class=\"dialog\">\r\n  <div class=\"backOverlay\" role=\"overlay\" (click)=\"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\">\r\n  </div>\r\n  <div class=\"container\" [class.minimizedialog]=\"isMinimize\" mat-dialog-title cdkDrag\r\n    cdkDragRootElement=\".cdk-overlay-pane\" (cdkDragEnded)=\"cdkDragEnded($event)\"\r\n    cdkDragBoundary=\".form-root-boundary\" [cdkDragDisabled]=\"cdkDragDisabled\" cdkDragHandle>\r\n    <div class=\"dialogContainer\">\r\n      <span *ngIf=\"!isMinimize\" role=\"link\" tabindex=\"0\" [attr.aria-label]=\"minimizeTitle\" class=\"miniIcon\"\r\n        [matTooltip]=\"minimizeTitle\" (click)=\"onMinimizeHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"black\" width=\"18px\" height=\"18px\">\r\n          <path d=\"M0 0h24v24H0V0z\" fill=\"none\" />\r\n          <path d=\"M6 19h12v2H6z\" /></svg>\r\n      </span>\r\n      <span *ngIf=\"isMinimize\" role=\"link\" tabindex=\"0\" [attr.aria-label]=\"maximizeTitle\" class=\"maxIcon\"\r\n        [matTooltip]=\"maximizeTitle\" (click)=\"onMaxmimizeHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"black\" width=\"18px\" height=\"18px\">\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          <path\r\n            d=\"M19 19H5V5h7V3H5c-1.11 0-2 .9-2 2v14c0 1.1.89 2 2 2h14c1.1 0 2-.9 2-2v-7h-2v7zM14 3v2h3.59l-9.83 9.83 1.41 1.41L19 6.41V10h2V3h-7z\" />\r\n          </svg>\r\n      </span>\r\n      <span role=\"link\" tabindex=\"0\" [attr.aria-label]=\"closeTitle\" class=\"closeIcon\" [matTooltip]=\"closeTitle\"\r\n        *ngIf=\"isCloseVisible\" (click)=\"onCloseHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\">\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\" />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n\r\n      <div class=\"content\" [hidden]=\"isMinimize\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
        minimizeTitle: [{ type: Input }],
        maximizeTitle: [{ type: Input }],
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
    DxcDialogComponent.prototype.minimizeTitle;
    /** @type {?} */
    DxcDialogComponent.prototype.maximizeTitle;
    /** @type {?} */
    DxcDialogComponent.prototype.padding;
    /** @type {?} */
    DxcDialogComponent.prototype.onCloseClick;
    /** @type {?} */
    DxcDialogComponent.prototype.onBackgroundClick;
    /** @type {?} */
    DxcDialogComponent.prototype.className;
    /** @type {?} */
    DxcDialogComponent.prototype.isMinimize;
    /** @type {?} */
    DxcDialogComponent.prototype.cdkDragDisabled;
    /** @type {?} */
    DxcDialogComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcDialogComponent.prototype.cdkDragEnded;
    /**
     * @type {?}
     * @private
     */
    DxcDialogComponent.prototype.utils;
    /* Skipping unhandled member: ;*/
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtZGlhbG9nL2R4Yy1kaWFsb2cuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBQ1gsWUFBWSxFQUViLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDO0lBNEJFLDRCQUFvQixLQUFlO1FBQW5DLGlCQUF3QztRQUFwQixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBdEIxQixZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3hCLG1CQUFjLEdBQVksSUFBSSxDQUFDO1FBQy9CLGVBQVUsR0FBRyxPQUFPLENBQUM7UUFDckIsa0JBQWEsR0FBRyxVQUFVLENBQUM7UUFDM0Isa0JBQWEsR0FBRyxVQUFVLENBQUM7UUFFMUIsaUJBQVksR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3ZDLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFHdEQsZUFBVSxHQUFHLEtBQUssQ0FBQztRQUNuQixvQkFBZSxHQUFHLEtBQUssQ0FBQztRQUV4QixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLE9BQU8sRUFBRSxJQUFJO1lBQ2IsY0FBYyxFQUFFLElBQUk7WUFDcEIsT0FBTyxFQUFFLElBQUk7WUFDYixPQUFPLEVBQUUsT0FBTztZQUNoQixRQUFRLEVBQUUsT0FBTztTQUNsQixDQUFDLENBQUM7UUFnQ0gsaUJBQVk7Ozs7UUFBRyxVQUFDLEtBQUs7O2dCQUNiLE9BQU8sR0FBRyxLQUFLLENBQUMsTUFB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QyxjQUFjLENBQUMsQ0FBQyxDQUFDLEdBQUcsOEZBQUEsbUJBQW1CLEtBQUMsQ0FBQyxDQUFDLEdBQUcsNkVBQUEsRUFBRSxJQUFBLEVBRXRELElBQUksQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsRUEyRTlDO0lBQ0osQ0FBQzs7Z0JBck1GLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsWUFBWTtvQkFDdEIsNHFFQUEwQztvQkFDMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDO2lCQUN0Qjs7OztnQkFOUSxRQUFROzs7MEJBUWQsS0FBSztpQ0FDTCxLQUFLOzZCQUNMLEtBQUs7Z0NBQ0wsS0FBSztnQ0FDTCxLQUFLOzBCQUNMLEtBQUs7K0JBQ0wsTUFBTTtvQ0FDTixNQUFNOzRCQUVOLFdBQVcsU0FBQyxPQUFPOztJQXVMdEIseUJBQUM7Q0FBQSxBQXRNRCxJQXNNQztTQWpNWSxrQkFBa0I7OztJQUM3QixxQ0FBaUM7O0lBQ2pDLDRDQUF3Qzs7SUFDeEMsd0NBQThCOztJQUM5QiwyQ0FBb0M7O0lBQ3BDLDJDQUFvQzs7SUFDcEMscUNBQXNCOztJQUN0QiwwQ0FBaUQ7O0lBQ2pELCtDQUFzRDs7SUFFdEQsdUNBQWdDOztJQUNoQyx3Q0FBbUI7O0lBQ25CLDZDQUF3Qjs7SUFFeEIsMkNBTUc7O0lBZ0NILDBDQU1DOzs7OztJQW5DVyxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRpYWxvZ1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWRpYWxvZy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRGlhbG9nQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSBvdmVybGF5OiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoKSBpc0Nsb3NlVmlzaWJsZTogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCkgY2xvc2VUaXRsZSA9ICdDbG9zZSc7XHJcbiAgQElucHV0KCkgbWluaW1pemVUaXRsZSA9ICdNaW5pbWl6ZSc7XHJcbiAgQElucHV0KCkgbWF4aW1pemVUaXRsZSA9ICdNYXhpbWl6ZSc7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBPdXRwdXQoKSBvbkNsb3NlQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgb25CYWNrZ3JvdW5kQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIGlzTWluaW1pemUgPSBmYWxzZTtcclxuICBjZGtEcmFnRGlzYWJsZWQgPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBvdmVybGF5OiB0cnVlLFxyXG4gICAgaXNDbG9zZVZpc2libGU6IHRydWUsXHJcbiAgICBwYWRkaW5nOiBudWxsLFxyXG4gICAgZHJhZ3RvcDogJzM1MHB4JyxcclxuICAgIGRyYWdsZWZ0OiAnMjAwcHgnXHJcbiAgfSk7XHJcbiAgO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykgeyB9XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsb3NlQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgb25NaW5pbWl6ZUhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLmlzTWluaW1pemUgPSB0cnVlO1xyXG4gICAgdGhpcy5jZGtEcmFnRGlzYWJsZWQgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgb25NYXhtaW1pemVIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5pc01pbmltaXplID0gZmFsc2U7XHJcbiAgICB0aGlzLmNka0RyYWdEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIH1cclxuICBjZGtEcmFnRW5kZWQgPSAoZXZlbnQpID0+IHtcclxuICAgIGNvbnN0IGVsZW1lbnQgPSBldmVudC5zb3VyY2UuZ2V0Um9vdEVsZW1lbnQoKTtcclxuICAgIGNvbnN0IGNvb3JkaW5hdGUgPSBlbGVtZW50LmdldEJvdW5kaW5nQ2xpZW50UmVjdCgpO1xyXG4gICAgY29uc3QgaW5wdXRzID0ge2RyYWd0b3A6ICgzMDAgKyAoY29vcmRpbmF0ZS55KSkgKydweCcsIGRyYWdsZWZ0OiAoMTEwICsgKGNvb3JkaW5hdGUueCkgKydweCcpfTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25CYWNrZ3JvdW5kQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmFja2dyb3VuZENsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgb3ZlcmxheVN0eWxlKG92ZXJsYXk6IGJvb2xlYW4pIHtcclxuICAgIGlmIChvdmVybGF5ID09PSB0cnVlKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogcmdiYSgwLCAwLCAwLCAwLjcpO1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gICAgZWxzZVxyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHRyYW5zcGFyZW50O1xyXG4gICAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgIC5taW5pbWl6ZWRpYWxvZ3tcclxuICAgICAgcG9zaXRpb246IGFic29sdXRlICFpbXBvcnRhbnQ7XHJcbiAgICAgIGxlZnQ6IGNhbGMoMTAwdncgLSAke2lucHV0cy5kcmFnbGVmdH0pO1xyXG4gICAgICB0b3A6IGNhbGMoMTAwdmggLSAke2lucHV0cy5kcmFndG9wfSk7XHJcbiAgICAgIHdpZHRoOiAxMiUgIWltcG9ydGFudDtcclxuICAgICAgei1pbmRleDogOTk5OTk7XHJcbiAgICB9XHJcbiAgICAuZGlhbG9nIHtcclxuICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgei1pbmRleDogMjAwO1xyXG4gICAgICAgIHJpZ2h0OiAwcHg7XHJcbiAgICAgICAgYm90dG9tOiAwcHg7XHJcbiAgICAgICAgdG9wOiAwcHg7XHJcbiAgICAgICAgbGVmdDogMHB4O1xyXG4gICAgICAgIC5iYWNrT3ZlcmxheSB7XHJcbiAgICAgICAgICB0b3A6IDA7XHJcbiAgICAgICAgICBsZWZ0OiAwO1xyXG4gICAgICAgICAgcmlnaHQ6IDA7XHJcbiAgICAgICAgICBib3R0b206IDA7XHJcbiAgICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgICAgJHt0aGlzLm92ZXJsYXlTdHlsZShpbnB1dHMub3ZlcmxheSl9XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5IDIyNW1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgIH1cclxuICAgICAgICAuY29udGFpbmVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgICBvdXRsaW5lOiBub25lO1xyXG4gICAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICAgIHRyYW5zaXRpb246IG9wYWNpdHkgMjI1bXMgY3ViaWMtYmV6aWVyKDAuNCwgMCwgMC4yLCAxKSAwbXM7XHJcbiAgICAgICAgICAuZGlhbG9nQ29udGFpbmVyIHtcclxuICAgICAgICAgICAgb3ZlcmZsb3c6IHVuc2V0O1xyXG4gICAgICAgICAgICBtYXgtd2lkdGg6IDgwJTtcclxuICAgICAgICAgICAgbWluLXdpZHRoOiA4MDBweDtcclxuICAgICAgICAgICAgJHtpbnB1dHMuaXNDbG9zZVZpc2libGUgPyBjc3NgbWluLWhlaWdodDogNzJweDtgIDogY3NzYGB9XHJcbiAgICAgICAgICAgIGJveC1zaGFkb3c6IHJnYmEoMCwgMCwgMCwgMC4yKSAwcHggMXB4IDNweDtcclxuICAgICAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgbWF4LWhlaWdodDogY2FsYygxMDAlIC0gOTZweCk7XHJcbiAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgICAgIG1hcmdpbjogNDhweDtcclxuICAgICAgICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICAgICAgICBvdmVyZmxvdy15OiBhdXRvO1xyXG4gICAgICAgICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIGNvbG9yOiByZ2JhKDAsIDAsIDAsIDAuODcpO1xyXG4gICAgICAgICAgICB0cmFuc2l0aW9uOiBib3gtc2hhZG93IDMwMG1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgICAuY2xvc2VJY29uIHtcclxuICAgICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICAgICAgICAgIHRvcDogNHB4O1xyXG4gICAgICAgICAgICAgIHJpZ2h0OiA3cHg7XHJcbiAgICAgICAgICAgICAgc3ZnIHtcclxuICAgICAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgICAgICAgIHdpZHRoOiAzNHB4O1xyXG4gICAgICAgICAgICAgICAgaGVpZ2h0OiAzNHB4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAubWluaUljb24ge1xyXG4gICAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgICAgICAgICAgICAgdG9wOiA0cHg7XHJcbiAgICAgICAgICAgICAgcmlnaHQ6IDMycHg7XHJcbiAgICAgICAgICAgICAgc3ZnIHtcclxuICAgICAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgICAgICAgIHdpZHRoOiAzNHB4O1xyXG4gICAgICAgICAgICAgICAgaGVpZ2h0OiAzNHB4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAubWF4SWNvbiB7XHJcbiAgICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICAgICAgICB0b3A6IDZweDtcclxuICAgICAgICAgICAgICByaWdodDogNnB4O1xyXG4gICAgICAgICAgICAgIHN2ZyB7XHJcbiAgICAgICAgICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgICAgICAgICAgICB3aWR0aDogMjhweDtcclxuICAgICAgICAgICAgICAgIGhlaWdodDogMjZweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgLmNvbnRlbnQge1xyXG4gICAgICAgICAgICAgIG92ZXJmbG93LXk6IGF1dG87XHJcbiAgICAgICAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgICAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZGFya0dyZXksICM2NjY2NjYpO1xyXG4gICAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICA6Oi13ZWJraXQtc2Nyb2xsYmFyIHtcclxuICAgICAgICAgICAgICAgIHdpZHRoOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIDo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgOjotd2Via2l0LXNjcm9sbGJhci10aHVtYiB7XHJcbiAgICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kYXJrR3JleSwgIzY2NjY2Nik7XHJcbiAgICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=