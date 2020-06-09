/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-alert/dxc-alert.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding, Output, EventEmitter, ViewChild, ElementRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { colors } from "../variables.js";
var DxcAlertComponent = /** @class */ (function () {
    function DxcAlertComponent(utils) {
        this.utils = utils;
        this.type = "info";
        this.mode = "inline";
        this.onClose = new EventEmitter();
        this.isCloseVisible = false;
        this.sizes = {
            small: "42px",
            medium: "120px",
            large: "240px",
            fitContent: "unset"
        };
        this.defaultInputs = new BehaviorSubject({
            mode: "inline",
            margin: null,
            type: "info",
            size: "fitContent"
        });
    }
    /**
     * @return {?}
     */
    DxcAlertComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.isCloseVisible = this.onClose.observers.length > 0;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcAlertComponent.prototype.ngOnChanges = /**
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
     * @param {?} inputs
     * @return {?}
     */
    DxcAlertComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      .container {\n      font-size: 12px;\n      overflow: hidden;\n      box-shadow: 0px 3px 6px #00000012;\n      border-radius: 4px;\n      font-family: \"Open Sans\", sans-serif;\n      z-index: 300;\n      ", "\n      ", "\n      cursor: default;\n      ", "\n      ", "\n      }\n\n    "], ["\n      .container {\n      font-size: 12px;\n      overflow: hidden;\n      box-shadow: 0px 3px 6px #00000012;\n      border-radius: 4px;\n      font-family: \"Open Sans\", sans-serif;\n      z-index: 300;\n      ", "\n      ", "\n      cursor: default;\n      ",
            "\n      ", "\n      }\n\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), inputs.mode && inputs.mode === "modal"
            ? css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n              justify-content: center;\n              align-items: center;\n            "], ["\n              justify-content: center;\n              align-items: center;\n            "]))) : css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject([""], [""]))), this.setBackgroundColorByAlertType(inputs.type));
    };
    /**
     * @param {?} type
     * @return {?}
     */
    DxcAlertComponent.prototype.setBackgroundColorByAlertType = /**
     * @param {?} type
     * @return {?}
     */
    function (type) {
        switch (type) {
            case "info":
                return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightBlue);
            case "confirm":
                return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightGreen);
            case "warning":
                return css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightYellow);
            case "error":
                return css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightPink);
            default:
                return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightPink);
        }
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcAlertComponent.prototype.onCloseHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClose.emit($event);
    };
    /**
     * @return {?}
     */
    DxcAlertComponent.prototype.ngAfterViewChecked = /**
     * @return {?}
     */
    function () {
        if (this.content &&
            this.content.nativeElement &&
            this.content.nativeElement.children.length > 0) {
            this.content.nativeElement.classList.add("content");
            // this.content.nativeElement.parentElement.setAttribute('style','min-width: 348px; max-width: 590px;min-height: 92px;');
        }
        else {
            // this.content.nativeElement.parentElement.setAttribute('style','min-width: 590px;max-width: 810px;min-height: 48px;');
        }
    };
    DxcAlertComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-alert",
                    template: "<div class=\"alert\" [ngClass]=\"{ modal: mode == 'modal' }\" theme>\r\n  <div\r\n    class=\"backOverlay\"\r\n    (click)=\"onCloseHandler($event)\"\r\n    [ngClass]=\"{ backVisible: mode == 'modal' }\"\r\n    *ngIf=\"mode == 'modal'\"\r\n  ></div>\r\n  <div\r\n    class=\"container\"\r\n    [ngClass]=\"{\r\n      infoHeader: type == 'info',\r\n      warningHeader: type == 'warning',\r\n      errorHeader: type == 'error',\r\n      confirmHeader: type == 'confirm'\r\n    }\"\r\n  >\r\n    <div class=\"alertHeader\">\r\n      <div *ngIf=\"type == 'info'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#4A90E2\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          INFORMATION\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'warning'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#FFD806\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path d=\"M1 21h22L12 2 1 21zm12-3h-2v-2h2v2zm0-4h-2v-4h2v4z\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          WARNING\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'error'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#EE2222\"\r\n          >\r\n            <path\r\n              d=\"M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          ERROR\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'confirm'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#7ED321\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          SUCCESS\r\n        </span>\r\n      </div>\r\n      <span *ngIf=\"inlineText\" class=\"spacer\"> - </span>\r\n      <div class=\"inlineContainer\">\r\n        <span *ngIf=\"inlineText\" class=\"inlineText\"> {{ inlineText }} </span>\r\n        <span\r\n          class=\"closeIcon\"\r\n          *ngIf=\"isCloseVisible || mode == 'modal'\"\r\n          (click)=\"onCloseHandler($event)\"\r\n        >\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n          >\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div #contents class=\"contentContainer\">\r\n      <ng-content></ng-content>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                    providers: [CssUtils],
                    styles: [":host .alert{display:-webkit-box;display:flex}:host .alert.modal{width:100%;height:100%;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;top:0;left:0;position:fixed;z-index:312}:host .alert.modal .container{max-height:50vh;height:auto}:host .alert.modal .container .contentContainer.content{display:block;font:14px Open Sans;padding:4px 53px 20px;overflow:auto;height:calc(100% - 48px - 24px)}:host .alert.modal .container .contentContainer.content ::ng-deep span{display:block}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:transparent;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1)}:host .backVisible{background-color:rgba(0,0,0,.7)}:host .container{outline:0;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);box-shadow:rgba(0,0,0,.2) 0 1px 3px;border-radius:4px;z-index:1}:host .container .alertHeader{max-height:100%;position:relative;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .container .alertHeader .inlineContainer{padding-right:12px;display:-webkit-box;display:flex;-webkit-box-flex:1;flex-grow:1;overflow:hidden;-webkit-box-align:center;align-items:center}:host .container .alertHeader .headerLabel{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .container .alertHeader .headerLabel .icon{padding:12px;display:-webkit-inline-box;display:inline-flex;border-top-left-radius:4px;border-bottom-left-radius:4px}:host .container .alertHeader .headerLabel .mainLabel{padding:0 10px 0 0}:host .container .alertHeader .closeIcon{display:-webkit-box;display:flex;-webkit-box-pack:end;justify-content:flex-end}:host .container .alertHeader .closeIcon svg{cursor:pointer;width:20px;height:20px}:host .container .alertHeader .spacer{font:bolder 12px Open Sans;margin-right:10px}:host .container .alertHeader .inlineText{font:12px Open Sans;text-overflow:ellipsis;white-space:nowrap;overflow:hidden}:host .container .contentContainer:not(.content){display:none}:host .container .content{display:block;font:14px Open Sans;padding:4px 53px 20px}:host .infoHeader{background-color:var(--lightBlue)}:host .warningHeader{background-color:var(--lightYellow)}:host .errorHeader{background-color:var(--lightPink)}:host .confirmHeader{background-color:var(--lightGreen)}"]
                }] }
    ];
    /** @nocollapse */
    DxcAlertComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcAlertComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        type: [{ type: Input }],
        mode: [{ type: Input }],
        inlineText: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        onClose: [{ type: Output }],
        content: [{ type: ViewChild, args: ["contents", { static: true },] }]
    };
    return DxcAlertComponent;
}());
export { DxcAlertComponent };
if (false) {
    /** @type {?} */
    DxcAlertComponent.prototype.className;
    /** @type {?} */
    DxcAlertComponent.prototype.type;
    /** @type {?} */
    DxcAlertComponent.prototype.mode;
    /** @type {?} */
    DxcAlertComponent.prototype.inlineText;
    /** @type {?} */
    DxcAlertComponent.prototype.margin;
    /** @type {?} */
    DxcAlertComponent.prototype.size;
    /** @type {?} */
    DxcAlertComponent.prototype.onClose;
    /** @type {?} */
    DxcAlertComponent.prototype.isCloseVisible;
    /** @type {?} */
    DxcAlertComponent.prototype.content;
    /** @type {?} */
    DxcAlertComponent.prototype.sizes;
    /** @type {?} */
    DxcAlertComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcAlertComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFsZXJ0LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYWxlcnQvZHhjLWFsZXJ0LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxXQUFXLEVBRVgsTUFBTSxFQUNOLFlBQVksRUFDWixTQUFTLEVBQ1QsVUFBVSxFQUVYLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUV6QztJQWdDRSwyQkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUF4QjFCLFNBQUksR0FBVyxNQUFNLENBQUM7UUFDdEIsU0FBSSxHQUFXLFFBQVEsQ0FBQztRQUt2QixZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUM1QyxtQkFBYyxHQUFHLEtBQUssQ0FBQztRQUd2QixVQUFLLEdBQUc7WUFDTixLQUFLLEVBQUUsTUFBTTtZQUNiLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVBQUUsT0FBTztTQUNwQixDQUFDO1FBRUYsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxJQUFJLEVBQUUsUUFBUTtZQUNkLE1BQU0sRUFBRSxJQUFJO1lBQ1osSUFBSSxFQUFFLE1BQU07WUFDWixJQUFJLEVBQUUsWUFBWTtTQUNuQixDQUFDLENBQUM7SUFFbUMsQ0FBQzs7OztJQUVoQyxvQ0FBUTs7O0lBQWY7UUFDRSxJQUFJLENBQUMsY0FBYyxHQUFHLElBQUksQ0FBQyxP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SDtJQUNILENBQUM7O2dCQW5IRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLFdBQVc7b0JBQ3JCLHFpSUFBeUM7b0JBRXpDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7aUJBQ3RCOzs7O2dCQVJRLFFBQVE7Ozs0QkFVZCxXQUFXLFNBQUMsT0FBTzt1QkFDbkIsS0FBSzt1QkFDTCxLQUFLOzZCQUNMLEtBQUs7eUJBQ0wsS0FBSzt1QkFDTCxLQUFLOzBCQUVMLE1BQU07MEJBRU4sU0FBUyxTQUFDLFVBQVUsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7O0lBb0d6Qyx3QkFBQztDQUFBLEFBcEhELElBb0hDO1NBOUdZLGlCQUFpQjs7O0lBQzVCLHNDQUFnQzs7SUFDaEMsaUNBQStCOztJQUMvQixpQ0FBaUM7O0lBQ2pDLHVDQUE0Qjs7SUFDNUIsbUNBQXFCOztJQUNyQixpQ0FBc0I7O0lBRXRCLG9DQUE0Qzs7SUFDNUMsMkNBQXVCOztJQUN2QixvQ0FBNkQ7O0lBRTdELGtDQUtFOztJQUVGLDBDQUtHOzs7OztJQUVTLGtDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFZpZXdDaGlsZCxcclxuICBFbGVtZW50UmVmLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBjb2xvcnMgfSBmcm9tIFwiLi4vdmFyaWFibGVzLmpzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtYWxlcnRcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1hbGVydC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtYWxlcnQuY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNBbGVydENvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBJbnB1dCgpIHR5cGU6IHN0cmluZyA9IFwiaW5mb1wiO1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZyA9IFwiaW5saW5lXCI7XHJcbiAgQElucHV0KCkgaW5saW5lVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xvc2UgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBpc0Nsb3NlVmlzaWJsZSA9IGZhbHNlO1xyXG4gIEBWaWV3Q2hpbGQoXCJjb250ZW50c1wiLCB7IHN0YXRpYzogdHJ1ZSB9KSBjb250ZW50OiBFbGVtZW50UmVmO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIxMjBweFwiLFxyXG4gICAgbGFyZ2U6IFwiMjQwcHhcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbW9kZTogXCJpbmxpbmVcIixcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHR5cGU6IFwiaW5mb1wiLFxyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCJcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNDbG9zZVZpc2libGUgPSB0aGlzLm9uQ2xvc2Uub2JzZXJ2ZXJzLmxlbmd0aCA+IDA7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgLmNvbnRhaW5lciB7XHJcbiAgICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgYm94LXNoYWRvdzogMHB4IDNweCA2cHggIzAwMDAwMDEyO1xyXG4gICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgIGZvbnQtZmFtaWx5OiBcIk9wZW4gU2Fuc1wiLCBzYW5zLXNlcmlmO1xyXG4gICAgICB6LWluZGV4OiAzMDA7XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKX1cclxuICAgICAgY3Vyc29yOiBkZWZhdWx0O1xyXG4gICAgICAke1xyXG4gICAgICAgIGlucHV0cy5tb2RlICYmIGlucHV0cy5tb2RlID09PSBcIm1vZGFsXCJcclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogY3NzYGBcclxuICAgICAgfVxyXG4gICAgICAke3RoaXMuc2V0QmFja2dyb3VuZENvbG9yQnlBbGVydFR5cGUoaW5wdXRzLnR5cGUpfVxyXG4gICAgICB9XHJcblxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldEJhY2tncm91bmRDb2xvckJ5QWxlcnRUeXBlKHR5cGU6IHN0cmluZykge1xyXG4gICAgc3dpdGNoICh0eXBlKSB7XHJcbiAgICAgIGNhc2UgXCJpbmZvXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7Y29sb3JzLmxpZ2h0Qmx1ZX07XHJcbiAgICAgICAgYDtcclxuICAgICAgY2FzZSBcImNvbmZpcm1cIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHtjb2xvcnMubGlnaHRHcmVlbn07XHJcbiAgICAgICAgYDtcclxuICAgICAgY2FzZSBcIndhcm5pbmdcIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHtjb2xvcnMubGlnaHRZZWxsb3d9O1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGNhc2UgXCJlcnJvclwiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAke2NvbG9ycy5saWdodFBpbmt9O1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7Y29sb3JzLmxpZ2h0UGlua307XHJcbiAgICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsb3NlLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpIHtcclxuICAgIGlmIChcclxuICAgICAgdGhpcy5jb250ZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LmNoaWxkcmVuLmxlbmd0aCA+IDBcclxuICAgICkge1xyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5jbGFzc0xpc3QuYWRkKFwiY29udGVudFwiKTtcclxuICAgICAgLy8gdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQucGFyZW50RWxlbWVudC5zZXRBdHRyaWJ1dGUoJ3N0eWxlJywnbWluLXdpZHRoOiAzNDhweDsgbWF4LXdpZHRoOiA1OTBweDttaW4taGVpZ2h0OiA5MnB4OycpO1xyXG5cclxuICAgIH1lbHNle1xyXG4gICAgICAvLyB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5wYXJlbnRFbGVtZW50LnNldEF0dHJpYnV0ZSgnc3R5bGUnLCdtaW4td2lkdGg6IDU5MHB4O21heC13aWR0aDogODEwcHg7bWluLWhlaWdodDogNDhweDsnKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19