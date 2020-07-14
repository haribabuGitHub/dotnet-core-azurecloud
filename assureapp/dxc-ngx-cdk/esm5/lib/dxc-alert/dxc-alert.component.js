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
import { colors } from "../variables";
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
                    template: "<div class=\"alert\" [ngClass]=\"{ modal: mode == 'modal' }\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    (click)=\"onCloseHandler($event)\"\r\n    [ngClass]=\"{ backVisible: mode == 'modal' }\"\r\n    *ngIf=\"mode == 'modal'\"\r\n  ></div>\r\n  <div\r\n    class=\"container\"\r\n    [ngClass]=\"{\r\n      infoHeader: type == 'info',\r\n      warningHeader: type == 'warning',\r\n      errorHeader: type == 'error',\r\n      confirmHeader: type == 'confirm'\r\n    }\"\r\n  >\r\n    <div class=\"alertHeader\">\r\n      <div *ngIf=\"type == 'info'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#4A90E2\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          INFORMATION\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'warning'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#FFD806\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path d=\"M1 21h22L12 2 1 21zm12-3h-2v-2h2v2zm0-4h-2v-4h2v4z\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          WARNING\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'error'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#EE2222\"\r\n          >\r\n            <path\r\n              d=\"M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          ERROR\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'confirm'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#7ED321\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          SUCCESS\r\n        </span>\r\n      </div>\r\n      <span *ngIf=\"inlineText\" class=\"spacer\"> - </span>\r\n      <div class=\"inlineContainer\">\r\n        <span *ngIf=\"inlineText\" class=\"inlineText\"> {{ inlineText }} </span>\r\n        <span\r\n          class=\"closeIcon\"\r\n          *ngIf=\"isCloseVisible || mode == 'modal'\"\r\n          (click)=\"onCloseHandler($event)\"\r\n          data-testId=\"closeIcon\"\r\n        >\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n          >\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div #contents class=\"contentContainer\">\r\n      <ng-content></ng-content>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                    providers: [CssUtils],
                    styles: [":host .alert{display:flex}:host .alert.modal{width:100%;height:100%;justify-content:center;align-items:center;top:0;left:0;position:fixed;z-index:312}:host .alert.modal .container{max-height:50vh;height:auto}:host .alert.modal .container .contentContainer.content{display:block;font:14px Open Sans;padding:4px 53px 20px;overflow:auto;height:calc(100% - 48px - 24px)}:host .alert.modal .container .contentContainer.content ::ng-deep span{display:block}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:transparent;transition:opacity 225ms cubic-bezier(.4,0,.2,1)}:host .backVisible{background-color:rgba(0,0,0,.7)}:host .container{outline:0;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);box-shadow:rgba(0,0,0,.2) 0 1px 3px;border-radius:4px;z-index:1}:host .container .alertHeader{max-height:100%;position:relative;color:rgba(0,0,0,.87);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);display:flex;align-items:center}:host .container .alertHeader .inlineContainer{padding-right:12px;display:flex;flex-grow:1;overflow:hidden;align-items:center}:host .container .alertHeader .headerLabel{display:flex;align-items:center}:host .container .alertHeader .headerLabel .icon{padding:12px;display:inline-flex;border-top-left-radius:4px;border-bottom-left-radius:4px}:host .container .alertHeader .headerLabel .mainLabel{padding:0 10px 0 0;font-weight:700}:host .container .alertHeader .closeIcon{display:flex;justify-content:flex-end}:host .container .alertHeader .closeIcon svg{cursor:pointer;width:20px;height:20px}:host .container .alertHeader .spacer{font:bolder 12px Open Sans;margin-right:10px}:host .container .alertHeader .inlineText{font:12px Open Sans;text-overflow:ellipsis;white-space:nowrap;overflow:hidden}:host .container .contentContainer:not(.content){display:none}:host .container .content{display:block;font:14px Open Sans;padding:4px 53px 20px}:host .infoHeader{background-color:var(--lightBlue,#cee0f5)}:host .warningHeader{background-color:var(--lightYellow,#fcf2bd)}:host .errorHeader{background-color:var(--lightPink,#f9cfcf)}:host .confirmHeader{background-color:var(--lightGreen,#dbf1c4)}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFsZXJ0LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYWxlcnQvZHhjLWFsZXJ0LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxXQUFXLEVBRVgsTUFBTSxFQUNOLFlBQVksRUFDWixTQUFTLEVBQ1QsVUFBVSxFQUVYLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxjQUFjLENBQUM7QUFFdEM7SUFnQ0UsMkJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBeEIxQixTQUFJLEdBQVcsTUFBTSxDQUFDO1FBQ3RCLFNBQUksR0FBVyxRQUFRLENBQUM7UUFLdkIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDNUMsbUJBQWMsR0FBRyxLQUFLLENBQUM7UUFHdkIsVUFBSyxHQUFHO1lBQ04sS0FBSyxFQUFFLE1BQU07WUFDYixNQUFNLEVBQUUsT0FBTztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFBVSxFQUFFLE9BQU87U0FDcEIsQ0FBQztRQUVGLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLFFBQVE7WUFDZCxNQUFNLEVBQUUsSUFBSTtZQUNaLElBQUksRUFBRSxNQUFNO1lBQ1osSUFBSSxFQUFFLFlBQVk7U0FDbkIsQ0FBQyxDQUFDO0lBRW1DLENBQUM7Ozs7SUFFaEMsb0NBQVE7OztJQUFmO1FBQ0UsSUFBSSxDQUFDLGNBQWMsR0FBRyxJQUFJLENBQUMsT0FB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SUFDSCxDQUFDOztnQkFuSEYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxXQUFXO29CQUNyQixza0lBQXlDO29CQUV6QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2lCQUN0Qjs7OztnQkFSUSxRQUFROzs7NEJBVWQsV0FBVyxTQUFDLE9BQU87dUJBQ25CLEtBQUs7dUJBQ0wsS0FBSzs2QkFDTCxLQUFLO3lCQUNMLEtBQUs7dUJBQ0wsS0FBSzswQkFFTCxNQUFNOzBCQUVOLFNBQVMsU0FBQyxVQUFVLEVBQUUsRUFBRSxNQUFNLEVBQUUsSUFBSSxFQUFFOztJQW9HekMsd0JBQUM7Q0FBQSxBQXBIRCxJQW9IQztTQTlHWSxpQkFBaUI7OztJQUM1QixzQ0FBZ0M7O0lBQ2hDLGlDQUErQjs7SUFDL0IsaUNBQWlDOztJQUNqQyx1Q0FBNEI7O0lBQzVCLG1DQUFxQjs7SUFDckIsaUNBQXNCOztJQUV0QixvQ0FBNEM7O0lBQzVDLDJDQUF1Qjs7SUFDdkIsb0NBQTZEOztJQUU3RCxrQ0FLRTs7SUFFRiwwQ0FLRzs7Ozs7SUFFUyxrQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBWaWV3Q2hpbGQsXHJcbiAgRWxlbWVudFJlZixcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29sb3JzIH0gZnJvbSBcIi4uL3ZhcmlhYmxlc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWFsZXJ0XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtYWxlcnQuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWFsZXJ0LmNvbXBvbmVudC5zY3NzXCJdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQWxlcnRDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASW5wdXQoKSB0eXBlOiBzdHJpbmcgPSBcImluZm9cIjtcclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmcgPSBcImlubGluZVwiO1xyXG4gIEBJbnB1dCgpIGlubGluZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsb3NlID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgaXNDbG9zZVZpc2libGUgPSBmYWxzZTtcclxuICBAVmlld0NoaWxkKFwiY29udGVudHNcIiwgeyBzdGF0aWM6IHRydWUgfSkgY29udGVudDogRWxlbWVudFJlZjtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI0MnB4XCIsXHJcbiAgICBtZWRpdW06IFwiMTIwcHhcIixcclxuICAgIGxhcmdlOiBcIjI0MHB4XCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwiaW5saW5lXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICB0eXBlOiBcImluZm9cIixcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzQ2xvc2VWaXNpYmxlID0gdGhpcy5vbkNsb3NlLm9ic2VydmVycy5sZW5ndGggPiAwO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5jb250YWluZXIge1xyXG4gICAgICBmb250LXNpemU6IDEycHg7XHJcbiAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgIGJveC1zaGFkb3c6IDBweCAzcHggNnB4ICMwMDAwMDAxMjtcclxuICAgICAgYm9yZGVyLXJhZGl1czogNHB4O1xyXG4gICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgei1pbmRleDogMzAwO1xyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyl9XHJcbiAgICAgIGN1cnNvcjogZGVmYXVsdDtcclxuICAgICAgJHtcclxuICAgICAgICBpbnB1dHMubW9kZSAmJiBpbnB1dHMubW9kZSA9PT0gXCJtb2RhbFwiXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IGNzc2BgXHJcbiAgICAgIH1cclxuICAgICAgJHt0aGlzLnNldEJhY2tncm91bmRDb2xvckJ5QWxlcnRUeXBlKGlucHV0cy50eXBlKX1cclxuICAgICAgfVxyXG5cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRCYWNrZ3JvdW5kQ29sb3JCeUFsZXJ0VHlwZSh0eXBlOiBzdHJpbmcpIHtcclxuICAgIHN3aXRjaCAodHlwZSkge1xyXG4gICAgICBjYXNlIFwiaW5mb1wiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAke2NvbG9ycy5saWdodEJsdWV9O1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGNhc2UgXCJjb25maXJtXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7Y29sb3JzLmxpZ2h0R3JlZW59O1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGNhc2UgXCJ3YXJuaW5nXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7Y29sb3JzLmxpZ2h0WWVsbG93fTtcclxuICAgICAgICBgO1xyXG4gICAgICBjYXNlIFwiZXJyb3JcIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHtjb2xvcnMubGlnaHRQaW5rfTtcclxuICAgICAgICBgO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAke2NvbG9ycy5saWdodFBpbmt9O1xyXG4gICAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbG9zZUhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbG9zZS5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0NoZWNrZWQoKSB7XHJcbiAgICBpZiAoXHJcbiAgICAgIHRoaXMuY29udGVudCAmJlxyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudCAmJlxyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5jaGlsZHJlbi5sZW5ndGggPiAwXHJcbiAgICApIHtcclxuICAgICAgdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQuY2xhc3NMaXN0LmFkZChcImNvbnRlbnRcIik7XHJcbiAgICAgIC8vIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LnBhcmVudEVsZW1lbnQuc2V0QXR0cmlidXRlKCdzdHlsZScsJ21pbi13aWR0aDogMzQ4cHg7IG1heC13aWR0aDogNTkwcHg7bWluLWhlaWdodDogOTJweDsnKTtcclxuXHJcbiAgICB9ZWxzZXtcclxuICAgICAgLy8gdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQucGFyZW50RWxlbWVudC5zZXRBdHRyaWJ1dGUoJ3N0eWxlJywnbWluLXdpZHRoOiA1OTBweDttYXgtd2lkdGg6IDgxMHB4O21pbi1oZWlnaHQ6IDQ4cHg7Jyk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==