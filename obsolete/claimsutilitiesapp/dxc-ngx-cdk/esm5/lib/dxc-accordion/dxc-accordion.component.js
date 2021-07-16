/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-accordion/dxc-accordion.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding, Output, EventEmitter, ViewChild } from '@angular/core';
import { CssUtils } from '../utils';
import { BehaviorSubject } from 'rxjs';
import { css } from "emotion";
import { coerceBooleanProperty } from '@angular/cdk/coercion';
var DxcAccordionComponent = /** @class */ (function () {
    function DxcAccordionComponent(cssUtils) {
        this.cssUtils = cssUtils;
        this.disabled = false;
        this.onClick = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            margin: null,
            padding: null,
            disabled: false
        });
    }
    Object.defineProperty(DxcAccordionComponent.prototype, "isExpanded", {
        get: /**
         * @return {?}
         */
        function () { return this._isExpanded; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._isExpanded = coerceBooleanProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    DxcAccordionComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedIsExpanded = this.isExpanded || false;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcAccordionComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        if (this.iconPosition !== 'after') {
            this.iconPosition = 'before';
        }
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        this.renderedIsExpanded = this.isExpanded;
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
    DxcAccordionComponent.prototype.onClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        if (!this.disabled) {
            this.onClick.emit(!this.renderedIsExpanded);
            if (this.isExpanded === undefined || this.isExpanded === null) {
                this.renderedIsExpanded = !this.renderedIsExpanded;
            }
        }
        this.renderedIsExpanded === true ? this._matExpansionPanel.open() : this._matExpansionPanel.close();
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcAccordionComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      cursor: ", ";\n      ", "\n      div.mat-expansion-panel-content {\n          div.mat-expansion-panel-body {\n            display: flex;\n            cursor: default;\n            ", "\n      }\n    }\n    "], ["\n      cursor: ", ";\n      ", "\n      div.mat-expansion-panel-content {\n          div.mat-expansion-panel-body {\n            display: flex;\n            cursor: default;\n            ", "\n      }\n    }\n    "])), inputs.disabled ? "not-allowed" : "pointer", this.cssUtils.getMargins(inputs.margin), this.cssUtils.getPaddings(inputs.padding));
    };
    DxcAccordionComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-accordion',
                    template: "<mat-accordion [ngClass] = \"[mode === 'alternative' ? 'alternative': 'default']\">\r\n  <mat-expansion-panel #matExpansionPanel [ngClass] = \"[disabled ? 'disabled': '']\" [disabled]=\"disabled\" [expanded]=\"renderedIsExpanded\">\r\n    <mat-expansion-panel-header (click)=\"onClickHandler($event)\" [expandedHeight]=\"'48px'\">\r\n      <mat-panel-title [ngClass]=\"iconPosition === 'after' ? 'after' : 'before'\">\r\n        <span *ngIf=\"label\">{{label}}</span>\r\n        <img [src]=\"iconSrc\" *ngIf=\"iconSrc\">\r\n      </mat-panel-title>\r\n      <mat-panel-description>\r\n        <span *ngIf=\"assistiveText\">{{assistiveText}}</span>\r\n      </mat-panel-description>\r\n      <span class=\"caret-indicator\">\r\n        <svg class=\"up\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 15.41L12 10.83l4.59 4.58L18 14l-6-6-6 6z\"/><path d=\"M0 0h24v24H0z\" fill=\"none\"/></svg>\r\n        <svg class=\"down\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z\"/><path fill=\"none\" d=\"M0 0h24v24H0V0z\"/></svg>\r\n      </span>\r\n    </mat-expansion-panel-header>\r\n\r\n    <ng-content></ng-content>\r\n\r\n  </mat-expansion-panel>\r\n</mat-accordion>\r\n",
                    providers: [CssUtils],
                    styles: [":host{display:block}:host mat-accordion{display:block}:host mat-accordion mat-expansion-panel ::ng-deep{box-shadow:0 6px 10px var(--black,#000) 24}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header{font-size:16px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-expansion-indicator{display:none}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-content{align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title{display:flex;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title img{width:20px;height:20px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after{flex-direction:row}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after img{margin-left:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before{flex-direction:row-reverse;justify-content:flex-end}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before img{margin-right:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-description{font-size:14px;font-style:italic;justify-content:flex-end;margin-right:30px}", ":host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.light mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:.65;cursor:not-allowed}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:block;fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:none}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--darkGrey,#666)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{fill:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);opacity:.8;cursor:not-allowed}:host.light mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 30px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--white,#fff);opacity:.5;display:block}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}", ":host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:1;cursor:not-allowed}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000);border:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);border:2px solid var(--lightGrey,#d9d9d9);opacity:.65;cursor:not-allowed}:host.dark mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:block;opacity:.5;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}"]
                }] }
    ];
    /** @nocollapse */
    DxcAccordionComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcAccordionComponent.propDecorators = {
        mode: [{ type: Input }],
        label: [{ type: Input }],
        iconSrc: [{ type: Input }],
        iconPosition: [{ type: Input }],
        assistiveText: [{ type: Input }],
        disabled: [{ type: Input }],
        onClick: [{ type: Output }],
        theme: [{ type: Input }],
        margin: [{ type: Input }],
        padding: [{ type: Input }],
        isExpanded: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ['class.light',] }],
        isDark: [{ type: HostBinding, args: ['class.dark',] }],
        _matExpansionPanel: [{ type: ViewChild, args: ['matExpansionPanel', { static: true },] }]
    };
    return DxcAccordionComponent;
}());
export { DxcAccordionComponent };
if (false) {
    /** @type {?} */
    DxcAccordionComponent.prototype.mode;
    /** @type {?} */
    DxcAccordionComponent.prototype.label;
    /** @type {?} */
    DxcAccordionComponent.prototype.iconSrc;
    /** @type {?} */
    DxcAccordionComponent.prototype.iconPosition;
    /** @type {?} */
    DxcAccordionComponent.prototype.assistiveText;
    /** @type {?} */
    DxcAccordionComponent.prototype.disabled;
    /** @type {?} */
    DxcAccordionComponent.prototype.onClick;
    /** @type {?} */
    DxcAccordionComponent.prototype.theme;
    /** @type {?} */
    DxcAccordionComponent.prototype.margin;
    /** @type {?} */
    DxcAccordionComponent.prototype.padding;
    /**
     * @type {?}
     * @private
     */
    DxcAccordionComponent.prototype._isExpanded;
    /** @type {?} */
    DxcAccordionComponent.prototype.className;
    /** @type {?} */
    DxcAccordionComponent.prototype.isLight;
    /** @type {?} */
    DxcAccordionComponent.prototype.isDark;
    /** @type {?} */
    DxcAccordionComponent.prototype._matExpansionPanel;
    /** @type {?} */
    DxcAccordionComponent.prototype.renderedIsExpanded;
    /** @type {?} */
    DxcAccordionComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcAccordionComponent.prototype.cssUtils;
}
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFjY29yZGlvbi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYWNjb3JkaW9uL2R4Yy1hY2NvcmRpb24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLFdBQVcsRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFpQixTQUFTLEVBQWEsTUFBTSxlQUFlLENBQUM7QUFDakksT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLHFCQUFxQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFFOUQ7SUFzQ0UsK0JBQW9CLFFBQWtCO1FBQWxCLGFBQVEsR0FBUixRQUFRLENBQVU7UUF6QjdCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDekIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFZaEIsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBS25ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsTUFBTSxFQUFFLElBQUk7WUFDWixPQUFPLEVBQUUsSUFBSTtZQUNiLFFBQVEsRUFBRSxLQUFLO1NBQ2hCLENBQUMsQ0FBQztJQUVxQyxDQUFDO0lBcEJ6QyxzQkFDSSw2Q0FBVTs7OztRQURkLGNBQzRCLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxDQUFDLENBQUM7Ozs7O1FBQ3RELFVBQWUsS0FBYztZQUMzQixJQUFJLENBQUMsV0FBVyxHQUFHLHFCQUFxQixDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ2xELENBQUM7OztPQUhxRDs7OztJQXFCdEQsd0NBQVE7OztJQUFSO1FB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QUFNO3dCQUNOLEtBQUs7eUJBQ0wsS0FBSzswQkFDTCxLQUFLOzZCQUNMLEtBQUs7NEJBT0wsV0FBVyxTQUFDLE9BQU87MEJBQ25CLFdBQVcsU0FBQyxhQUFhO3lCQUN6QixXQUFXLFNBQUMsWUFBWTtxQ0FFeEIsU0FBUyxTQUFDLG1CQUFtQixFQUFFLEVBQUMsTUFBTSxFQUFFLElBQUksRUFBQzs7SUEyRGhELDRCQUFDO0NBQUEsQUF4RkQsSUF3RkM7U0FqRlkscUJBQXFCOzs7SUFDaEMscUNBQXNCOztJQUN0QixzQ0FBdUI7O0lBQ3ZCLHdDQUF5Qjs7SUFDekIsNkNBQThCOztJQUM5Qiw4Q0FBK0I7O0lBQy9CLHlDQUFtQzs7SUFDbkMsd0NBQTRDOztJQUM1QyxzQ0FBdUI7O0lBQ3ZCLHVDQUFxQjs7SUFDckIsd0NBQXNCOzs7OztJQU10Qiw0Q0FBb0I7O0lBRXBCLDBDQUFnQzs7SUFDaEMsd0NBQW9EOztJQUNwRCx1Q0FBbUQ7O0lBRW5ELG1EQUF1RTs7SUFDdkUsbURBQTRCOztJQUU1Qiw4Q0FJRzs7Ozs7SUFFUyx5Q0FBMEIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIEhvc3RCaW5kaW5nLCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgU2ltcGxlQ2hhbmdlcywgVmlld0NoaWxkLCBPbkNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi91dGlscyc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBjb2VyY2VCb29sZWFuUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtYWNjb3JkaW9uJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLWFjY29yZGlvbi5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLWFjY29yZGlvbi5jb21wb25lbnQuc2NzcycsICcuL2R4Yy1saWdodC1hY2NvcmRpb24uY29tcG9uZW50LnNjc3MnLCAnLi9keGMtZGFyay1hY2NvcmRpb24uY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnMgOiBbQ3NzVXRpbHNdXHJcblxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQWNjb3JkaW9uQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMge1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGlzRXhwYW5kZWQoKTogYm9vbGVhbiB7IHJldHVybiB0aGlzLl9pc0V4cGFuZGVkOyB9XHJcbiAgc2V0IGlzRXhwYW5kZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2lzRXhwYW5kZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9pc0V4cGFuZGVkO1xyXG4gIFxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoJ2NsYXNzLmxpZ2h0JykgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKCdjbGFzcy5kYXJrJykgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ21hdEV4cGFuc2lvblBhbmVsJywge3N0YXRpYzogdHJ1ZX0pIF9tYXRFeHBhbnNpb25QYW5lbDphbnk7XHJcbiAgcmVuZGVyZWRJc0V4cGFuZGVkOiBib29sZWFuO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHBhZGRpbmc6IG51bGwsXHJcbiAgICBkaXNhYmxlZDogZmFsc2VcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjc3NVdGlsczogQ3NzVXRpbHMpe31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkSXNFeHBhbmRlZCA9IHRoaXMuaXNFeHBhbmRlZCB8fCBmYWxzZTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykgOnZvaWQgeyBcclxuICAgIGlmKHRoaXMuaWNvblBvc2l0aW9uICE9PSAnYWZ0ZXInKXtcclxuICAgICAgdGhpcy5pY29uUG9zaXRpb249J2JlZm9yZSc7XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLnJlbmRlcmVkSXNFeHBhbmRlZCA9IHRoaXMuaXNFeHBhbmRlZDtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKT0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLiB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uIGlucHV0c30pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgaWYgKCF0aGlzLmRpc2FibGVkKSB7XHJcbiAgICAgIHRoaXMub25DbGljay5lbWl0KCF0aGlzLnJlbmRlcmVkSXNFeHBhbmRlZCk7XHJcbiAgICAgIGlmICh0aGlzLmlzRXhwYW5kZWQgPT09IHVuZGVmaW5lZCB8fCB0aGlzLmlzRXhwYW5kZWQgPT09IG51bGwpe1xyXG4gICAgICAgIHRoaXMucmVuZGVyZWRJc0V4cGFuZGVkID0gIXRoaXMucmVuZGVyZWRJc0V4cGFuZGVkO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLnJlbmRlcmVkSXNFeHBhbmRlZCA9PT0gdHJ1ZSA/IHRoaXMuX21hdEV4cGFuc2lvblBhbmVsLm9wZW4oKSA6IHRoaXMuX21hdEV4cGFuc2lvblBhbmVsLmNsb3NlKCk7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBjdXJzb3I6ICR7aW5wdXRzLmRpc2FibGVkID8gXCJub3QtYWxsb3dlZFwiIDogXCJwb2ludGVyXCJ9O1xyXG4gICAgICAkeyB0aGlzLmNzc1V0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbikgfVxyXG4gICAgICBkaXYubWF0LWV4cGFuc2lvbi1wYW5lbC1jb250ZW50IHtcclxuICAgICAgICAgIGRpdi5tYXQtZXhwYW5zaW9uLXBhbmVsLWJvZHkge1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgICBjdXJzb3I6IGRlZmF1bHQ7XHJcbiAgICAgICAgICAgICR7IHRoaXMuY3NzVXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19