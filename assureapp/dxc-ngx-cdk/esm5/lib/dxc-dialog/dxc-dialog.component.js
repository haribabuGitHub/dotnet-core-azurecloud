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
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 20px;\n              right: 20px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "], ["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 20px;\n              right: 20px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "])), this.overlayStyle(inputs.overlay), inputs.isCloseVisible ? css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["min-height: 72px;"], ["min-height: 72px;"]))) : css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject([""], [""]))), this.utils.getPaddings(inputs.padding));
    };
    DxcDialogComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-dialog",
                    template: "<div class=\"dialog\">\r\n  <div class=\"backOverlay\" role=\"overlay\" (click) = \"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\"></div>\r\n  <div class=\"container\">\r\n    <div class=\"dialogContainer\">\r\n      <span class=\"closeIcon\" role=\"closeIcon\" *ngIf=\"isCloseVisible\" (click) = \"onCloseHandler($event)\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"24\"\r\n          height=\"24\"\r\n          viewBox=\"0 0 24 24\"\r\n        >\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n          />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n      <div class=\"content\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWRpYWxvZy9keGMtZGlhbG9nLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sV0FBVyxFQUNYLFlBQVksRUFFYixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQztJQW9CRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFkMUIsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN4QixtQkFBYyxHQUFZLElBQUksQ0FBQztRQUU5QixpQkFBWSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDdkMsc0JBQWlCLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUl0RCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLE9BQU8sRUFBRSxJQUFJO1lBQ2IsY0FBYyxFQUFFLElBQUk7WUFDcEIsT0FBTyxFQUFFLElBQUk7U0FDZCxDQUFDLENBQUM7SUFFbUMsQ0FBQzs7OztJQUVoQyxxQ0FBUTs7O0lBQWY7UUFDRSxJQUFJLENBQUMsU0FBUyxHQUFHLEtBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFHLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFTSx3Q0FBVzs7OztJQUFsQixVQUFtQixPQUFzQjs7WUFDakMsTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTTs7Ozs7UUFBQyxVQUFDLE1BQU0sRUFBRSxJQUFJO1lBQ3RELE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUMsWUFBWSxDQUFDO1lBQzFDLE9BQU8sTUFBTSxDQUFDO1FBQ2hCLENBQUMsR0FBRSxFQUFFLENBQUM7UUFFTixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksc0JBQU0sSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsRUFBSyxNQUFNLEVBQUcsQ0FBQztRQUN6RSxJQUFJLENBQUMsU0FBUyxHQUFHLEtBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFHLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFTSwyQ0FBYzs7OztJQUFyQixVQUFzQixNQUFXO1FBQy9CLElBQUksQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2pDLENBQUM7Ozs7O0lBRU0scURBQXdCOzs7O0lBQS9CLFVBQWdDLE1BQVc7UUFDekMsSUFBSSxDQUFDLGlCQUFpQixDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUN0QyxDQUFDOzs7Ozs7SUFFTyx5Q0FBWTs7Ozs7SUFBcEIsVUFBcUIsT0FBZTtRQUNsQyxJQUFHLE9BQU8sS0FBSyxJQUFJLEVBQUM7WUFDbEIsT0FBTyxHQUFHLG9JQUFBLHlEQUVULEtBQUM7U0FDSDs7WUFFQyxPQUFPLEdBQUcsNkhBQUEsa0RBRVQsS0FBQztJQUNOLENBQUM7Ozs7O0lBRUQsNENBQWU7Ozs7SUFBZixVQUFnQixNQUFNO1FBQ3BCLE9BQU8sR0FBRyw4aUZBQUEsZ1VBZUYsRUFBaUMsK2RBZS9CLEVBQXNELHlFQUV0RCxFQUFzQyxxbkRBbUQvQyxLQXBFTyxJQUFJLENBQUMsWUFBWSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsRUFlL0IsTUFBTSxDQUFDLGNBQWMsQ0FBQyxDQUFDLENBQUMsR0FBRyw4RkFBQSxtQkFBbUIsS0FBQyxDQUFDLENBQUMsR0FBRyw2RUFBQSxFQUFFLElBQUEsRUFFdEQsSUFBSSxDQUFDLEtBQUssQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxFQW1EOUM7SUFDSixDQUFDOztnQkE3SUYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxZQUFZO29CQUN0QixrNEJBQTBDO29CQUMxQyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7aUJBQ3RCOzs7O2dCQU5RLFFBQVE7OzswQkFRZCxLQUFLO2lDQUNMLEtBQUs7MEJBQ0wsS0FBSzsrQkFDTCxNQUFNO29DQUNOLE1BQU07NEJBRU4sV0FBVyxTQUFDLE9BQU87O0lBa0l0Qix5QkFBQztDQUFBLEFBOUlELElBOElDO1NBeklZLGtCQUFrQjs7O0lBQzdCLHFDQUFpQzs7SUFDakMsNENBQXdDOztJQUN4QyxxQ0FBc0I7O0lBQ3RCLDBDQUFpRDs7SUFDakQsK0NBQXNEOztJQUV0RCx1Q0FBZ0M7O0lBRWhDLDJDQUlHOzs7OztJQUVTLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZGlhbG9nXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZGlhbG9nLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEaWFsb2dDb21wb25lbnQge1xyXG4gIEBJbnB1dCgpIG92ZXJsYXk6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQE91dHB1dCgpIG9uQ2xvc2VDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBvbkJhY2tncm91bmRDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgb3ZlcmxheTogdHJ1ZSxcclxuICAgIGlzQ2xvc2VWaXNpYmxlOiB0cnVlLFxyXG4gICAgcGFkZGluZzogbnVsbFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xvc2VIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xvc2VDbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25CYWNrZ3JvdW5kQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmFja2dyb3VuZENsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgb3ZlcmxheVN0eWxlKG92ZXJsYXk6Ym9vbGVhbil7XHJcbiAgICBpZihvdmVybGF5ID09PSB0cnVlKXtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiByZ2JhKDAsIDAsIDAsIDAuNyk7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgICBlbHNlIFxyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHRyYW5zcGFyZW50O1xyXG4gICAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgLmRpYWxvZyB7XHJcbiAgICAgICAgcG9zaXRpb246IGZpeGVkO1xyXG4gICAgICAgIHotaW5kZXg6IDMzMDA7XHJcbiAgICAgICAgcmlnaHQ6IDBweDtcclxuICAgICAgICBib3R0b206IDBweDtcclxuICAgICAgICB0b3A6IDBweDtcclxuICAgICAgICBsZWZ0OiAwcHg7XHJcbiAgICAgICAgLmJhY2tPdmVybGF5IHtcclxuICAgICAgICAgIHRvcDogMDtcclxuICAgICAgICAgIGxlZnQ6IDA7XHJcbiAgICAgICAgICByaWdodDogMDtcclxuICAgICAgICAgIGJvdHRvbTogMDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBmaXhlZDtcclxuICAgICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgICAke3RoaXMub3ZlcmxheVN0eWxlKGlucHV0cy5vdmVybGF5KX1cclxuICAgICAgICAgIHRyYW5zaXRpb246IG9wYWNpdHkgMjI1bXMgY3ViaWMtYmV6aWVyKDAuNCwgMCwgMC4yLCAxKSAwbXM7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5jb250YWluZXIge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgICAgIG91dGxpbmU6IG5vbmU7XHJcbiAgICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgICAgdHJhbnNpdGlvbjogb3BhY2l0eSAyMjVtcyBjdWJpYy1iZXppZXIoMC40LCAwLCAwLjIsIDEpIDBtcztcclxuICAgICAgICAgIC5kaWFsb2dDb250YWluZXIge1xyXG4gICAgICAgICAgICBvdmVyZmxvdzogdW5zZXQ7XHJcbiAgICAgICAgICAgIG1heC13aWR0aDogODAlO1xyXG4gICAgICAgICAgICBtaW4td2lkdGg6IDgwMHB4O1xyXG4gICAgICAgICAgICAke2lucHV0cy5pc0Nsb3NlVmlzaWJsZSA/IGNzc2BtaW4taGVpZ2h0OiA3MnB4O2AgOiBjc3NgYH1cclxuICAgICAgICAgICAgYm94LXNoYWRvdzogcmdiYSgwLCAwLCAwLCAwLjIpIDBweCAxcHggM3B4O1xyXG4gICAgICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgICBtYXgtaGVpZ2h0OiBjYWxjKDEwMCUgLSA5NnB4KTtcclxuICAgICAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICAgICAgbWFyZ2luOiA0OHB4O1xyXG4gICAgICAgICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XHJcbiAgICAgICAgICAgIG92ZXJmbG93LXk6IGF1dG87XHJcbiAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDRweDtcclxuICAgICAgICAgICAgY29sb3I6IHJnYmEoMCwgMCwgMCwgMC44Nyk7XHJcbiAgICAgICAgICAgIHRyYW5zaXRpb246IGJveC1zaGFkb3cgMzAwbXMgY3ViaWMtYmV6aWVyKDAuNCwgMCwgMC4yLCAxKSAwbXM7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICAgIC5jbG9zZUljb24ge1xyXG4gICAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgICAgICAgICAgICAgdG9wOiAyMHB4O1xyXG4gICAgICAgICAgICAgIHJpZ2h0OiAyMHB4O1xyXG4gICAgICAgICAgICAgIHN2ZyB7XHJcbiAgICAgICAgICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgICAgICAgICAgICB3aWR0aDogMzRweDtcclxuICAgICAgICAgICAgICAgIGhlaWdodDogMzRweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgLmNvbnRlbnQge1xyXG4gICAgICAgICAgICAgIG92ZXJmbG93LXk6IGF1dG87XHJcbiAgICAgICAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgICAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZGFya0dyZXksICM2NjY2NjYpO1xyXG4gICAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICA6Oi13ZWJraXQtc2Nyb2xsYmFyIHtcclxuICAgICAgICAgICAgICAgIHdpZHRoOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIDo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgOjotd2Via2l0LXNjcm9sbGJhci10aHVtYiB7XHJcbiAgICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kYXJrR3JleSwgIzY2NjY2Nik7XHJcbiAgICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=