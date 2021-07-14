/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-slider/dxc-slider.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty } from '@angular/cdk/coercion';
var DxcSliderComponent = /** @class */ (function () {
    function DxcSliderComponent(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        //Default values
        this.minValue = 0;
        this.maxValue = 100;
        this.step = 1;
        this._showLimitsValues = false;
        this._showInput = false;
        this.theme = "light";
        this.onDragEnd = new EventEmitter();
        this.onChange = new EventEmitter();
        this.inputMargin = { left: 'medium', top: 'xxsmall' };
        this.defaultInputs = new BehaviorSubject({
            minValue: 0,
            maxValue: 100,
            step: 1,
            showLimitsValues: false,
            showInput: false,
            value: 0,
            theme: "light",
            name: null,
            disabled: false,
            required: false,
            margin: null,
            size: null
        });
        this.sizes = {
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
    }
    Object.defineProperty(DxcSliderComponent.prototype, "showLimitsValues", {
        get: /**
         * @return {?}
         */
        function () { return this._showLimitsValues; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._showLimitsValues = coerceBooleanProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcSliderComponent.prototype, "showInput", {
        get: /**
         * @return {?}
         */
        function () { return this._showInput; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._showInput = coerceBooleanProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    DxcSliderComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedValue = this.value;
        this.updateStyles(this.defaultInputs.getValue());
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcSliderComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        this.tickInterval = this.step > 1 ? 1 : 0;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        this.isDisabled = this.disabled;
        this.renderedValue = this.value;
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
        this.updateStyles(this.defaultInputs.getValue());
    };
    /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    DxcSliderComponent.prototype.updateStyles = /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        this.className = "" + this.getDynamicStyle(inputs);
        this.minValueClass = "" + this.getMinLabelContainerClass();
        this.maxValueClass = "" + this.getMaxLabelContainerClass(inputs);
    };
    /**
     * Executed while  slider value moves or when user press a key in input
     *  @param $event
     */
    /**
     * Executed while  slider value moves or when user press a key in input
     * @param {?} $event
     * @return {?}
     */
    DxcSliderComponent.prototype.valueChanged = /**
     * Executed while  slider value moves or when user press a key in input
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        /** @type {?} */
        var newValue = ($event.target ? $event.target.value : $event.value) * 1;
        newValue = (newValue < this.minValue ? this.minValue : newValue);
        newValue = (newValue > this.maxValue ? this.maxValue : newValue);
        this.onChange.emit(newValue);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = newValue;
        }
        else {
            $event.value = this.renderedValue;
            $event.source._value = this.renderedValue;
            $event.source._percent = this.renderedValue / 100;
        }
    };
    /**
     * controlled dxc-input behaviour
     *
     * @param $event
     */
    /**
     * controlled dxc-input behaviour
     *
     * @param {?} $event
     * @return {?}
     */
    DxcSliderComponent.prototype.inputValueChanged = /**
     * controlled dxc-input behaviour
     *
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        /** @type {?} */
        var newValue = $event * 1;
        newValue = (newValue < this.minValue ? this.minValue : newValue);
        newValue = (newValue > this.maxValue ? this.maxValue : newValue);
        this.onChange.emit(newValue);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = newValue;
        }
    };
    /**
     *  Eexecuted once the user has ended dragging
     * @param $event
     */
    /**
     *  Eexecuted once the user has ended dragging
     * @param {?} $event
     * @return {?}
     */
    DxcSliderComponent.prototype.mouseUp = /**
     *  Eexecuted once the user has ended dragging
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onDragEnd.emit(this.renderedValue);
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcSliderComponent.prototype.calculateWidth = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcSliderComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      display: flex;\n      align-items: center;\n      ", "\n      ", "\n      &.disabled {\n        cursor: not-allowed;\n        input {\n          cursor: not-allowed;\n        }\n      }\n      .disabled-span {\n        opacity: 0.54;\n      }\n      mat-slider {\n        flex-grow: 1;\n\n        .mat-slider-ticks-container {\n          height: 4px;\n          top: -1px;\n        }\n        .mat-slider-track-wrapper,\n        .mat-slider-track-background,\n        .mat-slider-wrapper {\n          height: 1px;\n          background-color: var(--lightGrey, #D9D9D9);\n        }\n        .mat-slider-track-background {\n          opacity: 0.54;\n        }\n\n        &:not(.mat-slider-disabled) {\n          &.mat-slider-sliding {\n            .mat-slider-thumb {\n              cursor: grabbing;\n              transform: scale(1);\n            }\n          }\n          &.cdk-focused:not(.mat-slider-sliding) {\n            .mat-slider-thumb {\n              transform: scale(0.7);\n            }\n            .mat-slider-focus-ring {\n              transform: scale(1.4);\n            }\n          }\n          &.mat-slider-has-ticks {\n            .mat-slider-ticks {\n              opacity: 1 !important;\n            }\n          }\n        }\n\n        &.mat-slider-disabled {\n          .mat-slider-thumb {\n            transform: scale(0.7) !important;\n          }\n        }\n      }\n\n    "], ["\n      display: flex;\n      align-items: center;\n      ", "\n      ", "\n      &.disabled {\n        cursor: not-allowed;\n        input {\n          cursor: not-allowed;\n        }\n      }\n      .disabled-span {\n        opacity: 0.54;\n      }\n      mat-slider {\n        flex-grow: 1;\n\n        .mat-slider-ticks-container {\n          height: 4px;\n          top: -1px;\n        }\n        .mat-slider-track-wrapper,\n        .mat-slider-track-background,\n        .mat-slider-wrapper {\n          height: 1px;\n          background-color: var(--lightGrey, #D9D9D9);\n        }\n        .mat-slider-track-background {\n          opacity: 0.54;\n        }\n\n        &:not(.mat-slider-disabled) {\n          &.mat-slider-sliding {\n            .mat-slider-thumb {\n              cursor: grabbing;\n              transform: scale(1);\n            }\n          }\n          &.cdk-focused:not(.mat-slider-sliding) {\n            .mat-slider-thumb {\n              transform: scale(0.7);\n            }\n            .mat-slider-focus-ring {\n              transform: scale(1.4);\n            }\n          }\n          &.mat-slider-has-ticks {\n            .mat-slider-ticks {\n              opacity: 1 !important;\n            }\n          }\n        }\n\n        &.mat-slider-disabled {\n          .mat-slider-thumb {\n            transform: scale(0.7) !important;\n          }\n        }\n      }\n\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin));
    };
    /**
     * @return {?}
     */
    DxcSliderComponent.prototype.getMinLabelContainerClass = /**
     * @return {?}
     */
    function () {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["    \n      font-size: 16px;\n      margin-right: 15px;\n    "], ["    \n      font-size: 16px;\n      margin-right: 15px;\n    "])));
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcSliderComponent.prototype.getMaxLabelContainerClass = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["    \n      font-size: 16px;\n      margin-left: ", ";\n    "], ["    \n      font-size: 16px;\n      margin-left: ", ";\n    "])), inputs.step === 1 ? "15px" : "20px");
    };
    DxcSliderComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-slider",
                    template: "<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"minValueClass\"> {{ minValue }}</span>\r\n<mat-slider\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value]=\"renderedValue\"\r\n  [tickInterval]=\"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n></mat-slider>\r\n<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"maxValueClass\"> {{ maxValue }}</span>\r\n<dxc-input-text *ngIf=\"showInput\"\r\n  [value]=\"renderedValue\"\r\n  [name]=\"name\"\r\n  [theme]=\"theme\"\r\n  [disabled]=\"disabled\"\r\n  (onChange)=\"inputValueChanged($event)\"\r\n  [size]=\"'small'\"\r\n  [margin]=\"inputMargin\"\r\n></dxc-input-text>\r\n\r\n\r\n",
                    providers: [CssUtils],
                    styles: [":host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{opacity:.54;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#000,#000 4px 4px,transparent 2px,#e2141400);height:4px}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-wrapper{opacity:1;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled).mat-slider-sliding ::ng-deep .mat-slider-thumb{box-shadow:0 3px 3px 0 rgba(0,0,0,.16)}:host.dxc-light mat-slider:not(.mat-slider-disabled).cdk-focused:not(.mat-slider-sliding) ::ng-deep .mat-slider-focus-ring{opacity:.1;background-color:var(--darkGrey,#666)}:host.dxc-light mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb{transform:scale(.7)!important;border-color:var(--lightGrey,#d9d9d9)!important;background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#fff,rgba(255,255,255,.7) 4px,transparent 0,transparent);height:4px}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{border:none;background-color:var(--white,#fff)}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{background-color:var(--lightGrey,#d9d9d9);opacity:.54}:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-wrapper{background-color:var(--darkGrey,#666);border:none}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{transform:scale(.7)}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-focus-ring{transform:scale(1.4);opacity:.3;background-color:var(--white,#fff)}:host.dxc-dark mat-slider.mat-slider-sliding ::ng-deep .mat-slider-thumb{background-color:var(--yellow,#ffed00);box-shadow:0 3px 3px 0 rgba(255,255,255,.2)}:host.dxc-dark input,:host.dxc-dark span{color:var(--white,#fff)}:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-ripple,:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}"]
                }] }
    ];
    /** @nocollapse */
    DxcSliderComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcSliderComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
        isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
        isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
        minValue: [{ type: Input }],
        maxValue: [{ type: Input }],
        step: [{ type: Input }],
        showLimitsValues: [{ type: Input }],
        showInput: [{ type: Input }],
        theme: [{ type: Input }],
        value: [{ type: Input }],
        name: [{ type: Input }],
        disabled: [{ type: Input }],
        required: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        onDragEnd: [{ type: Output }],
        onChange: [{ type: Output }]
    };
    return DxcSliderComponent;
}());
export { DxcSliderComponent };
if (false) {
    /** @type {?} */
    DxcSliderComponent.prototype.className;
    /** @type {?} */
    DxcSliderComponent.prototype.isLight;
    /** @type {?} */
    DxcSliderComponent.prototype.isDark;
    /** @type {?} */
    DxcSliderComponent.prototype.isDisabled;
    /** @type {?} */
    DxcSliderComponent.prototype.minValue;
    /** @type {?} */
    DxcSliderComponent.prototype.maxValue;
    /** @type {?} */
    DxcSliderComponent.prototype.step;
    /**
     * @type {?}
     * @private
     */
    DxcSliderComponent.prototype._showLimitsValues;
    /**
     * @type {?}
     * @private
     */
    DxcSliderComponent.prototype._showInput;
    /** @type {?} */
    DxcSliderComponent.prototype.theme;
    /** @type {?} */
    DxcSliderComponent.prototype.value;
    /** @type {?} */
    DxcSliderComponent.prototype.name;
    /** @type {?} */
    DxcSliderComponent.prototype.disabled;
    /** @type {?} */
    DxcSliderComponent.prototype.required;
    /** @type {?} */
    DxcSliderComponent.prototype.margin;
    /** @type {?} */
    DxcSliderComponent.prototype.size;
    /** @type {?} */
    DxcSliderComponent.prototype.onDragEnd;
    /** @type {?} */
    DxcSliderComponent.prototype.onChange;
    /** @type {?} */
    DxcSliderComponent.prototype.tickInterval;
    /** @type {?} */
    DxcSliderComponent.prototype.renderedValue;
    /** @type {?} */
    DxcSliderComponent.prototype.minValueClass;
    /** @type {?} */
    DxcSliderComponent.prototype.maxValueClass;
    /** @type {?} */
    DxcSliderComponent.prototype.inputMargin;
    /** @type {?} */
    DxcSliderComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcSliderComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcSliderComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNsaWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtc2xpZGVyL2R4Yy1zbGlkZXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUlaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBRTlEO0lBMEVFLDRCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQS9ESCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDeEIsZUFBVSxHQUFZLEtBQUssQ0FBQzs7UUFHbEQsYUFBUSxHQUFXLENBQUMsQ0FBQztRQUNyQixhQUFRLEdBQVcsR0FBRyxDQUFDO1FBQ3ZCLFNBQUksR0FBVyxDQUFDLENBQUM7UUFNbEIsc0JBQWlCLEdBQUcsS0FBSyxDQUFDO1FBTzFCLGVBQVUsR0FBRyxLQUFLLENBQUM7UUFFbEIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQVN2QixjQUFTLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDdkQsYUFBUSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBT2hFLGdCQUFXLEdBQUUsRUFBQyxJQUFJLEVBQUUsUUFBUSxFQUFFLEdBQUcsRUFBQyxTQUFTLEVBQUMsQ0FBQztRQUU3QyxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFFBQVEsRUFBRSxDQUFDO1lBQ1gsUUFBUSxFQUFFLEdBQUc7WUFDYixJQUFJLEVBQUUsQ0FBQztZQUNQLGdCQUFnQixFQUFFLEtBQUs7WUFDdkIsU0FBUyxFQUFFLEtBQUs7WUFDaEIsS0FBSyxFQUFFLENBQUM7WUFDUixLQUFLLEVBQUUsT0FBTztZQUNkLElBQUksRUFBRSxJQUFJO1lBQ1YsUUFBUSxFQUFFLEtBQUs7WUFDZixRQUFRLEVBQUUsS0FBSztZQUNmLE1BQU0sRUFBRSxJQUFJO1lBQ1osSUFBSSxFQUFFLElBQUk7U0FDWCxDQUFDLENBQUM7UUFFSCxVQUFLLEdBQUc7WUFDTixNQUFNLEVBQUUsT0FBTztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFBVSxFQUFFLE1BQU07WUFDbEIsVUFBVSxFQUFFLE9BQU87U0FDcEIsQ0FBQztJQUVvQyxDQUFDO0lBdkR2QyxzQkFDSSxnREFBZ0I7Ozs7UUFEcEIsY0FDa0MsT0FBTyxJQUFJLENBQUMsaUJBQWlCLENBQUMsQ0FBQyxDQUFDOzs7OztRQUNsRSxVQUFxQixLQUFjO1lBQ2pDLElBQUksQ0FBQyxpQkFBaUIsR0FBRyxxQkFBcUIsQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUN4RCxDQUFDOzs7T0FIaUU7SUFNbEUsc0JBQ0kseUNBQVM7Ozs7UUFEYixjQUMyQixPQUFPLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDOzs7OztRQUNwRCxVQUFjLEtBQWM7WUFDMUIsSUFBSSxDQUFDLFVBQVUsR0FBRyxxQkFBcUIsQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNqRCxDQUFDOzs7T0FIbUQ7Ozs7SUFpRHBELHFDQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxhQUFhLEdBQUcsSUFBSSxDQUFDLEtBQUssQ0FBQztRQUVoQyxJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsQ0FBQztRQUNqRCxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1lBQ3JCLElBQUksQ0FBQyxNQUFNLEdBQUcsSUFBSSxDQUFDO1NBQ3BCO2FBQU07WUFDTCxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQztZQUNwQixJQUFJLENBQUMsTUFBTSxHQUFHLEtBQUssQ0FBQztTQUNyQjtJQUNILENBQUM7Ozs7O0lBRU0sd0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7UUFFdkMsSUFBSSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUMsSUFBSSxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7UUFDMUMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztZQUNyQixJQUFJLENBQUMsTUFBTSxHQUFHLElBQUksQ0FBQztTQUNwQjthQUFNO1lBQ0wsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUM7WUFDcEIsSUFBSSxDQUFDLE1BQU0sR0FBRyxLQUFLLENBQUM7U0FDckI7UUFDRCxJQUFJLENBQUMsVUFBVSxHQUFHLElBQUksQ0FBQyxRQUFRLENBQUM7UUFDaEMsSUFBSSxDQUFDLGFBQWEsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFBOztZQUN6QixNQUFNLEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxNQUFNOzs7OztRQUFDLFVBQUMsTUFBTSxFQUFFLElBQUk7WUFDdEQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxHQUFFLEVBQUUsQ0FBQztRQUNOLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxzQkFBTSxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFLLE1BQU0sRUFBRyxDQUFDO1FBQ3pFLElBQUksQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxDQUFDO0lBQ25ELENBQUM7Ozs7OztJQUVPLHlDQUFZOzs7OztJQUFwQixVQUFxQixNQUFXO1FBQzlCLElBQUksQ0FBQyxTQUFTLEdBQUcsS0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLE1BQU0sQ0FBRyxDQUFDO1FBQ25ELElBQUksQ0FBQyxhQUFhLEdBQUcsS0FBRyxJQUFJLENBQUMseUJBQXlCLEVBQUksQ0FBQztRQUMzRCxJQUFJLENBQUMsYUFBYSxHQUFHLEtBQUcsSUFBSSxDQUFDLHlCQUF5QixDQUFDLE1BQU0sQ0FBRyxDQUFDO0lBQ25FLENBQUM7SUFDRDs7O09BR0c7Ozs7OztJQUNJLHlDQUFZOzs7OztJQUFuQixVQUFvQixNQUFXOztZQUN6QixRQUFRLEdBQUcsQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxHQUFDLENBQUM7UUFDckUsUUFBUSxHQUFHLENBQUMsUUFBUSxHQUFHLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLFFBQVEsQ0FBQyxDQUFDO1FBQ2pFLFFBQVEsR0FBRyxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxRQUFRLENBQUMsQ0FBQztRQUVqRSxJQUFJLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQztRQUM3QixJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssU0FBUyxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssSUFBSSxFQUFDO1lBQ2xELElBQUksQ0FBQyxhQUFhLEdBQUcsUUFBUSxDQUFDO1NBQy9CO2FBQUk7WUFDSCxNQUFNLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUM7WUFDbEMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxNQUFNLEdBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQztZQUN4QyxNQUFNLENBQUMsTUFBTSxDQUFDLFFBQVEsR0FBQyxJQUFJLENBQUMsYUFBYSxHQUFDLEdBQUcsQ0FBQztTQUMvQztJQUNILENBQUM7SUFFRDs7OztPQUlHOzs7Ozs7O0lBQ0ksOENBQWlCOzs7Ozs7SUFBeEIsVUFBeUIsTUFBVzs7WUFDOUIsUUFBUSxHQUFHLE1BQU0sR0FBRyxDQUFDO1FBQ3pCLFFBQVEsR0FBRyxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxRQUFRLENBQUMsQ0FBQztRQUNqRSxRQUFRLEdBQUcsQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsUUFBUSxDQUFDLENBQUM7UUFFakUsSUFBSSxDQUFDLFFBQVEsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUM7UUFDN0IsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLFNBQVMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLElBQUksRUFBQztZQUNsRCxJQUFJLENBQUMsYUFBYSxHQUFHLFFBQVEsQ0FBQztTQUMvQjtJQUNILENBQUM7SUFFRDs7O09BR0c7Ozs7OztJQUNJLG9DQUFPOzs7OztJQUFkLFVBQWUsTUFBTTtRQUNuQixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7Ozs7SUFFRCwyQ0FBYzs7OztJQUFkLFVBQWUsTUFBTTtRQUNuQixJQUFJLE1BQU0sQ0FBQyxJQUFJLEtBQUssWUFBWSxFQUFFO1lBQ2hDLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLEtBQUssRUFBRSxNQUFNLENBQUMsQ0FBQztTQUN0RDtRQUNELE9BQU8sR0FBRyx1R0FBQSxpQkFDQyxFQUF1QixTQUNqQyxLQURVLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxFQUNoQztJQUNKLENBQUM7Ozs7O0lBRUQsNENBQWU7Ozs7SUFBZixVQUFnQixNQUFNO1FBQ3BCLE9BQU8sR0FBRyxpOUNBQUEsNERBR04sRUFBMkIsVUFDM0IsRUFBb0MsNHpDQXdEdkMsS0F6REcsSUFBSSxDQUFDLGNBQWMsQ0FBQyxNQUFNLENBQUMsRUFDM0IsSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxFQXdEdEM7SUFDSixDQUFDOzs7O0lBRUQsc0RBQXlCOzs7SUFBekI7UUFDRSxPQUFPLEdBQUcsMElBQUEsK0RBR1QsS0FBQztJQUFBLENBQUM7Ozs7O0lBRUwsc0RBQXlCOzs7O0lBQXpCLFVBQTBCLE1BQVc7UUFDbkMsT0FBTyxHQUFHLHlJQUFBLG1EQUVPLEVBQW1DLFNBQ25ELEtBRGdCLE1BQU0sQ0FBQyxJQUFJLEtBQUssQ0FBQyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLE1BQU0sRUFDbEQ7SUFBQSxDQUFDOztnQkFoUE4sU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxZQUFZO29CQUN0QixxekJBQTBDO29CQUsxQyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2lCQUN0Qjs7OztnQkFYUSxRQUFROzs7NEJBYWQsV0FBVyxTQUFDLE9BQU87MEJBQ25CLFdBQVcsU0FBQyxpQkFBaUI7eUJBQzdCLFdBQVcsU0FBQyxnQkFBZ0I7NkJBQzVCLFdBQVcsU0FBQyxnQkFBZ0I7MkJBRzVCLEtBQUs7MkJBQ0wsS0FBSzt1QkFDTCxLQUFLO21DQUNMLEtBQUs7NEJBT0wsS0FBSzt3QkFPTCxLQUFLO3dCQUVMLEtBQUs7dUJBQ0wsS0FBSzsyQkFDTCxLQUFLOzJCQUNMLEtBQUs7eUJBQ0wsS0FBSzt1QkFDTCxLQUFLOzRCQUVMLE1BQU07MkJBQ04sTUFBTTs7SUF1TVQseUJBQUM7Q0FBQSxBQWxQRCxJQWtQQztTQXpPWSxrQkFBa0I7OztJQUM3Qix1Q0FBZ0M7O0lBQ2hDLHFDQUF3RDs7SUFDeEQsb0NBQXVEOztJQUN2RCx3Q0FBMkQ7O0lBRzNELHNDQUE4Qjs7SUFDOUIsc0NBQWdDOztJQUNoQyxrQ0FBMEI7Ozs7O0lBTTFCLCtDQUFrQzs7Ozs7SUFPbEMsd0NBQTJCOztJQUUzQixtQ0FBaUM7O0lBRWpDLG1DQUF1Qjs7SUFDdkIsa0NBQXNCOztJQUN0QixzQ0FBMkI7O0lBQzNCLHNDQUEyQjs7SUFDM0Isb0NBQXFCOztJQUNyQixrQ0FBc0I7O0lBRXRCLHVDQUFpRTs7SUFDakUsc0NBQWdFOztJQUVoRSwwQ0FBa0I7O0lBQ2xCLDJDQUFzQjs7SUFFdEIsMkNBQW1COztJQUNuQiwyQ0FBbUI7O0lBQ25CLHlDQUE2Qzs7SUFFN0MsMkNBYUc7O0lBRUgsbUNBS0U7Ozs7O0lBRVUsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgT25Jbml0LFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBjb2VyY2VCb29sZWFuUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXNsaWRlclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXNsaWRlci5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1zbGlkZXIuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXNsaWRlci5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU2xpZGVyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGlzYWJsZWRcIikgaXNEaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICAvL0RlZmF1bHQgdmFsdWVzXHJcbiAgQElucHV0KCkgbWluVmFsdWU6IG51bWJlciA9IDA7XHJcbiAgQElucHV0KCkgbWF4VmFsdWU6IG51bWJlciA9IDEwMDtcclxuICBASW5wdXQoKSBzdGVwOiBudW1iZXIgPSAxO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNob3dMaW1pdHNWYWx1ZXMoKTogYm9vbGVhbiB7IHJldHVybiB0aGlzLl9zaG93TGltaXRzVmFsdWVzOyB9XHJcbiAgc2V0IHNob3dMaW1pdHNWYWx1ZXModmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX3Nob3dMaW1pdHNWYWx1ZXMgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9zaG93TGltaXRzVmFsdWVzID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNob3dJbnB1dCgpOiBib29sZWFuIHsgcmV0dXJuIHRoaXMuX3Nob3dJbnB1dDsgfVxyXG4gIHNldCBzaG93SW5wdXQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX3Nob3dJbnB1dCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3Nob3dJbnB1dCA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG5cclxuICBASW5wdXQoKSB2YWx1ZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkRyYWdFbmQ6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICB0aWNrSW50ZXJ2YWw6IGFueTtcclxuICByZW5kZXJlZFZhbHVlOiBudW1iZXI7XHJcbiAgXHJcbiAgbWluVmFsdWVDbGFzczogYW55O1xyXG4gIG1heFZhbHVlQ2xhc3M6IGFueTtcclxuICBpbnB1dE1hcmdpbj0ge2xlZnQ6ICdtZWRpdW0nLCB0b3A6J3h4c21hbGwnfTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtaW5WYWx1ZTogMCxcclxuICAgIG1heFZhbHVlOiAxMDAsXHJcbiAgICBzdGVwOiAxLFxyXG4gICAgc2hvd0xpbWl0c1ZhbHVlczogZmFsc2UsXHJcbiAgICBzaG93SW5wdXQ6IGZhbHNlLFxyXG4gICAgdmFsdWU6IDAsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IG51bGxcclxuICB9KTtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcblxyXG4gICAgdGhpcy51cGRhdGVTdHlsZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIFxyXG4gICAgdGhpcy50aWNrSW50ZXJ2YWwgPSB0aGlzLnN0ZXAgPiAxID8gMSA6IDA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZVxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLnVwZGF0ZVN0eWxlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHVwZGF0ZVN0eWxlcyhpbnB1dHM6IGFueSkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZShpbnB1dHMpfWA7XHJcbiAgICB0aGlzLm1pblZhbHVlQ2xhc3MgPSBgJHt0aGlzLmdldE1pbkxhYmVsQ29udGFpbmVyQ2xhc3MoKX1gO1xyXG4gICAgdGhpcy5tYXhWYWx1ZUNsYXNzID0gYCR7dGhpcy5nZXRNYXhMYWJlbENvbnRhaW5lckNsYXNzKGlucHV0cyl9YDtcclxuICB9XHJcbiAgLyoqXHJcbiAgICogRXhlY3V0ZWQgd2hpbGUgIHNsaWRlciB2YWx1ZSBtb3ZlcyBvciB3aGVuIHVzZXIgcHJlc3MgYSBrZXkgaW4gaW5wdXRcclxuICAgKiAgQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyB2YWx1ZUNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIGxldCBuZXdWYWx1ZSA9ICgkZXZlbnQudGFyZ2V0ID8gJGV2ZW50LnRhcmdldC52YWx1ZSA6ICRldmVudC52YWx1ZSkqMTtcclxuICAgIG5ld1ZhbHVlID0gKG5ld1ZhbHVlIDwgdGhpcy5taW5WYWx1ZSA/IHRoaXMubWluVmFsdWUgOiBuZXdWYWx1ZSk7XHJcbiAgICBuZXdWYWx1ZSA9IChuZXdWYWx1ZSA+IHRoaXMubWF4VmFsdWUgPyB0aGlzLm1heFZhbHVlIDogbmV3VmFsdWUpO1xyXG4gICAgICAgIFxyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KG5ld1ZhbHVlKTtcclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCl7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IG5ld1ZhbHVlO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgICRldmVudC52YWx1ZSA9IHRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgICAgJGV2ZW50LnNvdXJjZS5fdmFsdWU9dGhpcy5yZW5kZXJlZFZhbHVlO1xyXG4gICAgICAkZXZlbnQuc291cmNlLl9wZXJjZW50PXRoaXMucmVuZGVyZWRWYWx1ZS8xMDA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBjb250cm9sbGVkIGR4Yy1pbnB1dCBiZWhhdmlvdXJcclxuICAgKiBcclxuICAgKiBAcGFyYW0gJGV2ZW50XHJcbiAgICovXHJcbiAgcHVibGljIGlucHV0VmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICBsZXQgbmV3VmFsdWUgPSAkZXZlbnQgKiAxO1xyXG4gICAgbmV3VmFsdWUgPSAobmV3VmFsdWUgPCB0aGlzLm1pblZhbHVlID8gdGhpcy5taW5WYWx1ZSA6IG5ld1ZhbHVlKTtcclxuICAgIG5ld1ZhbHVlID0gKG5ld1ZhbHVlID4gdGhpcy5tYXhWYWx1ZSA/IHRoaXMubWF4VmFsdWUgOiBuZXdWYWx1ZSk7XHJcbiAgICAgICAgXHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQobmV3VmFsdWUpO1xyXG4gICAgaWYgKHRoaXMudmFsdWUgPT09IHVuZGVmaW5lZCB8fCB0aGlzLnZhbHVlID09PSBudWxsKXtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gbmV3VmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiAgRWV4ZWN1dGVkIG9uY2UgdGhlIHVzZXIgaGFzIGVuZGVkIGRyYWdnaW5nXHJcbiAgICogQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyBtb3VzZVVwKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkRyYWdFbmQuZW1pdCh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoaW5wdXRzKSB7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIGlucHV0IHtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5kaXNhYmxlZC1zcGFuIHtcclxuICAgICAgICBvcGFjaXR5OiAwLjU0O1xyXG4gICAgICB9XHJcbiAgICAgIG1hdC1zbGlkZXIge1xyXG4gICAgICAgIGZsZXgtZ3JvdzogMTtcclxuXHJcbiAgICAgICAgLm1hdC1zbGlkZXItdGlja3MtY29udGFpbmVyIHtcclxuICAgICAgICAgIGhlaWdodDogNHB4O1xyXG4gICAgICAgICAgdG9wOiAtMXB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LXNsaWRlci10cmFjay13cmFwcGVyLFxyXG4gICAgICAgIC5tYXQtc2xpZGVyLXRyYWNrLWJhY2tncm91bmQsXHJcbiAgICAgICAgLm1hdC1zbGlkZXItd3JhcHBlciB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDFweDtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtc2xpZGVyLXRyYWNrLWJhY2tncm91bmQge1xyXG4gICAgICAgICAgb3BhY2l0eTogMC41NDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICY6bm90KC5tYXQtc2xpZGVyLWRpc2FibGVkKSB7XHJcbiAgICAgICAgICAmLm1hdC1zbGlkZXItc2xpZGluZyB7XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLXRodW1iIHtcclxuICAgICAgICAgICAgICBjdXJzb3I6IGdyYWJiaW5nO1xyXG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgICYuY2RrLWZvY3VzZWQ6bm90KC5tYXQtc2xpZGVyLXNsaWRpbmcpIHtcclxuICAgICAgICAgICAgLm1hdC1zbGlkZXItdGh1bWIge1xyXG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMC43KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAubWF0LXNsaWRlci1mb2N1cy1yaW5nIHtcclxuICAgICAgICAgICAgICB0cmFuc2Zvcm06IHNjYWxlKDEuNCk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgICYubWF0LXNsaWRlci1oYXMtdGlja3Mge1xyXG4gICAgICAgICAgICAubWF0LXNsaWRlci10aWNrcyB7XHJcbiAgICAgICAgICAgICAgb3BhY2l0eTogMSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmLm1hdC1zbGlkZXItZGlzYWJsZWQge1xyXG4gICAgICAgICAgLm1hdC1zbGlkZXItdGh1bWIge1xyXG4gICAgICAgICAgICB0cmFuc2Zvcm06IHNjYWxlKDAuNykgIWltcG9ydGFudDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0TWluTGFiZWxDb250YWluZXJDbGFzcygpIHsgXHJcbiAgICByZXR1cm4gY3NzYCAgICBcclxuICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICBtYXJnaW4tcmlnaHQ6IDE1cHg7XHJcbiAgICBgO31cclxuXHJcbiAgZ2V0TWF4TGFiZWxDb250YWluZXJDbGFzcyhpbnB1dHM6IGFueSkgeyBcclxuICAgIHJldHVybiBjc3NgICAgIFxyXG4gICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgIG1hcmdpbi1sZWZ0OiAke2lucHV0cy5zdGVwID09PSAxID8gXCIxNXB4XCIgOiBcIjIwcHhcIn07XHJcbiAgICBgO31cclxuICAgIFxyXG59XHJcbiJdfQ==