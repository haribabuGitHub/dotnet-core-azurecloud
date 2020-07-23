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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNsaWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXNsaWRlci9keGMtc2xpZGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFJWixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUU5RDtJQTBFRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUEvREgsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ3hCLGVBQVUsR0FBWSxLQUFLLENBQUM7O1FBR2xELGFBQVEsR0FBVyxDQUFDLENBQUM7UUFDckIsYUFBUSxHQUFXLEdBQUcsQ0FBQztRQUN2QixTQUFJLEdBQVcsQ0FBQyxDQUFDO1FBTWxCLHNCQUFpQixHQUFHLEtBQUssQ0FBQztRQU8xQixlQUFVLEdBQUcsS0FBSyxDQUFDO1FBRWxCLFVBQUssR0FBVyxPQUFPLENBQUM7UUFTdkIsY0FBUyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3ZELGFBQVEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU9oRSxnQkFBVyxHQUFFLEVBQUMsSUFBSSxFQUFFLFFBQVEsRUFBRSxHQUFHLEVBQUMsU0FBUyxFQUFDLENBQUM7UUFFN0Msa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxRQUFRLEVBQUUsQ0FBQztZQUNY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RDs7SUFDdkQsd0NBQTJEOztJQUczRCxzQ0FBOEI7O0lBQzlCLHNDQUFnQzs7SUFDaEMsa0NBQTBCOzs7OztJQU0xQiwrQ0FBa0M7Ozs7O0lBT2xDLHdDQUEyQjs7SUFFM0IsbUNBQWlDOztJQUVqQyxtQ0FBdUI7O0lBQ3ZCLGtDQUFzQjs7SUFDdEIsc0NBQTJCOztJQUMzQixzQ0FBMkI7O0lBQzNCLG9DQUFxQjs7SUFDckIsa0NBQXNCOztJQUV0Qix1Q0FBaUU7O0lBQ2pFLHNDQUFnRTs7SUFFaEUsMENBQWtCOztJQUNsQiwyQ0FBc0I7O0lBRXRCLDJDQUFtQjs7SUFDbkIsMkNBQW1COztJQUNuQix5Q0FBNkM7O0lBRTdDLDJDQWFHOztJQUVILG1DQUtFOzs7OztJQUVVLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIE9uSW5pdCxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1zbGlkZXJcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1zbGlkZXIuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtbGlnaHQtc2xpZGVyLnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1zbGlkZXIuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1NsaWRlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIG1pblZhbHVlOiBudW1iZXIgPSAwO1xyXG4gIEBJbnB1dCgpIG1heFZhbHVlOiBudW1iZXIgPSAxMDA7XHJcbiAgQElucHV0KCkgc3RlcDogbnVtYmVyID0gMTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzaG93TGltaXRzVmFsdWVzKCk6IGJvb2xlYW4geyByZXR1cm4gdGhpcy5fc2hvd0xpbWl0c1ZhbHVlczsgfVxyXG4gIHNldCBzaG93TGltaXRzVmFsdWVzKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9zaG93TGltaXRzVmFsdWVzID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfc2hvd0xpbWl0c1ZhbHVlcyA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBzaG93SW5wdXQoKTogYm9vbGVhbiB7IHJldHVybiB0aGlzLl9zaG93SW5wdXQ7IH1cclxuICBzZXQgc2hvd0lucHV0KHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9zaG93SW5wdXQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9zaG93SW5wdXQgPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuXHJcbiAgQElucHV0KCkgdmFsdWU6IG51bWJlcjtcclxuICBASW5wdXQoKSBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG5cclxuICBAT3V0cHV0KCkgb25EcmFnRW5kOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgdGlja0ludGVydmFsOiBhbnk7XHJcbiAgcmVuZGVyZWRWYWx1ZTogbnVtYmVyO1xyXG4gIFxyXG4gIG1pblZhbHVlQ2xhc3M6IGFueTtcclxuICBtYXhWYWx1ZUNsYXNzOiBhbnk7XHJcbiAgaW5wdXRNYXJnaW49IHtsZWZ0OiAnbWVkaXVtJywgdG9wOid4eHNtYWxsJ307XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbWluVmFsdWU6IDAsXHJcbiAgICBtYXhWYWx1ZTogMTAwLFxyXG4gICAgc3RlcDogMSxcclxuICAgIHNob3dMaW1pdHNWYWx1ZXM6IGZhbHNlLFxyXG4gICAgc2hvd0lucHV0OiBmYWxzZSxcclxuICAgIHZhbHVlOiAwLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBudWxsXHJcbiAgfSk7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlO1xyXG5cclxuICAgIHRoaXMudXBkYXRlU3R5bGVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBcclxuICAgIHRoaXMudGlja0ludGVydmFsID0gdGhpcy5zdGVwID4gMSA/IDEgOiAwO1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0Rpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWVcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy51cGRhdGVTdHlsZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSB1cGRhdGVTdHlsZXMoaW5wdXRzOiBhbnkpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoaW5wdXRzKX1gO1xyXG4gICAgdGhpcy5taW5WYWx1ZUNsYXNzID0gYCR7dGhpcy5nZXRNaW5MYWJlbENvbnRhaW5lckNsYXNzKCl9YDtcclxuICAgIHRoaXMubWF4VmFsdWVDbGFzcyA9IGAke3RoaXMuZ2V0TWF4TGFiZWxDb250YWluZXJDbGFzcyhpbnB1dHMpfWA7XHJcbiAgfVxyXG4gIC8qKlxyXG4gICAqIEV4ZWN1dGVkIHdoaWxlICBzbGlkZXIgdmFsdWUgbW92ZXMgb3Igd2hlbiB1c2VyIHByZXNzIGEga2V5IGluIGlucHV0XHJcbiAgICogIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgdmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICBsZXQgbmV3VmFsdWUgPSAoJGV2ZW50LnRhcmdldCA/ICRldmVudC50YXJnZXQudmFsdWUgOiAkZXZlbnQudmFsdWUpKjE7XHJcbiAgICBuZXdWYWx1ZSA9IChuZXdWYWx1ZSA8IHRoaXMubWluVmFsdWUgPyB0aGlzLm1pblZhbHVlIDogbmV3VmFsdWUpO1xyXG4gICAgbmV3VmFsdWUgPSAobmV3VmFsdWUgPiB0aGlzLm1heFZhbHVlID8gdGhpcy5tYXhWYWx1ZSA6IG5ld1ZhbHVlKTtcclxuICAgICAgICBcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdChuZXdWYWx1ZSk7XHJcbiAgICBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpe1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBuZXdWYWx1ZTtcclxuICAgIH1lbHNle1xyXG4gICAgICAkZXZlbnQudmFsdWUgPSB0aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICAgICRldmVudC5zb3VyY2UuX3ZhbHVlPXRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgICAgJGV2ZW50LnNvdXJjZS5fcGVyY2VudD10aGlzLnJlbmRlcmVkVmFsdWUvMTAwO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogY29udHJvbGxlZCBkeGMtaW5wdXQgYmVoYXZpb3VyXHJcbiAgICogXHJcbiAgICogQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyBpbnB1dFZhbHVlQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgbGV0IG5ld1ZhbHVlID0gJGV2ZW50ICogMTtcclxuICAgIG5ld1ZhbHVlID0gKG5ld1ZhbHVlIDwgdGhpcy5taW5WYWx1ZSA/IHRoaXMubWluVmFsdWUgOiBuZXdWYWx1ZSk7XHJcbiAgICBuZXdWYWx1ZSA9IChuZXdWYWx1ZSA+IHRoaXMubWF4VmFsdWUgPyB0aGlzLm1heFZhbHVlIDogbmV3VmFsdWUpO1xyXG4gICAgICAgIFxyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KG5ld1ZhbHVlKTtcclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCl7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IG5ld1ZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogIEVleGVjdXRlZCBvbmNlIHRoZSB1c2VyIGhhcyBlbmRlZCBkcmFnZ2luZ1xyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgbW91c2VVcCgkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMub25EcmFnRW5kLmVtaXQodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICBpbnB1dCB7XHJcbiAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuZGlzYWJsZWQtc3BhbiB7XHJcbiAgICAgICAgb3BhY2l0eTogMC41NDtcclxuICAgICAgfVxyXG4gICAgICBtYXQtc2xpZGVyIHtcclxuICAgICAgICBmbGV4LWdyb3c6IDE7XHJcblxyXG4gICAgICAgIC5tYXQtc2xpZGVyLXRpY2tzLWNvbnRhaW5lciB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDRweDtcclxuICAgICAgICAgIHRvcDogLTFweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1zbGlkZXItdHJhY2std3JhcHBlcixcclxuICAgICAgICAubWF0LXNsaWRlci10cmFjay1iYWNrZ3JvdW5kLFxyXG4gICAgICAgIC5tYXQtc2xpZGVyLXdyYXBwZXIge1xyXG4gICAgICAgICAgaGVpZ2h0OiAxcHg7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LXNsaWRlci10cmFjay1iYWNrZ3JvdW5kIHtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuNTQ7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmOm5vdCgubWF0LXNsaWRlci1kaXNhYmxlZCkge1xyXG4gICAgICAgICAgJi5tYXQtc2xpZGVyLXNsaWRpbmcge1xyXG4gICAgICAgICAgICAubWF0LXNsaWRlci10aHVtYiB7XHJcbiAgICAgICAgICAgICAgY3Vyc29yOiBncmFiYmluZztcclxuICAgICAgICAgICAgICB0cmFuc2Zvcm06IHNjYWxlKDEpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmLmNkay1mb2N1c2VkOm5vdCgubWF0LXNsaWRlci1zbGlkaW5nKSB7XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLXRodW1iIHtcclxuICAgICAgICAgICAgICB0cmFuc2Zvcm06IHNjYWxlKDAuNyk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgLm1hdC1zbGlkZXItZm9jdXMtcmluZyB7XHJcbiAgICAgICAgICAgICAgdHJhbnNmb3JtOiBzY2FsZSgxLjQpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmLm1hdC1zbGlkZXItaGFzLXRpY2tzIHtcclxuICAgICAgICAgICAgLm1hdC1zbGlkZXItdGlja3Mge1xyXG4gICAgICAgICAgICAgIG9wYWNpdHk6IDEgIWltcG9ydGFudDtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJi5tYXQtc2xpZGVyLWRpc2FibGVkIHtcclxuICAgICAgICAgIC5tYXQtc2xpZGVyLXRodW1iIHtcclxuICAgICAgICAgICAgdHJhbnNmb3JtOiBzY2FsZSgwLjcpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldE1pbkxhYmVsQ29udGFpbmVyQ2xhc3MoKSB7IFxyXG4gICAgcmV0dXJuIGNzc2AgICAgXHJcbiAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgbWFyZ2luLXJpZ2h0OiAxNXB4O1xyXG4gICAgYDt9XHJcblxyXG4gIGdldE1heExhYmVsQ29udGFpbmVyQ2xhc3MoaW5wdXRzOiBhbnkpIHsgXHJcbiAgICByZXR1cm4gY3NzYCAgICBcclxuICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICBtYXJnaW4tbGVmdDogJHtpbnB1dHMuc3RlcCA9PT0gMSA/IFwiMTVweFwiIDogXCIyMHB4XCJ9O1xyXG4gICAgYDt9XHJcbiAgICBcclxufVxyXG4iXX0=