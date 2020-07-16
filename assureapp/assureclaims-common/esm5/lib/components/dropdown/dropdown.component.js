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
        this.renderedValue = this.value || '';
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
        this.value = $event;
        this.onChange.emit($event);
        this.onSelect($event);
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
    DropdownComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-dropdown',
                    template: "<!-- <mat-form-field>\r\n  option {{options[0].label}} value {{options[0].value}}\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select disableOptionCentering [panelClass]=\"\r\n      onlyHasIcons && !multiple\r\n        ? 'dxc-panel-select-class panel-icons'\r\n        : !onlyHasIcons && multiple\r\n        ? 'dxc-panel-select-class multiple'\r\n        : onlyHasIcons && multiple ? 'dxc-panel-select-class panel-icons multiple' : 'dxc-panel-select-class'\r\n    \" (selectionChange)=\"valueChanged($event)\" [disableRipple]=\"disableRipple\" [required]=\"required\"\r\n     [multiple]=\"multiple\" [value]=\"renderedValue\">\r\n    <mat-option *ngFor=\"let option of options\" [value]=\"option.value\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      {{ option.label }}\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{renderedValue}}\" />\r\n</mat-form-field> -->\r\n<dxc-select [options]=\"options\" [disabled]=\"disabled\" [value]=\"value\"\r\n [multiple]=\"multiple\" [required]=\"required\" [size]=\"size\" (onChange)=\"valueChanged($event)\">\r\n</dxc-select>\r\n\r\n<!-- <dxc-select label=\"Uncontrolled\" [options]=\"optionsWithIconAndLabels\" size=\"medium\" margin=\"xsmall\"></dxc-select> -->\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHJvcGRvd24uY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2Ryb3Bkb3duL2Ryb3Bkb3duLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUdYLFNBQVMsRUFDVCxVQUFVLEVBQ1gsTUFBTSxlQUFlLENBQUM7QUFFdkIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sMEJBQTBCLENBQUM7QUFDckQsT0FBTyxFQUFFLGlCQUFpQixFQUF3QixNQUFNLGdCQUFnQixDQUFDO0FBRXpFO0lBNkRFO1FBQUEsaUJBQWlCO1FBOUNlLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUNwQixpQkFBWSxHQUFZLEtBQUssQ0FBQztRQUVqRCxVQUFLLEdBQVcsT0FBTyxDQUFDO1FBSXhCLGtCQUFhLEdBQVksS0FBSyxDQUFDO1FBQy9CLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUUxQixpQkFBWSxHQUFXLFFBQVEsQ0FBQztRQUdoQyxTQUFJLEdBQVcsWUFBWSxDQUFDO1FBRTNCLGFBQVEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUd2RSxhQUFROzs7O1FBQUcsVUFBQyxHQUFHLElBQU8sS0FBSSxDQUFDLEtBQUssR0FBRyxHQUFHLENBQUMsQ0FBQyxDQUFDLEVBQUM7UUFDMUMsY0FBUzs7O1FBQUcsY0FBUSxDQUFDLEVBQUM7UUFHZixnQkFBVyxHQUFhLEVBQUUsQ0FBQyxDQUFDLDBEQUEwRDs7UUFDdEYsZ0JBQVcsR0FBYSxFQUFFLENBQUEsQ0FBQyxrRUFBa0U7UUFJcEcsa0JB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LHFDQUEwQzs7SUFDMUMsc0NBQXNCOztJQUd0Qix3Q0FBa0M7O0lBQ2xDLHdDQUFpQzs7SUFFakMsdUNBQWlFOztJQUVqRSwwQ0FTRzs7SUFFSCxrQ0FLRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XG4gIENvbXBvbmVudCxcbiAgSW5wdXQsXG4gIE91dHB1dCxcbiAgRXZlbnRFbWl0dGVyLFxuICBIb3N0QmluZGluZyxcbiAgT25DaGFuZ2VzLFxuICBTaW1wbGVDaGFuZ2VzLFxuICBWaWV3Q2hpbGQsXG4gIGZvcndhcmRSZWZcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcbmltcG9ydCB7IGlzQXJyYXkgfSBmcm9tIFwidXRpbFwiO1xuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcbmltcG9ydCB7IE1hdFNlbGVjdCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL3NlbGVjdCc7XG5pbXBvcnQgeyBOR19WQUxVRV9BQ0NFU1NPUiwgQ29udHJvbFZhbHVlQWNjZXNzb3IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tZHJvcGRvd24nLFxuICB0ZW1wbGF0ZVVybDogJy4vZHJvcGRvd24uY29tcG9uZW50Lmh0bWwnLFxuICBzdHlsZVVybHM6IFtcbiAgICAnLi9kcm9wZG93bi5jb21wb25lbnQuc2NzcydcbiAgXSxcbiAgcHJvdmlkZXJzOiBbe1xuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IERyb3Bkb3duQ29tcG9uZW50KSxcbiAgICBtdWx0aTogdHJ1ZVxuICB9XVxufSlcbmV4cG9ydCBjbGFzcyBEcm9wZG93bkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcywgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xuXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3Muc2VsZWN0LWljb25zXCIpIG9ubHlIYXNJY29uczogYm9vbGVhbiA9IGZhbHNlO1xuXG4gIEBJbnB1dCgpIHB1YmxpYyB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xuICBASW5wdXQoKSBwdWJsaWMgbXVsdGlwbGU6IGJvb2xlYW47XG4gIEBJbnB1dCgpIHB1YmxpYyB2YWx1ZTogc3RyaW5nIHwgc3RyaW5nW107XG4gIEBJbnB1dCgpIHB1YmxpYyBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXTtcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4gPSBmYWxzZTtcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XG4gIEBJbnB1dCgpIHB1YmxpYyByZXF1aXJlZDogYm9vbGVhbiA9IGZhbHNlO1xuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xuICBASW5wdXQoKSBwdWJsaWMgaWNvblBvc2l0aW9uOiBzdHJpbmcgPSBcImJlZm9yZVwiO1xuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IHN0cmluZztcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogc3RyaW5nID0gXCJmaWxsUGFyZW50XCI7XG5cbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcblxuICByZW5kZXJlZFZhbHVlOiBzdHJpbmcgfCBzdHJpbmdbXTtcbiAgb25TZWxlY3QgPSAodmFsKSA9PiB7IHRoaXMudmFsdWUgPSB2YWw7IH07XG4gIG9uVG91Y2hlZCA9ICgpID0+IHsgfTtcblxuXG4gIHB1YmxpYyBpY29uc1RvU2hvdzogc3RyaW5nW10gPSBbXTsgLy9BdXhpbGlhciBwcm9wZXJ0eSB1c2VkIHRvIGdldCBpY29uU1JDIGZvciBzZXZlcmFsIHZhbHVlc1xuICBwdWJsaWMgbGFiZWx0b1Nob3c6IHN0cmluZ1tdID0gW10gLy9UaGUgdmFsdWUgaXMgbm90IHRoZSBjb3JyZWN0IHZhbHVyIHRvIGRpc3BsYXkuIFVzZSBsYWJlbCBpbnN0ZWFkXG5cbiAgQFZpZXdDaGlsZCgnZHhjU2VsZWN0JywgeyBzdGF0aWM6IGZhbHNlIH0pIF9keGNTZWxlY3Q6IE1hdFNlbGVjdDtcblxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcbiAgICB0aGVtZTogXCJsaWdodFwiLFxuICAgIG11bHRpcGxlOiBmYWxzZSxcbiAgICBkaXNhYmxlUmlwcGxlOiB0cnVlLFxuICAgIGRpc2FibGVkOiBmYWxzZSxcbiAgICByZXF1aXJlZDogZmFsc2UsXG4gICAgaWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxuICAgIGxhYmVsOiBcIlwiLFxuICAgIHNpemU6IFwibWVkaXVtXCJcbiAgfSk7XG5cbiAgc2l6ZXMgPSB7XG4gICAgc21hbGw6IFwiNjBweFwiLFxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCJcbiAgfTtcbiAgY29uc3RydWN0b3IoKSB7IH1cblxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZSB8fCAnJztcbiAgfVxuXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XG4gIH1cblxuICBwdWJsaWMgdmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XG4gICAgdGhpcy52YWx1ZSA9ICRldmVudDtcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50KTtcbiAgICB0aGlzLm9uU2VsZWN0KCRldmVudCk7XG4gIH1cblxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XG4gICAgdGhpcy52YWx1ZSA9IHZhbDtcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlO1xuICB9XG5cbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XG4gICAgdGhpcy5vblNlbGVjdCA9IGZuO1xuICB9XG5cbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XG4gIH1cblxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2xWO1xuICB9XG5cbn1cbiJdfQ==