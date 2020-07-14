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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNhcmQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1jYXJkL2R4Yy1jYXJkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFDTCxNQUFNLEVBQ04sV0FBVyxFQUNYLFNBQVMsRUFDVCxVQUFVLEVBQ1YsWUFBWSxFQUViLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDO0lBc0RFLDBCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQXJDekIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFHaEIsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBSW5ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsUUFBUSxFQUFFLElBQUk7WUFDZCxhQUFhLEVBQUUsUUFBUTtZQUN2QixZQUFZLEVBQUUsSUFBSTtZQUNsQixVQUFVLEVBQUUsS0FBSztZQUNqQixZQUFZLEVBQUUsT0FBTztZQUNyQixRQUFRLEVBQUUsS0FBSztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsTUFBTSxFQUFFLElBQUk7WUFDWixRQUFRLEVBQUUsSUFBSTtTQUNmLENBQUMsQ0FBQztJQW1CbUMsQ0FBQzs7Ozs7SUFqQmhDLHNDQUFXOzs7O0lBQWxCLFVBQW1CLE9BQXNCO1FBQ3ZDLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7WUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7WUFDckIsSUFBSSxDQUFDLE1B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OztnQkEvUEYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxVQUFVO29CQUNwQixrZEFBd0M7b0JBRXhDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQztpQkFDdEI7Ozs7Z0JBUFEsUUFBUTs7OzJCQVNkLEtBQUs7Z0NBQ0wsS0FBSzsrQkFDTCxLQUFLOzZCQUNMLEtBQUs7K0JBQ0wsS0FBSzsyQkFDTCxLQUFLO3dCQUNMLEtBQUs7eUJBQ0wsS0FBSzsyQkFDTCxLQUFLOzBCQUVMLE1BQU07NEJBRU4sV0FBVyxTQUFDLE9BQU87MEJBQ25CLFdBQVcsU0FBQyxhQUFhO3lCQUN6QixXQUFXLFNBQUMsWUFBWTswQkFFeEIsU0FBUyxTQUFDLFNBQVMsRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7O0lBeU96Qyx1QkFBQztDQUFBLEFBaFFELElBZ1FDO1NBMVBZLGdCQUFnQjs7O0lBQzNCLG9DQUEwQjs7SUFDMUIseUNBQStCOztJQUMvQix3Q0FBMkI7O0lBQzNCLHNDQUE2Qjs7SUFDN0Isd0NBQThCOztJQUM5QixvQ0FBMkI7O0lBQzNCLGlDQUF1Qjs7SUFDdkIsa0NBQXFCOztJQUNyQixvQ0FBMEI7O0lBRTFCLG1DQUE0Qzs7SUFFNUMscUNBQWdDOztJQUNoQyxtQ0FBb0Q7O0lBQ3BELGtDQUFtRDs7SUFFbkQsbUNBQTZEOztJQUU3RCx5Q0FVRzs7Ozs7SUFtQlMsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgRWxlbWVudFJlZixcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtY2FyZFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWNhcmQuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQ2FyZENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgaW1hZ2VTcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpbWFnZVBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaW1hZ2VQYWRkaW5nOiBhbnk7XHJcbiAgQElucHV0KCkgaW1hZ2VDb3ZlcjogYm9vbGVhbjtcclxuICBASW5wdXQoKSBpbWFnZUJnQ29sb3I6IHN0cmluZztcclxuICBASW5wdXQoKSBvdXRsaW5lZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIGxpbmtIcmVmOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBAVmlld0NoaWxkKFwiY29udGVudFwiLCB7IHN0YXRpYzogZmFsc2UgfSkgY29udGVudDogRWxlbWVudFJlZjtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBpbWFnZVNyYzogbnVsbCxcclxuICAgIGltYWdlUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBpbWFnZVBhZGRpbmc6IG51bGwsXHJcbiAgICBpbWFnZUNvdmVyOiBmYWxzZSxcclxuICAgIGltYWdlQmdDb2xvcjogXCJibGFja1wiLFxyXG4gICAgb3V0bGluZWQ6IGZhbHNlLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIGxpbmtIcmVmOiBudWxsXHJcbiAgfSk7XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJDb250ZW50Q2hlY2tlZCgpIHtcclxuICAgIGlmIChcclxuICAgICAgdGhpcy5jb250ZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LmNoaWxkcmVuLmxlbmd0aCA+IDBcclxuICAgICkge1xyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5jbGFzc0xpc3QuYWRkKFwiY2hpbGRDb21wb25lbnRzXCIpO1xyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5wYXJlbnRFbGVtZW50LmNsYXNzTGlzdC5hZGQoXCJoYXNDaGlsZHJlblwiKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIGFwcGx5VGhlbWUodGhlbWUsIGhyZWYsIG91dGxpbmVkKSB7XHJcbiAgICBpZiAodGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgbWF0LWNhcmQge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICAgIGNvbG9yOiB3aGl0ZTtcclxuICAgICAgICAgICR7IW91dGxpbmVkXHJcbiAgICAgICAgICAgID8gdGhpcy51dGlscy5nZXRCb3hTaGFkb3coXCIxXCIpXHJcbiAgICAgICAgICAgIDogdGhpcy51dGlscy5nZXRCb3hTaGFkb3coMCl9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBtYXQtY2FyZC5vdXRsaW5lZCB7XHJcbiAgICAgICAgICBib3JkZXI6IHNvbGlkIHdoaXRlIDJweDtcclxuICAgICAgICAgIGNvbG9yOiB3aGl0ZTtcclxuICAgICAgICAgIG1heC13aWR0aDogMzk2cHg7XHJcbiAgICAgICAgICBtYXgtaGVpZ2h0OiAyMTZweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQ6aG92ZXIge1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyh0aGlzLmdldFNoYWRvd0RlcHRoT25Ib3ZlcihocmVmKSlcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIil9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkOmhvdmVyIHtcclxuICAgICAgICAgICR7dGhpcy5nZXRCb3JkZXJPbkhvdmVyKGhyZWYpfVxyXG4gICAgICAgIH1cclxuICAgICAgYDtcclxuICAgIH0gZWxzZSBpZiAodGhlbWUgPT09IFwibWVkaXVtXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBtYXQtY2FyZCB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEJsYWNrLCAjMjEyMTIxKTtcclxuICAgICAgICAgIGNvbG9yOiB3aGl0ZTtcclxuICAgICAgICAgICR7IW91dGxpbmVkXHJcbiAgICAgICAgICAgID8gdGhpcy51dGlscy5nZXRCb3hTaGFkb3coXCIxXCIpXHJcbiAgICAgICAgICAgIDogdGhpcy51dGlscy5nZXRCb3hTaGFkb3coMCl9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBtYXQtY2FyZC5vdXRsaW5lZCB7XHJcbiAgICAgICAgICBib3JkZXI6IHNvbGlkIHdoaXRlIDJweDtcclxuICAgICAgICAgIGNvbG9yOiB3aGl0ZTtcclxuICAgICAgICAgIG1heC13aWR0aDogMzk2cHg7XHJcbiAgICAgICAgICBtYXgtaGVpZ2h0OiAyMTZweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQ6aG92ZXIge1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyh0aGlzLmdldFNoYWRvd0RlcHRoT25Ib3ZlcihocmVmKSlcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIil9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkOmhvdmVyIHtcclxuICAgICAgICAgICR7dGhpcy5nZXRCb3JkZXJPbkhvdmVyKGhyZWYpfVxyXG4gICAgICAgIH1cclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgbWF0LWNhcmQge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICAgIGNvbG9yOiBibGFjaztcclxuICAgICAgICAgICR7IW91dGxpbmVkXHJcbiAgICAgICAgICAgID8gdGhpcy51dGlscy5nZXRCb3hTaGFkb3coXCIxXCIpXHJcbiAgICAgICAgICAgIDogdGhpcy51dGlscy5nZXRCb3hTaGFkb3coMCl9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBtYXQtY2FyZC5vdXRsaW5lZCB7XHJcbiAgICAgICAgICBib3JkZXI6IHNvbGlkIGJsYWNrIDJweDtcclxuICAgICAgICAgIGNvbG9yOiBibGFjaztcclxuICAgICAgICAgIG1heC13aWR0aDogMzk2cHg7XHJcbiAgICAgICAgICBtYXgtaGVpZ2h0OiAyMTZweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQ6aG92ZXIge1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyh0aGlzLmdldFNoYWRvd0RlcHRoT25Ib3ZlcihocmVmKSlcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIil9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkOmhvdmVyIHtcclxuICAgICAgICAgICR7dGhpcy5nZXRCb3JkZXJPbkhvdmVyKGhyZWYpfVxyXG4gICAgICAgIH1cclxuICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldEN1cnNvcihocmVmKSB7XHJcbiAgICBpZiAodGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwIHx8IGhyZWYpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gY3NzYGA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRCb3JkZXJPbkhvdmVyKGhyZWYpIHtcclxuICAgIGlmICh0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA+IDAgfHwgaHJlZikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0teWVsbG93LCAjRkZFRDAwKTtcclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldFNoYWRvd0RlcHRoT25Ib3ZlcihocmVmKSB7XHJcbiAgICBpZiAodGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwIHx8IGhyZWYpIHtcclxuICAgICAgcmV0dXJuIFwiMlwiO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIFwiMVwiO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIG1hdC1jYXJkIHtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgICAke3RoaXMuZ2V0Q3Vyc29yKGlucHV0cy5saW5rSHJlZil9XHJcbiAgICAgICAgZm9udC1zaXplOiAxNHB4O1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIHdpZHRoOiA0MDBweDtcclxuICAgICAgICBoZWlnaHQ6IDIyMHB4O1xyXG4gICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAuY29udGVudCB7XHJcbiAgICAgICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICAgICAgd2lkdGg6IDI2MHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgaGVpZ2h0OiAxMDAlO1xyXG4gICAgICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoV2l0aFNpemUoXCIxNDBweFwiLCBpbnB1dHMuaW1hZ2VQYWRkaW5nKX1cclxuICAgICAgICAgICR7aW5wdXRzLmltYWdlQ292ZXIgPyBjc3Ngb2JqZWN0LWZpdDogY292ZXJgIDogY3NzYG9iamVjdC1maXQ6IGNvbnRhaW5gfTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5pbWFnZUNvbnRhaW5lciB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7aW5wdXRzLmltYWdlQmdDb2xvcn07XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGhXaXRoU2l6ZShcIjE0MHB4XCIsIGlucHV0cy5pbWFnZVBhZGRpbmcpfVxyXG4gICAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5pbWFnZVBhZGRpbmcpfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYWZ0ZXIge1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICBhbGlnbi1pdGVtczogc3RyZXRjaDtcclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYmVmb3JlIHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93O1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBzdHJldGNoO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5hYm92ZSB7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5iZWxvdyB7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbi1yZXZlcnNlO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmJlZm9yZSB7XHJcbiAgICAgICAgLmltYWdlQ29udGFpbmVyIHtcclxuICAgICAgICAgIGltZyB7XHJcbiAgICAgICAgICAgIGJvcmRlci10b3AtbGVmdC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgICAgYm9yZGVyLWJvdHRvbS1sZWZ0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYm9yZGVyLXRvcC1sZWZ0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1sZWZ0LXJhZGl1czogNHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYWZ0ZXIge1xyXG4gICAgICAgIC5pbWFnZUNvbnRhaW5lciB7XHJcbiAgICAgICAgICBpbWcge1xyXG4gICAgICAgICAgICBib3JkZXItdG9wLXJpZ2h0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgICBib3JkZXItYm90dG9tLXJpZ2h0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYm9yZGVyLXRvcC1yaWdodC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAke3RoaXMuYXBwbHlUaGVtZShpbnB1dHMudGhlbWUsIGlucHV0cy5saW5rSHJlZiwgaW5wdXRzLm91dGxpbmVkKX1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==