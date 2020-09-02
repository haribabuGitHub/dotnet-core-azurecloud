/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dropdown/dropdown.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, forwardRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { MatSelect } from '@angular/material/select';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
var DropdownComponent = /** @class */ (function () {
    function DropdownComponent() {
        var _this = this;
        this.isLight = true;
        this.isDark = false;
        this.onlyHasIcons = false;
        this.theme = "light";
        this.disableRipple = false;
        this.disabled = false;
        this.required = false;
        this.iconPosition = "before";
        this.size = "fillParent";
        this.arialabelledby = '';
        this.onChange = new EventEmitter();
        this.onSelect = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { _this.value = val; });
        this.onTouched = (/**
         * @return {?}
         */
        function () { });
        this.iconsToShow = []; //Auxiliar property used to get iconSRC for several values
        //Auxiliar property used to get iconSRC for several values
        this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            multiple: false,
            disableRipple: true,
            disabled: false,
            required: false,
            iconPosition: "before",
            label: "",
            size: "medium"
        });
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
    }
    /**
     * @return {?}
     */
    DropdownComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        if (this.multiple) {
            this.renderedValue = this.value || [];
        }
        else {
            this.renderedValue = this.value || '';
        }
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DropdownComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DropdownComponent.prototype.valueChanged = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        if (this.multiple) {
            $event = $event.value;
            this.value = $event;
            this.onChange.emit($event);
            this.onSelect($event);
        }
        else {
            this.value = $event;
            this.onChange.emit($event);
            this.onSelect($event);
        }
    };
    /**
     * @param {?} val
     * @return {?}
     */
    DropdownComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.value = val;
        this.renderedValue = this.value;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    DropdownComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onSelect = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    DropdownComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onTouched = fn;
    };
    /**
     * @param {?} boolV
     * @return {?}
     */
    DropdownComponent.prototype.setDisabledState = /**
     * @param {?} boolV
     * @return {?}
     */
    function (boolV) {
        this.disabled = boolV;
    };
    /**
     * @param {?} item1
     * @param {?} item2
     * @return {?}
     */
    DropdownComponent.prototype.compareWithFn = /**
     * @param {?} item1
     * @param {?} item2
     * @return {?}
     */
    function (item1, item2) {
        return item1 && item2 ? (item1.value === item2.value && item1.type === item2.type) : item1 === item2;
    };
    DropdownComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-dropdown',
                    template: "<dxc-select *ngIf=\"!multiple\" role=\"combobox\" [options]=\"options\" [disabled]=\"disabled\" [value]=\"value\"\r\n  [arialabelledby]=\"arialabelledby\" [multiple]=\"multiple\" [required]=\"required\" [size]=\"size\"\r\n  (onChange)=\"valueChanged($event)\">\r\n</dxc-select>\r\n<mat-form-field appearance=\"fill\" *ngIf=\"multiple\">\r\n  <mat-select [disabled]=\"disabled\" (selectionChange)=\"valueChanged($event)\" [aria-labelledby]=\"arialabelledby\"\r\n    [compareWith]=\"compareWithFn\" multiple [value]=\"value\">\r\n    <mat-option theme role=\"option\" *ngFor=\"let option of options; index as i\" [disabled]=\"disabled\" [value]=\"option\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n</mat-form-field>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return DropdownComponent; })),
                            multi: true
                        }],
                    styles: [":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white,#fff);background:var(--black,#000)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack,#212121)}:host.dxc-dark .menu-buttom-label{color:var(--white,#fff)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white,#fff)}:host.dxc-dark button.mat-button.basic{background-color:var(--white,#fff);color:var(--black,#000);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black,#000);background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white,#fff);background:var(--darkGrey,#666)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black,#000)}"]
                }] }
    ];
    /** @nocollapse */
    DropdownComponent.ctorParameters = function () { return []; };
    DropdownComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
        isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
        onlyHasIcons: [{ type: HostBinding, args: ["class.select-icons",] }],
        theme: [{ type: Input }],
        multiple: [{ type: Input }],
        value: [{ type: Input }],
        options: [{ type: Input }],
        disableRipple: [{ type: Input }],
        disabled: [{ type: Input }],
        required: [{ type: Input }],
        name: [{ type: Input }],
        iconPosition: [{ type: Input }],
        label: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        arialabelledby: [{ type: Input }],
        onChange: [{ type: Output }],
        _dxcSelect: [{ type: ViewChild, args: ['dxcSelect', { static: false },] }]
    };
    return DropdownComponent;
}());
export { DropdownComponent };
if (false) {
    /** @type {?} */
    DropdownComponent.prototype.className;
    /** @type {?} */
    DropdownComponent.prototype.isLight;
    /** @type {?} */
    DropdownComponent.prototype.isDark;
    /** @type {?} */
    DropdownComponent.prototype.onlyHasIcons;
    /** @type {?} */
    DropdownComponent.prototype.theme;
    /** @type {?} */
    DropdownComponent.prototype.multiple;
    /** @type {?} */
    DropdownComponent.prototype.value;
    /** @type {?} */
    DropdownComponent.prototype.options;
    /** @type {?} */
    DropdownComponent.prototype.disableRipple;
    /** @type {?} */
    DropdownComponent.prototype.disabled;
    /** @type {?} */
    DropdownComponent.prototype.required;
    /** @type {?} */
    DropdownComponent.prototype.name;
    /** @type {?} */
    DropdownComponent.prototype.iconPosition;
    /** @type {?} */
    DropdownComponent.prototype.label;
    /** @type {?} */
    DropdownComponent.prototype.margin;
    /** @type {?} */
    DropdownComponent.prototype.size;
    /** @type {?} */
    DropdownComponent.prototype.arialabelledby;
    /** @type {?} */
    DropdownComponent.prototype.onChange;
    /** @type {?} */
    DropdownComponent.prototype.renderedValue;
    /** @type {?} */
    DropdownComponent.prototype.onSelect;
    /** @type {?} */
    DropdownComponent.prototype.onTouched;
    /** @type {?} */
    DropdownComponent.prototype.iconsToShow;
    /** @type {?} */
    DropdownComponent.prototype.labeltoShow;
    /** @type {?} */
    DropdownComponent.prototype._dxcSelect;
    /** @type {?} */
    DropdownComponent.prototype.defaultInputs;
    /** @type {?} */
    DropdownComponent.prototype.sizes;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHJvcGRvd24uY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9kcm9wZG93bi9kcm9wZG93bi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFHWCxTQUFTLEVBQ1QsVUFBVSxFQUNYLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQ3JELE9BQU8sRUFBRSxpQkFBaUIsRUFBd0IsTUFBTSxnQkFBZ0IsQ0FBQztBQUV6RTtJQTZERTtRQUFBLGlCQUFpQjtRQTlDZSxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDcEIsaUJBQVksR0FBWSxLQUFLLENBQUM7UUFFakQsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUl4QixrQkFBYSxHQUFZLEtBQUssQ0FBQztRQUMvQixhQUFRLEdBQVksS0FBSyxDQUFDO1FBQzFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFFMUIsaUJBQVksR0FBVyxRQUFRLENBQUM7UUFHaEMsU0FBSSxHQUFXLFlBQVksQ0FBQztRQUM1QixtQkFBYyxHQUFHLEVBQUUsQ0FBQztRQUNuQixhQUFRLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFHdkUsYUFBUTs7OztRQUFHLFVBQUMsR0FBRyxJQUFPLEtBQUksQ0FBQyxLQUFLLEdBQUcsR0FBRyxDQUFDLENBQUMsQ0FBQyxFQUFDO1FBQzFDLGNBQVM7OztRQUFHLGNBQVEsQ0FBQyxFQUFDO1FBR2YsZ0JBQVcsR0FBYSxFQUFFLENBQUMsQ0FBQywwREFBMEQ7O1FBQ3RGLGdCQUFXLEdBQWEsRUFBRSxDQUFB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QUFpQjt5QkFDN0IsV0FBVyxTQUFDLGdCQUFnQjsrQkFDNUIsV0FBVyxTQUFDLG9CQUFvQjt3QkFFaEMsS0FBSzsyQkFDTCxLQUFLO3dCQUNMLEtBQUs7MEJBQ0wsS0FBSztnQ0FDTCxLQUFLOzJCQUNMLEtBQUs7MkJBQ0wsS0FBSzt1QkFDTCxLQUFLOytCQUNMLEtBQUs7d0JBQ0wsS0FBSzt5QkFDTCxLQUFLO3VCQUNMLEtBQUs7aUNBQ0wsS0FBSzsyQkFDTCxNQUFNOzZCQVVOLFNBQVMsU0FBQyxXQUFXLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOztJQXNFM0Msd0JBQUM7Q0FBQSxBQWhIRCxJQWdIQztTQXBHWSxpQkFBaUI7OztJQUU1QixzQ0FBZ0M7O0lBQ2hDLG9DQUF3RDs7SUFDeEQsbUNBQXVEOztJQUN2RCx5Q0FBaUU7O0lBRWpFLGtDQUF3Qzs7SUFDeEMscUNBQWtDOztJQUNsQyxrQ0FBMkI7O0lBQzNCLG9DQUE0RTs7SUFDNUUsMENBQStDOztJQUMvQyxxQ0FBMEM7O0lBQzFDLHFDQUEwQzs7SUFDMUMsaUNBQTZCOztJQUM3Qix5Q0FBZ0Q7O0lBQ2hELGtDQUE4Qjs7SUFDOUIsbUNBQTRCOztJQUM1QixpQ0FBNEM7O0lBQzVDLDJDQUFvQzs7SUFDcEMscUNBQXVFOztJQUV2RSwwQ0FBbUI7O0lBQ25CLHFDQUEwQzs7SUFDMUMsc0NBQXNCOztJQUd0Qix3Q0FBa0M7O0lBQ2xDLHdDQUFpQzs7SUFFakMsdUNBQWlFOztJQUVqRSwwQ0FTRzs7SUFFSCxrQ0FLRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgVmlld0NoaWxkLFxyXG4gIGZvcndhcmRSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBpc0FycmF5IH0gZnJvbSBcInV0aWxcIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgTWF0U2VsZWN0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvc2VsZWN0JztcclxuaW1wb3J0IHsgTkdfVkFMVUVfQUNDRVNTT1IsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWRyb3Bkb3duJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHJvcGRvd24uY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgJy4vZHJvcGRvd24uY29tcG9uZW50LnNjc3MnXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IERyb3Bkb3duQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIERyb3Bkb3duQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3Muc2VsZWN0LWljb25zXCIpIG9ubHlIYXNJY29uczogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgbXVsdGlwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlOiBhbnk7XHJcbiAgQElucHV0KCkgcHVibGljIG9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlUmlwcGxlOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIHJlcXVpcmVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgaWNvblBvc2l0aW9uOiBzdHJpbmcgPSBcImJlZm9yZVwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogc3RyaW5nID0gXCJmaWxsUGFyZW50XCI7XHJcbiAgQElucHV0KCkgcHVibGljIGFyaWFsYWJlbGxlZGJ5ID0gJyc7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgcmVuZGVyZWRWYWx1ZTogYW55O1xyXG4gIG9uU2VsZWN0ID0gKHZhbCkgPT4geyB0aGlzLnZhbHVlID0gdmFsOyB9O1xyXG4gIG9uVG91Y2hlZCA9ICgpID0+IHsgfTtcclxuXHJcblxyXG4gIHB1YmxpYyBpY29uc1RvU2hvdzogc3RyaW5nW10gPSBbXTsgLy9BdXhpbGlhciBwcm9wZXJ0eSB1c2VkIHRvIGdldCBpY29uU1JDIGZvciBzZXZlcmFsIHZhbHVlc1xyXG4gIHB1YmxpYyBsYWJlbHRvU2hvdzogc3RyaW5nW10gPSBbXSAvL1RoZSB2YWx1ZSBpcyBub3QgdGhlIGNvcnJlY3QgdmFsdXIgdG8gZGlzcGxheS4gVXNlIGxhYmVsIGluc3RlYWRcclxuXHJcbiAgQFZpZXdDaGlsZCgnZHhjU2VsZWN0JywgeyBzdGF0aWM6IGZhbHNlIH0pIF9keGNTZWxlY3Q6IE1hdFNlbGVjdDtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgbXVsdGlwbGU6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogdHJ1ZSxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIGxhYmVsOiBcIlwiLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjYwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiXHJcbiAgfTtcclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5tdWx0aXBsZSkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlIHx8IFtdO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZSB8fCAnJztcclxuICAgIH1cclxuXHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHZhbHVlQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgICAgaWYodGhpcy5tdWx0aXBsZSlcclxuICAgICAgIHtcclxuICAgICAgICAkZXZlbnQgPSAkZXZlbnQudmFsdWU7XHJcbiAgICAgICAgdGhpcy52YWx1ZSA9ICRldmVudDtcclxuICAgICAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50KTtcclxuICAgICAgICB0aGlzLm9uU2VsZWN0KCRldmVudCk7XHJcbiAgICAgICB9XHJcbiAgICAgICBlbHNlXHJcbiAgICAgICB7XHJcbiAgICAgICAgdGhpcy52YWx1ZSA9ICRldmVudDtcclxuICAgICAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50KTtcclxuICAgICAgICB0aGlzLm9uU2VsZWN0KCRldmVudCk7XHJcbiAgICAgICB9XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblNlbGVjdCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUoYm9vbFYpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSBib29sVjtcclxuICB9XHJcblxyXG4gIGNvbXBhcmVXaXRoRm4oaXRlbTEsIGl0ZW0yKSB7XHJcbiAgICByZXR1cm4gaXRlbTEgJiYgaXRlbTIgPyAoaXRlbTEudmFsdWUgPT09IGl0ZW0yLnZhbHVlICYmIGl0ZW0xLnR5cGUgPT09IGl0ZW0yLnR5cGUpIDogaXRlbTEgPT09IGl0ZW0yO1xyXG4gIH1cclxuXHJcbn1cclxuIl19