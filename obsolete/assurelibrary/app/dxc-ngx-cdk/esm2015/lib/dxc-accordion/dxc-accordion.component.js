/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-accordion/dxc-accordion.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding, Output, EventEmitter, ViewChild } from '@angular/core';
import { CssUtils } from '../utils';
import { BehaviorSubject } from 'rxjs';
import { css } from "emotion";
import { coerceBooleanProperty } from '@angular/cdk/coercion';
export class DxcAccordionComponent {
    /**
     * @param {?} cssUtils
     */
    constructor(cssUtils) {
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
    /**
     * @return {?}
     */
    get isExpanded() { return this._isExpanded; }
    /**
     * @param {?} value
     * @return {?}
     */
    set isExpanded(value) {
        this._isExpanded = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedIsExpanded = this.isExpanded || false;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        if (!this.disabled) {
            this.onClick.emit(!this.renderedIsExpanded);
            if (this.isExpanded === undefined || this.isExpanded === null) {
                this.renderedIsExpanded = !this.renderedIsExpanded;
            }
        }
        this.renderedIsExpanded === true ? this._matExpansionPanel.open() : this._matExpansionPanel.close();
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      cursor: ${inputs.disabled ? "not-allowed" : "pointer"};
      ${this.cssUtils.getMargins(inputs.margin)}
      div.mat-expansion-panel-content {
          div.mat-expansion-panel-body {
            display: flex;
            cursor: default;
            ${this.cssUtils.getPaddings(inputs.padding)}
      }
    }
    `;
    }
}
DxcAccordionComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-accordion',
                template: "<mat-accordion [ngClass] = \"[mode === 'alternative' ? 'alternative': 'default']\">\r\n  <mat-expansion-panel #matExpansionPanel [ngClass] = \"[disabled ? 'disabled': '']\" [disabled]=\"disabled\" [expanded]=\"renderedIsExpanded\">\r\n    <mat-expansion-panel-header (click)=\"onClickHandler($event)\" [expandedHeight]=\"'48px'\">\r\n      <mat-panel-title [ngClass]=\"iconPosition === 'after' ? 'after' : 'before'\">\r\n        <span *ngIf=\"label\">{{label}}</span>\r\n        <img [src]=\"iconSrc\" *ngIf=\"iconSrc\">\r\n      </mat-panel-title>\r\n      <mat-panel-description>\r\n        <span *ngIf=\"assistiveText\">{{assistiveText}}</span>\r\n      </mat-panel-description>\r\n      <span class=\"caret-indicator\">\r\n        <svg class=\"up\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 15.41L12 10.83l4.59 4.58L18 14l-6-6-6 6z\"/><path d=\"M0 0h24v24H0z\" fill=\"none\"/></svg>\r\n        <svg class=\"down\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z\"/><path fill=\"none\" d=\"M0 0h24v24H0V0z\"/></svg>\r\n      </span>\r\n    </mat-expansion-panel-header>\r\n\r\n    <ng-content></ng-content>\r\n\r\n  </mat-expansion-panel>\r\n</mat-accordion>\r\n",
                providers: [CssUtils],
                styles: [":host{display:block}:host mat-accordion{display:block}:host mat-accordion mat-expansion-panel ::ng-deep{box-shadow:0 6px 10px var(--black,#000) 24}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header{font-size:16px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-expansion-indicator{display:none}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-content{align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title{display:flex;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title img{width:20px;height:20px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after{flex-direction:row}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after img{margin-left:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before{flex-direction:row-reverse;justify-content:flex-end}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before img{margin-right:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-description{font-size:14px;font-style:italic;justify-content:flex-end;margin-right:30px}", ":host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.light mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:.65;cursor:not-allowed}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:block;fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:none}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--darkGrey,#666)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{fill:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);opacity:.8;cursor:not-allowed}:host.light mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 30px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--white,#fff);opacity:.5;display:block}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}", ":host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:1;cursor:not-allowed}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000);border:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);border:2px solid var(--lightGrey,#d9d9d9);opacity:.65;cursor:not-allowed}:host.dark mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:block;opacity:.5;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}"]
            }] }
];
/** @nocollapse */
DxcAccordionComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFjY29yZGlvbi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYWNjb3JkaW9uL2R4Yy1hY2NvcmRpb24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsV0FBVyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQWlCLFNBQVMsRUFBYSxNQUFNLGVBQWUsQ0FBQztBQUNqSSxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQVM5RCxNQUFNLE9BQU8scUJBQXFCOzs7O0lBK0JoQyxZQUFvQixRQUFrQjtRQUFsQixhQUFRLEdBQVIsUUFBUSxDQUFVO1FBekI3QixhQUFRLEdBQVksS0FBSyxDQUFDO1FBQ3pCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBWWhCLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUtuRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLE1BQU0sRUFBRSxJQUFJO1lBQ1osT0FBTyxFQUFFLElBQUk7WUFDYixRQUFRLEVBQUUsS0FBSztTQUNoQixDQUFDLENBQUM7SUFFcUMsQ0FBQzs7OztJQXBCekMsSUFDSSxVQUFVLEtBQWMsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLENBQUMsQ0FBQzs7Ozs7SUFDdEQsSUFBSSxVQUFVLENBQUMsS0FBYztRQUMzQixJQUFJLENBQUMsV0FBVyxHQUFHLHFCQUFxQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ2xELENBQUM7Ozs7SUFrQkQsUUFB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S0FBSzt3QkFPTCxXQUFXLFNBQUMsT0FBTztzQkFDbkIsV0FBVyxTQUFDLGFBQWE7cUJBQ3pCLFdBQVcsU0FBQyxZQUFZO2lDQUV4QixTQUFTLFNBQUMsbUJBQW1CLEVBQUUsRUFBQyxNQUFNLEVBQUUsSUFBSSxFQUFDOzs7O0lBckI5QyxxQ0FBc0I7O0lBQ3RCLHNDQUF1Qjs7SUFDdkIsd0NBQXlCOztJQUN6Qiw2Q0FBOEI7O0lBQzlCLDhDQUErQjs7SUFDL0IseUNBQW1DOztJQUNuQyx3Q0FBNEM7O0lBQzVDLHNDQUF1Qjs7SUFDdkIsdUNBQXFCOztJQUNyQix3Q0FBc0I7Ozs7O0lBTXRCLDRDQUFvQjs7SUFFcEIsMENBQWdDOztJQUNoQyx3Q0FBb0Q7O0lBQ3BELHVDQUFtRDs7SUFFbkQsbURBQXVFOztJQUN2RSxtREFBNEI7O0lBRTVCLDhDQUlHOzs7OztJQUVTLHlDQUEwQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgSG9zdEJpbmRpbmcsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBTaW1wbGVDaGFuZ2VzLCBWaWV3Q2hpbGQsIE9uQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gJy4uL3V0aWxzJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1hY2NvcmRpb24nLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtYWNjb3JkaW9uLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtYWNjb3JkaW9uLmNvbXBvbmVudC5zY3NzJywgJy4vZHhjLWxpZ2h0LWFjY29yZGlvbi5jb21wb25lbnQuc2NzcycsICcuL2R4Yy1kYXJrLWFjY29yZGlvbi5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVycyA6IFtDc3NVdGlsc11cclxuXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNBY2NvcmRpb25Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcyB7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25Qb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQElucHV0KClcclxuICBnZXQgaXNFeHBhbmRlZCgpOiBib29sZWFuIHsgcmV0dXJuIHRoaXMuX2lzRXhwYW5kZWQ7IH1cclxuICBzZXQgaXNFeHBhbmRlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5faXNFeHBhbmRlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2lzRXhwYW5kZWQ7XHJcbiAgXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZygnY2xhc3MubGlnaHQnKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoJ2NsYXNzLmRhcmsnKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQFZpZXdDaGlsZCgnbWF0RXhwYW5zaW9uUGFuZWwnLCB7c3RhdGljOiB0cnVlfSkgX21hdEV4cGFuc2lvblBhbmVsOmFueTtcclxuICByZW5kZXJlZElzRXhwYW5kZWQ6IGJvb2xlYW47XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZVxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNzc1V0aWxzOiBDc3NVdGlscyl7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVuZGVyZWRJc0V4cGFuZGVkID0gdGhpcy5pc0V4cGFuZGVkIHx8IGZhbHNlO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKSA6dm9pZCB7IFxyXG4gICAgaWYodGhpcy5pY29uUG9zaXRpb24gIT09ICdhZnRlcicpe1xyXG4gICAgICB0aGlzLmljb25Qb3NpdGlvbj0nYmVmb3JlJztcclxuICAgIH1cclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMucmVuZGVyZWRJc0V4cGFuZGVkID0gdGhpcy5pc0V4cGFuZGVkO1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4uIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi4gaW5wdXRzfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAoIXRoaXMuZGlzYWJsZWQpIHtcclxuICAgICAgdGhpcy5vbkNsaWNrLmVtaXQoIXRoaXMucmVuZGVyZWRJc0V4cGFuZGVkKTtcclxuICAgICAgaWYgKHRoaXMuaXNFeHBhbmRlZCA9PT0gdW5kZWZpbmVkIHx8IHRoaXMuaXNFeHBhbmRlZCA9PT0gbnVsbCl7XHJcbiAgICAgICAgdGhpcy5yZW5kZXJlZElzRXhwYW5kZWQgPSAhdGhpcy5yZW5kZXJlZElzRXhwYW5kZWQ7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHRoaXMucmVuZGVyZWRJc0V4cGFuZGVkID09PSB0cnVlID8gdGhpcy5fbWF0RXhwYW5zaW9uUGFuZWwub3BlbigpIDogdGhpcy5fbWF0RXhwYW5zaW9uUGFuZWwuY2xvc2UoKTtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGN1cnNvcjogJHtpbnB1dHMuZGlzYWJsZWQgPyBcIm5vdC1hbGxvd2VkXCIgOiBcInBvaW50ZXJcIn07XHJcbiAgICAgICR7IHRoaXMuY3NzVXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKSB9XHJcbiAgICAgIGRpdi5tYXQtZXhwYW5zaW9uLXBhbmVsLWNvbnRlbnQge1xyXG4gICAgICAgICAgZGl2Lm1hdC1leHBhbnNpb24tcGFuZWwtYm9keSB7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAgIGN1cnNvcjogZGVmYXVsdDtcclxuICAgICAgICAgICAgJHsgdGhpcy5jc3NVdGlscy5nZXRQYWRkaW5ncyhpbnB1dHMucGFkZGluZykgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=