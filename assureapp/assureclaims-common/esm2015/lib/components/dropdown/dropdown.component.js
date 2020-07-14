/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dropdown/dropdown.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, forwardRef } from "@angular/core";
import { isArray } from "util";
import { BehaviorSubject } from "rxjs";
import { MatSelect } from '@angular/material/select';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
export class DropdownComponent {
    constructor() {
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
        (val) => { this.value = val; });
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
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
    ngOnInit() {
        this.renderedValue = this.value || '';
        if (this.renderedValue) {
            this.getIconAndLabelByValue(this.renderedValue);
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        this.hasOptionsOnlyIcons();
        this.renderedValue = this.value || '';
        if (this._dxcSelect)
            this._dxcSelect.writeValue(this.renderedValue);
        this.getIconAndLabelByValue(this.renderedValue);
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
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        this.value = $event.value;
        this.onChange.emit($event.value);
        // if (this.value === undefined || this.value === null) {
        //   this.renderedValue = $event.value;
        //   this.getIconAndLabelByValue(this.renderedValue);
        //   this.onSelect($event.value);
        // } else {
        //   $event.source._selectionModel.clear();
        //   $event.source.writeValue(this.renderedValue);
        //   this.renderedValue = $event.value;
        //   this.onSelect($event.value);
        // }
        this.onSelect($event.value);
    }
    /**
     * @return {?}
     */
    hasOptionsOnlyIcons() {
        if (this.options) {
            this.onlyHasIcons = this.options.every((/**
             * @param {?} option
             * @return {?}
             */
            option => option.iconSrc && !option.label));
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    getIconAndLabelByValue(value) {
        this.iconsToShow = [];
        this.labeltoShow = [];
        /** @type {?} */
        const multipleValue = isArray(value) ? value : [value];
        multipleValue.map((/**
         * @param {?} value
         * @return {?}
         */
        value => {
            if (this.options[value - 1]) {
                this.iconsToShow.push(this.options[value - 1].iconSrc);
                this.labeltoShow.push(this.options[value - 1].label);
            }
        }));
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.value = val;
        this.renderedValue = this.value || '';
        if (this.renderedValue) {
            this.getIconAndLabelByValue(this.renderedValue);
        }
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onSelect = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
DropdownComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-dropdown',
                template: "<!-- <mat-form-field>\r\n  option {{options[0].label}} value {{options[0].value}}\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select disableOptionCentering [panelClass]=\"\r\n      onlyHasIcons && !multiple\r\n        ? 'dxc-panel-select-class panel-icons'\r\n        : !onlyHasIcons && multiple\r\n        ? 'dxc-panel-select-class multiple'\r\n        : onlyHasIcons && multiple ? 'dxc-panel-select-class panel-icons multiple' : 'dxc-panel-select-class'\r\n    \" (selectionChange)=\"valueChanged($event)\" [disableRipple]=\"disableRipple\" [required]=\"required\"\r\n     [multiple]=\"multiple\" [value]=\"renderedValue\">\r\n    <mat-option *ngFor=\"let option of options\" [value]=\"option.value\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      {{ option.label }}\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{renderedValue}}\" />\r\n</mat-form-field> -->\r\n<dxc-select [options]=\"options\" [disabled]=\"disabled\" [value]=\"value\"\r\n [multiple]=\"multiple\" [required]=\"required\" [size]=\"size\" (onChange)=\"valueChanged($event)\">\r\n</dxc-select>\r\n\r\n<!-- <dxc-select label=\"Uncontrolled\" [options]=\"optionsWithIconAndLabels\" size=\"medium\" margin=\"xsmall\"></dxc-select> -->\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => DropdownComponent)),
                        multi: true
                    }],
                styles: [":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white,#fff);background:var(--black,#000)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack,#212121)}:host.dxc-dark .menu-buttom-label{color:var(--white,#fff)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white,#fff)}:host.dxc-dark button.mat-button.basic{background-color:var(--white,#fff);color:var(--black,#000);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black,#000);background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white,#fff);background:var(--darkGrey,#666)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black,#000)}"]
            }] }
];
/** @nocollapse */
DropdownComponent.ctorParameters = () => [];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHJvcGRvd24uY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2Ryb3Bkb3duL2Ryb3Bkb3duLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUdYLFNBQVMsRUFDVCxVQUFVLEVBQ1gsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUMvQixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUNyRCxPQUFPLEVBQUUsaUJBQWlCLEVBQXdCLE1BQU0sZ0JBQWdCLENBQUM7QUFjekUsTUFBTSxPQUFPLGlCQUFpQjtJQWlENUI7UUE5Q2dDLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUNwQixpQkFBWSxHQUFZLEtBQUssQ0FBQztRQUVqRCxVQUFLLEdBQVcsT0FBTyxDQUFDO1FBSXhCLGtCQUFhLEdBQVksS0FBSyxDQUFDO1FBQy9CLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUUxQixpQkFBWSxHQUFXLFFBQVEsQ0FBQztRQUdoQyxTQUFJLEdBQVcsWUFBWSxDQUFDO1FBRTNCLGFBQVEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUd2RSxhQUFROzs7O1FBQUcsQ0FBQyxHQUFHLEVBQUUsRUFBRSxHQUFFLElBQUksQ0FBQyxLQUFLLEdBQUcsR0FBRyxDQUFDLENBQUMsQ0FBQyxFQUFDO1FBQ3pDLGNBQVM7OztRQUFHLEdBQUcsRUFBRSxHQUFHLENBQUMsRUFBQztRQUdmLGdCQUFXLEdBQWEsRUFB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QUVILGtDQUtFIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcbiAgQ29tcG9uZW50LFxuICBJbnB1dCxcbiAgT3V0cHV0LFxuICBFdmVudEVtaXR0ZXIsXG4gIEhvc3RCaW5kaW5nLFxuICBPbkNoYW5nZXMsXG4gIFNpbXBsZUNoYW5nZXMsXG4gIFZpZXdDaGlsZCxcbiAgZm9yd2FyZFJlZlxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xuaW1wb3J0IHsgaXNBcnJheSB9IGZyb20gXCJ1dGlsXCI7XG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xuaW1wb3J0IHsgTWF0U2VsZWN0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvc2VsZWN0JztcbmltcG9ydCB7IE5HX1ZBTFVFX0FDQ0VTU09SLCBDb250cm9sVmFsdWVBY2Nlc3NvciB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcblxuQENvbXBvbmVudCh7XG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1kcm9wZG93bicsXG4gIHRlbXBsYXRlVXJsOiAnLi9kcm9wZG93bi5jb21wb25lbnQuaHRtbCcsXG4gIHN0eWxlVXJsczogW1xuICAgICcuL2Ryb3Bkb3duLmNvbXBvbmVudC5zY3NzJ1xuICBdLFxuICBwcm92aWRlcnM6IFt7XG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gRHJvcGRvd25Db21wb25lbnQpLFxuICAgIG11bHRpOiB0cnVlXG4gIH1dXG59KVxuZXhwb3J0IGNsYXNzIERyb3Bkb3duQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XG5cbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5zZWxlY3QtaWNvbnNcIikgb25seUhhc0ljb25zOiBib29sZWFuID0gZmFsc2U7XG5cbiAgQElucHV0KCkgcHVibGljIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XG4gIEBJbnB1dCgpIHB1YmxpYyBtdWx0aXBsZTogYm9vbGVhbjtcbiAgQElucHV0KCkgcHVibGljIHZhbHVlOiBzdHJpbmcgfCBzdHJpbmdbXTtcbiAgQElucHV0KCkgcHVibGljIG9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdO1xuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZVJpcHBsZTogYm9vbGVhbiA9IGZhbHNlO1xuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcbiAgQElucHV0KCkgcHVibGljIHJlcXVpcmVkOiBib29sZWFuID0gZmFsc2U7XG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XG4gIEBJbnB1dCgpIHB1YmxpYyBpY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogc3RyaW5nO1xuICBASW5wdXQoKSBwdWJsaWMgbWFyZ2luOiBhbnk7XG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBzdHJpbmcgPSBcImZpbGxQYXJlbnRcIjtcblxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xuXG4gIHJlbmRlcmVkVmFsdWU6IHN0cmluZyB8IHN0cmluZ1tdO1xuICBvblNlbGVjdCA9ICh2YWwpID0+IHt0aGlzLnZhbHVlID0gdmFsOyB9O1xuICBvblRvdWNoZWQgPSAoKSA9PiB7IH07XG5cblxuICBwdWJsaWMgaWNvbnNUb1Nob3c6IHN0cmluZ1tdID0gW107IC8vQXV4aWxpYXIgcHJvcGVydHkgdXNlZCB0byBnZXQgaWNvblNSQyBmb3Igc2V2ZXJhbCB2YWx1ZXNcbiAgcHVibGljIGxhYmVsdG9TaG93OiBzdHJpbmdbXSA9IFtdIC8vVGhlIHZhbHVlIGlzIG5vdCB0aGUgY29ycmVjdCB2YWx1ciB0byBkaXNwbGF5LiBVc2UgbGFiZWwgaW5zdGVhZFxuXG4gIEBWaWV3Q2hpbGQoJ2R4Y1NlbGVjdCcsIHsgc3RhdGljOiBmYWxzZSB9KSBfZHhjU2VsZWN0OiBNYXRTZWxlY3Q7XG5cbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XG4gICAgdGhlbWU6IFwibGlnaHRcIixcbiAgICBtdWx0aXBsZTogZmFsc2UsXG4gICAgZGlzYWJsZVJpcHBsZTogdHJ1ZSxcbiAgICBkaXNhYmxlZDogZmFsc2UsXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcbiAgICBsYWJlbDogXCJcIixcbiAgICBzaXplOiBcIm1lZGl1bVwiXG4gIH0pO1xuXG4gIHNpemVzID0ge1xuICAgIHNtYWxsOiBcIjYwcHhcIixcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcbiAgICBsYXJnZTogXCI0ODBweFwiLFxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiXG4gIH07XG4gIGNvbnN0cnVjdG9yKCkgeyB9XG5cbiAgcHVibGljIG5nT25Jbml0KCk6IHZvaWQge1xuXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZSB8fCAnJztcblxuXG4gICAgaWYgKHRoaXMucmVuZGVyZWRWYWx1ZSkge1xuICAgICAgdGhpcy5nZXRJY29uQW5kTGFiZWxCeVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XG4gICAgfVxuICB9XG5cbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xuICAgIH0gZWxzZSB7XG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcbiAgICB9XG4gICAgdGhpcy5oYXNPcHRpb25zT25seUljb25zKCk7XG5cbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlIHx8ICcnO1xuICAgIGlmICh0aGlzLl9keGNTZWxlY3QpIHRoaXMuX2R4Y1NlbGVjdC53cml0ZVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XG4gICAgdGhpcy5nZXRJY29uQW5kTGFiZWxCeVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XG5cbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XG4gICAgICByZXR1cm4gcmVzdWx0O1xuICAgIH0sIHt9KTtcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XG4gIH1cblxuICBwdWJsaWMgdmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XG4gICAgdGhpcy52YWx1ZSA9ICRldmVudC52YWx1ZTtcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50LnZhbHVlKTtcbiAgICAvLyBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcbiAgICAvLyAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9ICRldmVudC52YWx1ZTtcbiAgICAvLyAgIHRoaXMuZ2V0SWNvbkFuZExhYmVsQnlWYWx1ZSh0aGlzLnJlbmRlcmVkVmFsdWUpO1xuICAgIC8vICAgdGhpcy5vblNlbGVjdCgkZXZlbnQudmFsdWUpO1xuICAgIC8vIH0gZWxzZSB7XG4gICAgLy8gICAkZXZlbnQuc291cmNlLl9zZWxlY3Rpb25Nb2RlbC5jbGVhcigpO1xuICAgIC8vICAgJGV2ZW50LnNvdXJjZS53cml0ZVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XG4gICAgLy8gICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQudmFsdWU7XG4gICAgLy8gICB0aGlzLm9uU2VsZWN0KCRldmVudC52YWx1ZSk7XG4gICAgLy8gfVxuXG4gICAgdGhpcy5vblNlbGVjdCgkZXZlbnQudmFsdWUpO1xuICB9XG5cbiAgcHVibGljIGhhc09wdGlvbnNPbmx5SWNvbnMoKSB7XG4gICAgaWYgKHRoaXMub3B0aW9ucykge1xuICAgICAgdGhpcy5vbmx5SGFzSWNvbnMgPSB0aGlzLm9wdGlvbnMuZXZlcnkoXG4gICAgICAgIG9wdGlvbiA9PiBvcHRpb24uaWNvblNyYyAmJiAhb3B0aW9uLmxhYmVsXG4gICAgICApO1xuICAgIH1cbiAgfVxuXG4gIHB1YmxpYyBnZXRJY29uQW5kTGFiZWxCeVZhbHVlKHZhbHVlOiBhbnkpIHtcbiAgICB0aGlzLmljb25zVG9TaG93ID0gW107XG4gICAgdGhpcy5sYWJlbHRvU2hvdyA9IFtdO1xuICAgIGNvbnN0IG11bHRpcGxlVmFsdWUgPSBpc0FycmF5KHZhbHVlKSA/IHZhbHVlIDogW3ZhbHVlXTtcbiAgICBtdWx0aXBsZVZhbHVlLm1hcCh2YWx1ZSA9PiB7XG4gICAgICBpZiAodGhpcy5vcHRpb25zW3ZhbHVlIC0gMV0pIHtcbiAgICAgICAgdGhpcy5pY29uc1RvU2hvdy5wdXNoKHRoaXMub3B0aW9uc1t2YWx1ZSAtIDFdLmljb25TcmMpO1xuICAgICAgICB0aGlzLmxhYmVsdG9TaG93LnB1c2godGhpcy5vcHRpb25zW3ZhbHVlIC0gMV0ubGFiZWwpO1xuICAgICAgfVxuICAgIH0pO1xuICB9XG5cbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xuICAgIHRoaXMudmFsdWUgPSB2YWw7XG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZSB8fCAnJztcbiAgICBpZiAodGhpcy5yZW5kZXJlZFZhbHVlKSB7XG4gICAgICB0aGlzLmdldEljb25BbmRMYWJlbEJ5VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlKTtcbiAgICB9XG4gIH1cblxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLm9uU2VsZWN0ID0gZm47XG4gIH1cblxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcbiAgfVxuXG4gIHNldERpc2FibGVkU3RhdGUoYm9vbFYpOiB2b2lkIHtcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XG4gIH1cblxufVxuIl19