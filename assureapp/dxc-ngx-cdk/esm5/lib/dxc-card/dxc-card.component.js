/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-card/dxc-card.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, HostBinding, ViewChild, ElementRef, EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcCardComponent = /** @class */ (function () {
    function DxcCardComponent(utils) {
        this.utils = utils;
        this.onClick = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            imageSrc: null,
            imagePosition: "before",
            imagePadding: null,
            imageCover: false,
            imageBgColor: "black",
            outlined: false,
            theme: "light",
            margin: null,
            linkHref: null
        });
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcCardComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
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
     * @return {?}
     */
    DxcCardComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @return {?}
     */
    DxcCardComponent.prototype.ngAfterContentChecked = /**
     * @return {?}
     */
    function () {
        if (this.content &&
            this.content.nativeElement &&
            this.content.nativeElement.children.length > 0) {
            this.content.nativeElement.classList.add("childComponents");
            this.content.nativeElement.parentElement.classList.add("hasChildren");
        }
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcCardComponent.prototype.onClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClick.emit($event);
    };
    /**
     * @param {?} theme
     * @param {?} href
     * @param {?} outlined
     * @return {?}
     */
    DxcCardComponent.prototype.applyTheme = /**
     * @param {?} theme
     * @param {?} href
     * @param {?} outlined
     * @return {?}
     */
    function (theme, href, outlined) {
        if (theme === "dark") {
            return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n        mat-card {\n          background-color: var(--black, black);\n          color: white;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--black, black);\n          color: white;\n          ",
                "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0), !outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
        }
        else if (theme === "medium") {
            return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n        mat-card {\n          background-color: var(--lightBlack, #212121);\n          color: white;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--lightBlack, #212121);\n          color: white;\n          ",
                "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0), !outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
        }
        else {
            return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n        mat-card {\n          background-color: var(--white, white);\n          color: black;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid black 2px;\n          color: black;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--white, white);\n          color: black;\n          ",
                "\n        }\n\n        mat-card.outlined {\n          border: solid black 2px;\n          color: black;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0), !outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
        }
    };
    /**
     * @param {?} href
     * @return {?}
     */
    DxcCardComponent.prototype.getCursor = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        if (this.onClick.observers.length > 0 || href) {
            return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n        cursor: pointer;\n      "], ["\n        cursor: pointer;\n      "])));
        }
        else {
            return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject([""], [""])));
        }
    };
    /**
     * @param {?} href
     * @return {?}
     */
    DxcCardComponent.prototype.getBorderOnHover = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        if (this.onClick.observers.length > 0 || href) {
            return css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n        border-color: var(--yellow, #FFED00);\n      "], ["\n        border-color: var(--yellow, #FFED00);\n      "])));
        }
        else {
            return css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject([""], [""])));
        }
    };
    /**
     * @param {?} href
     * @return {?}
     */
    DxcCardComponent.prototype.getShadowDepthOnHover = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        if (this.onClick.observers.length > 0 || href) {
            return "2";
        }
        else {
            return "1";
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcCardComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_10 || (templateObject_10 = tslib_1.__makeTemplateObject(["\n      display: inline-flex;\n      mat-card {\n        ", "\n        ", "\n        font-size: 14px;\n        display: inline-flex;\n        width: 400px;\n        height: 220px;\n        padding: 0px;\n        .content {\n          overflow: hidden;\n          width: 260px;\n        }\n        img {\n          height: 100%;\n          ", "\n          ", ";\n        }\n\n        .imageContainer {\n          display: inline-flex;\n          background-color: ", ";\n          ", "\n          ", "\n        }\n      }\n\n      mat-card.after {\n        flex-direction: row-reverse;\n        align-items: stretch;\n      }\n\n      mat-card.before {\n        flex-direction: row;\n        align-items: stretch;\n      }\n\n      mat-card.above {\n        flex-direction: column;\n        align-items: center;\n      }\n\n      mat-card.below {\n        flex-direction: column-reverse;\n        align-items: center;\n      }\n\n      mat-card.before {\n        .imageContainer {\n          img {\n            border-top-left-radius: 4px;\n            border-bottom-left-radius: 4px;\n          }\n          border-top-left-radius: 4px;\n          border-bottom-left-radius: 4px;\n        }\n      }\n\n      mat-card.after {\n        .imageContainer {\n          img {\n            border-top-right-radius: 4px;\n            border-bottom-right-radius: 4px;\n          }\n          border-top-right-radius: 4px;\n          border-bottom-right-radius: 4px;\n        }\n      }\n\n      ", "\n    "], ["\n      display: inline-flex;\n      mat-card {\n        ", "\n        ", "\n        font-size: 14px;\n        display: inline-flex;\n        width: 400px;\n        height: 220px;\n        padding: 0px;\n        .content {\n          overflow: hidden;\n          width: 260px;\n        }\n        img {\n          height: 100%;\n          ", "\n          ", ";\n        }\n\n        .imageContainer {\n          display: inline-flex;\n          background-color: ", ";\n          ", "\n          ", "\n        }\n      }\n\n      mat-card.after {\n        flex-direction: row-reverse;\n        align-items: stretch;\n      }\n\n      mat-card.before {\n        flex-direction: row;\n        align-items: stretch;\n      }\n\n      mat-card.above {\n        flex-direction: column;\n        align-items: center;\n      }\n\n      mat-card.below {\n        flex-direction: column-reverse;\n        align-items: center;\n      }\n\n      mat-card.before {\n        .imageContainer {\n          img {\n            border-top-left-radius: 4px;\n            border-bottom-left-radius: 4px;\n          }\n          border-top-left-radius: 4px;\n          border-bottom-left-radius: 4px;\n        }\n      }\n\n      mat-card.after {\n        .imageContainer {\n          img {\n            border-top-right-radius: 4px;\n            border-bottom-right-radius: 4px;\n          }\n          border-top-right-radius: 4px;\n          border-bottom-right-radius: 4px;\n        }\n      }\n\n      ", "\n    "])), this.utils.getMargins(inputs.margin), this.getCursor(inputs.linkHref), this.utils.calculateWidthWithSize("140px", inputs.imagePadding), inputs.imageCover ? css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["object-fit: cover"], ["object-fit: cover"]))) : css(templateObject_9 || (templateObject_9 = tslib_1.__makeTemplateObject(["object-fit: contain"], ["object-fit: contain"]))), inputs.imageBgColor, this.utils.calculateWidthWithSize("140px", inputs.imagePadding), this.utils.getPaddings(inputs.imagePadding), this.applyTheme(inputs.theme, inputs.linkHref, inputs.outlined));
    };
    DxcCardComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-card",
                    template: "<mat-card\r\n  (click)=\"onClickHandler($event)\"\r\n  [ngClass]=\"[\r\n    outlined ? 'outlined' : '',\r\n    imagePosition === 'before'\r\n      ? 'before'\r\n      : imagePosition === 'after'\r\n      ? 'after'\r\n      : 'before'\r\n  ]\"\r\n>\r\n  <div class=\"imageContainer\">\r\n    <img *ngIf=\"imageSrc\" src=\"{{ imageSrc }}\" />\r\n  </div>\r\n  <div class=\"content\" #content>\r\n    <ng-content></ng-content>\r\n  </div>\r\n</mat-card>\r\n",
                    providers: [CssUtils]
                }] }
    ];
    /** @nocollapse */
    DxcCardComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcCardComponent.propDecorators = {
        imageSrc: [{ type: Input }],
        imagePosition: [{ type: Input }],
        imagePadding: [{ type: Input }],
        imageCover: [{ type: Input }],
        imageBgColor: [{ type: Input }],
        outlined: [{ type: Input }],
        theme: [{ type: Input }],
        margin: [{ type: Input }],
        linkHref: [{ type: Input }],
        onClick: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }],
        content: [{ type: ViewChild, args: ["content", { static: false },] }]
    };
    return DxcCardComponent;
}());
export { DxcCardComponent };
if (false) {
    /** @type {?} */
    DxcCardComponent.prototype.imageSrc;
    /** @type {?} */
    DxcCardComponent.prototype.imagePosition;
    /** @type {?} */
    DxcCardComponent.prototype.imagePadding;
    /** @type {?} */
    DxcCardComponent.prototype.imageCover;
    /** @type {?} */
    DxcCardComponent.prototype.imageBgColor;
    /** @type {?} */
    DxcCardComponent.prototype.outlined;
    /** @type {?} */
    DxcCardComponent.prototype.theme;
    /** @type {?} */
    DxcCardComponent.prototype.margin;
    /** @type {?} */
    DxcCardComponent.prototype.linkHref;
    /** @type {?} */
    DxcCardComponent.prototype.onClick;
    /** @type {?} */
    DxcCardComponent.prototype.className;
    /** @type {?} */
    DxcCardComponent.prototype.isLight;
    /** @type {?} */
    DxcCardComponent.prototype.isDark;
    /** @type {?} */
    DxcCardComponent.prototype.content;
    /** @type {?} */
    DxcCardComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcCardComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8, templateObject_9, templateObject_10;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNhcmQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWNhcmQvZHhjLWNhcmQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBQ1gsU0FBUyxFQUNULFVBQVUsRUFDVixZQUFZLEVBRWIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEM7SUFzREUsMEJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBckN6QixZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUdoQixZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFJbkQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxRQUFRLEVBQUUsSUFBSTtZQUNkLGFBQWEsRUFBRSxRQUFRO1lBQ3ZCLFlBQVksRUFBRSxJQUFJO1lBQ2xCLFVBQVUsRUFBRSxLQUFLO1lBQ2pCLFlBQVksRUFBRSxPQUFPO1lBQ3JCLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxNQUFNLEVBQUUsSUFBSTtZQUNaLFFBQVEsRUFBRSxJQUFJO1NBQ2YsQ0FBQyxDQUFDO0lBbUJtQyxDQUFDOzs7OztJQWpCaEMsc0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7UUFDdkMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztZQUNyQixJQUFJLENBQUMsTUFBTSxHQUFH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RixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLFVBQVU7b0JBQ3BCLGtkQUF3QztvQkFFeEMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDO2lCQUN0Qjs7OztnQkFQUSxRQUFROzs7MkJBU2QsS0FBSztnQ0FDTCxLQUFLOytCQUNMLEtBQUs7NkJBQ0wsS0FBSzsrQkFDTCxLQUFLOzJCQUNMLEtBQUs7d0JBQ0wsS0FBSzt5QkFDTCxLQUFLOzJCQUNMLEtBQUs7MEJBRUwsTUFBTTs0QkFFTixXQUFXLFNBQUMsT0FBTzswQkFDbkIsV0FBVyxTQUFDLGFBQWE7eUJBQ3pCLFdBQVcsU0FBQyxZQUFZOzBCQUV4QixTQUFTLFNBQUMsU0FBUyxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7SUF5T3pDLHVCQUFDO0NBQUEsQUFoUUQsSUFnUUM7U0ExUFksZ0JBQWdCOzs7SUFDM0Isb0NBQTBCOztJQUMxQix5Q0FBK0I7O0lBQy9CLHdDQUEyQjs7SUFDM0Isc0NBQTZCOztJQUM3Qix3Q0FBOEI7O0lBQzlCLG9DQUEyQjs7SUFDM0IsaUNBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLG9DQUEwQjs7SUFFMUIsbUNBQTRDOztJQUU1QyxxQ0FBZ0M7O0lBQ2hDLG1DQUFvRDs7SUFDcEQsa0NBQW1EOztJQUVuRCxtQ0FBNkQ7O0lBRTdELHlDQVVHOzs7OztJQW1CUyxpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFZpZXdDaGlsZCxcclxuICBFbGVtZW50UmVmLFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1jYXJkXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtY2FyZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW10sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNDYXJkQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBpbWFnZVNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGltYWdlUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBpbWFnZVBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKSBpbWFnZUNvdmVyOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGltYWdlQmdDb2xvcjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG91dGxpbmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgbGlua0hyZWY6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJjb250ZW50XCIsIHsgc3RhdGljOiBmYWxzZSB9KSBjb250ZW50OiBFbGVtZW50UmVmO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGltYWdlU3JjOiBudWxsLFxyXG4gICAgaW1hZ2VQb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIGltYWdlUGFkZGluZzogbnVsbCxcclxuICAgIGltYWdlQ292ZXI6IGZhbHNlLFxyXG4gICAgaW1hZ2VCZ0NvbG9yOiBcImJsYWNrXCIsXHJcbiAgICBvdXRsaW5lZDogZmFsc2UsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgbGlua0hyZWY6IG51bGxcclxuICB9KTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlckNvbnRlbnRDaGVja2VkKCkge1xyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLmNvbnRlbnQgJiZcclxuICAgICAgdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQgJiZcclxuICAgICAgdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQuY2hpbGRyZW4ubGVuZ3RoID4gMFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LmNsYXNzTGlzdC5hZGQoXCJjaGlsZENvbXBvbmVudHNcIik7XHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LnBhcmVudEVsZW1lbnQuY2xhc3NMaXN0LmFkZChcImhhc0NoaWxkcmVuXCIpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgYXBwbHlUaGVtZSh0aGVtZSwgaHJlZiwgb3V0bGluZWQpIHtcclxuICAgIGlmICh0aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBtYXQtY2FyZCB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIilcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdygwKX1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkIHtcclxuICAgICAgICAgIGJvcmRlcjogc29saWQgd2hpdGUgMnB4O1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgbWF4LXdpZHRoOiAzOTZweDtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDIxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZDpob3ZlciB7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KHRoaXMuZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKX1cclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQ6aG92ZXIge1xyXG4gICAgICAgICAgJHt0aGlzLmdldEJvcmRlck9uSG92ZXIoaHJlZil9XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIGlmICh0aGVtZSA9PT0gXCJtZWRpdW1cIikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIG1hdC1jYXJkIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0QmxhY2ssICMyMTIxMjEpO1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIilcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdygwKX1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkIHtcclxuICAgICAgICAgIGJvcmRlcjogc29saWQgd2hpdGUgMnB4O1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgbWF4LXdpZHRoOiAzOTZweDtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDIxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZDpob3ZlciB7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KHRoaXMuZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKX1cclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQ6aG92ZXIge1xyXG4gICAgICAgICAgJHt0aGlzLmdldEJvcmRlck9uSG92ZXIoaHJlZil9XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBtYXQtY2FyZCB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIilcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdygwKX1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkIHtcclxuICAgICAgICAgIGJvcmRlcjogc29saWQgYmxhY2sgMnB4O1xyXG4gICAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgICAgbWF4LXdpZHRoOiAzOTZweDtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDIxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZDpob3ZlciB7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KHRoaXMuZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKX1cclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQ6aG92ZXIge1xyXG4gICAgICAgICAgJHt0aGlzLmdldEJvcmRlck9uSG92ZXIoaHJlZil9XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0Q3Vyc29yKGhyZWYpIHtcclxuICAgIGlmICh0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA+IDAgfHwgaHJlZikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldEJvcmRlck9uSG92ZXIoaHJlZikge1xyXG4gICAgaWYgKHRoaXMub25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMCB8fCBocmVmKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgYm9yZGVyLWNvbG9yOiB2YXIoLS15ZWxsb3csICNGRkVEMDApO1xyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpIHtcclxuICAgIGlmICh0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA+IDAgfHwgaHJlZikge1xyXG4gICAgICByZXR1cm4gXCIyXCI7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gXCIxXCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgbWF0LWNhcmQge1xyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgICR7dGhpcy5nZXRDdXJzb3IoaW5wdXRzLmxpbmtIcmVmKX1cclxuICAgICAgICBmb250LXNpemU6IDE0cHg7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgd2lkdGg6IDQwMHB4O1xyXG4gICAgICAgIGhlaWdodDogMjIwcHg7XHJcbiAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgIC5jb250ZW50IHtcclxuICAgICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgICB3aWR0aDogMjYwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGhXaXRoU2l6ZShcIjE0MHB4XCIsIGlucHV0cy5pbWFnZVBhZGRpbmcpfVxyXG4gICAgICAgICAgJHtpbnB1dHMuaW1hZ2VDb3ZlciA/IGNzc2BvYmplY3QtZml0OiBjb3ZlcmAgOiBjc3Ngb2JqZWN0LWZpdDogY29udGFpbmB9O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLmltYWdlQ29udGFpbmVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHtpbnB1dHMuaW1hZ2VCZ0NvbG9yfTtcclxuICAgICAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aFdpdGhTaXplKFwiMTQwcHhcIiwgaW5wdXRzLmltYWdlUGFkZGluZyl9XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLmltYWdlUGFkZGluZyl9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5hZnRlciB7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBzdHJldGNoO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5iZWZvcmUge1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3c7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IHN0cmV0Y2g7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmFib3ZlIHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmJlbG93IHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uLXJldmVyc2U7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYmVmb3JlIHtcclxuICAgICAgICAuaW1hZ2VDb250YWluZXIge1xyXG4gICAgICAgICAgaW1nIHtcclxuICAgICAgICAgICAgYm9yZGVyLXRvcC1sZWZ0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItdG9wLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5hZnRlciB7XHJcbiAgICAgICAgLmltYWdlQ29udGFpbmVyIHtcclxuICAgICAgICAgIGltZyB7XHJcbiAgICAgICAgICAgIGJvcmRlci10b3AtcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItdG9wLXJpZ2h0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDRweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICR7dGhpcy5hcHBseVRoZW1lKGlucHV0cy50aGVtZSwgaW5wdXRzLmxpbmtIcmVmLCBpbnB1dHMub3V0bGluZWQpfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19