/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/datepicker/datepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, forwardRef, Output, EventEmitter } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import * as moment_ from 'moment';
/** @type {?} */
const moment = moment_;
export class DatepickerComponent {
    constructor() {
        this.disabled = false;
        this.calnview = "month";
        this.btndisabled = false;
        this.startDate = new Date();
        this.btncolor = "primary";
        this.defaultDateChange = new EventEmitter();
        this.ctrlLbl = 'Form Date';
        this.userDate = moment(new Date('09092020')).format('DD/MM/YYYY');
        this._format = "DD/MM/YYYY";
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => {
        });
        /** @type {?} */
        const currentYear = new Date().getFullYear();
        this.min = new Date(currentYear - 100, 0, 1);
        this.max = new Date(currentYear + 100, 11, 31);
    }
    /**
     * @return {?}
     */
    get format() {
        return this._format;
    }
    ;
    /**
     * @param {?} val
     * @return {?}
     */
    set format(val) {
        this._format = val;
    }
    ;
    /**
     * @return {?}
     */
    get defaultDate() {
        return this.userDate;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set defaultDate(val) {
        this.userDate = (!val ? '' : val);
        // this.value = this.convertDateToControlFormat(val);
        this.defaultDateChange.emit(this.defaultDate);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onChange(event) {
        this.defaultDate = event.stringValue;
        // this.checkDate(event.dateValue);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.defaultDate = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    setDisabledState(value) {
        this.disabled = value;
    }
    /**
     * @private
     * @param {?} date
     * @return {?}
     */
    convertDateToControlFormat(date) {
        /** @type {?} */
        let returnDate = new Date();
        debugger;
        if (date && date != '') {
            /** @type {?} */
            let day = (date.substr(0, 2) == '' ? '00' : date.substr(0, 2));
            /** @type {?} */
            let month = (date.substr(2, 2) == '' ? '00' : date.substr(2, 2));
            /** @type {?} */
            let year = (date.substr(4, 4) == '' ? '0000' : date.substr(4, 4));
            returnDate = new Date(parseInt(year), parseInt(month), parseInt(day), 0, 0, 0, 0);
        }
        return returnDate;
    }
    /**
     * @private
     * @param {?} dateValue
     * @return {?}
     */
    convertDateToUserFormat(dateValue) {
        /** @type {?} */
        let returnDate = '';
        debugger;
        if (dateValue && dateValue != null) {
            /** @type {?} */
            let month = dateValue.getMonth() < 10 ? '0' + dateValue.getMonth() : dateValue.getMonth();
            /** @type {?} */
            let day = dateValue.getDate() < 10 ? '0' + dateValue.getDate() : dateValue.getDate();
            /** @type {?} */
            let year = dateValue.getFullYear();
            returnDate = `${day}${month}${year}`;
        }
        return returnDate;
    }
}
DatepickerComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-datepicker',
                template: "defaultDate{{defaultDate}}\n_format {{_format}}\n<dxc-date [format]='_format' [value]='defaultDate' (onInputChange)=\"onChange($event)\">\n</dxc-date>\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => DatepickerComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
DatepickerComponent.ctorParameters = () => [];
DatepickerComponent.propDecorators = {
    disabled: [{ type: Input }],
    calnview: [{ type: Input }],
    btndisabled: [{ type: Input }],
    startDate: [{ type: Input }],
    btncolor: [{ type: Input }],
    min: [{ type: Input }],
    max: [{ type: Input }],
    defaultDateChange: [{ type: Output }],
    format: [{ type: Input }],
    defaultDate: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    DatepickerComponent.prototype.disabled;
    /** @type {?} */
    DatepickerComponent.prototype.calnview;
    /** @type {?} */
    DatepickerComponent.prototype.btndisabled;
    /** @type {?} */
    DatepickerComponent.prototype.startDate;
    /** @type {?} */
    DatepickerComponent.prototype.btncolor;
    /** @type {?} */
    DatepickerComponent.prototype.min;
    /** @type {?} */
    DatepickerComponent.prototype.max;
    /** @type {?} */
    DatepickerComponent.prototype.defaultDateChange;
    /** @type {?} */
    DatepickerComponent.prototype.ctrlLbl;
    /** @type {?} */
    DatepickerComponent.prototype.userDate;
    /** @type {?} */
    DatepickerComponent.prototype.value;
    /** @type {?} */
    DatepickerComponent.prototype._format;
    /** @type {?} */
    DatepickerComponent.prototype.onTouched;
    /** @type {?} */
    DatepickerComponent.prototype.onChangeRegister;
    /* Skipping unhandled member: ;*/
    /* Skipping unhandled member: ;*/
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxLQUFLLE9BQU8sTUFBTSxRQUFRLENBQUM7O01BQzVCLE1BQU0sR0FBRyxPQUFPO0FBYXRCLE1BQU0sT0FBTyxtQkFBbUI7SUFxQzlCO1FBcENTLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsYUFBUSxHQUFHLE9BQU8sQ0FBQztRQUNuQixnQkFBVyxHQUFHLEtBQUssQ0FBQztRQUNwQixjQUFTLEdBQUcsSUFBSSxJQUFJLEVBQUUsQ0FBQztRQUN2QixhQUFRLEdBQUcsU0FBUyxDQUFDO1FBR3BCLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFvQnpELFlBQU8sR0FBVyxXQUFXLENBQUM7UUFDOUIsYUFBUSxHQUFXLE1BQU0sQ0FBQyxJQUFJLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxZQUFZLENBQUMsQ0FBQztRQUVyRSxZQUFPLEdBQVcsWUFBWSxDQUFDO1FBQ3hCLGNBQVM7OztRQUFlLEdBQUcsRUFBRSxHQUFHLENBQUMsRUFBQztRQUN6QyxxQkFBZ0I7Ozs7UUFBRyxDQUFDLEdBQUcsRUFBRSxFQUFFO1FBRTNCLENBQUMsRUFBQTs7Y0FHTyxXQUFXLEdBQUcsSUFBSSxJQUFJLEVBQUUsQ0FBQyxXQUFXLEVBQUU7UUFDNUMsSUFBSSxDQUFDLEdBQUcsR0FBRyxJQUFJLElBQUksQ0FBQyxXQUFXLEdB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SUFDL0Isd0NBQXlDOztJQUN6QywrQ0FFQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcbmltcG9ydCAqIGFzIG1vbWVudF8gZnJvbSAnbW9tZW50JztcbmNvbnN0IG1vbWVudCA9IG1vbWVudF87XG5cblxuQENvbXBvbmVudCh7XG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1kYXRlcGlja2VyJyxcbiAgdGVtcGxhdGVVcmw6ICcuL2RhdGVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxuICBzdHlsZVVybHM6IFsnLi9kYXRlcGlja2VyLmNvbXBvbmVudC5zY3NzJ10sXG4gIHByb3ZpZGVyczogW3tcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBEYXRlcGlja2VyQ29tcG9uZW50KSxcbiAgICBtdWx0aTogdHJ1ZVxuICB9XVxufSlcbmV4cG9ydCBjbGFzcyBEYXRlcGlja2VyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XG4gIEBJbnB1dCgpIGNhbG52aWV3ID0gXCJtb250aFwiO1xuICBASW5wdXQoKSBidG5kaXNhYmxlZCA9IGZhbHNlO1xuICBASW5wdXQoKSBzdGFydERhdGUgPSBuZXcgRGF0ZSgpO1xuICBASW5wdXQoKSBidG5jb2xvciA9IFwicHJpbWFyeVwiO1xuICBASW5wdXQoKSBtaW46IERhdGU7XG4gIEBJbnB1dCgpIG1heDogRGF0ZTtcbiAgQE91dHB1dCgpIGRlZmF1bHREYXRlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XG5cbiAgQElucHV0KClcbiAgZ2V0IGZvcm1hdCgpIHtcbiAgICByZXR1cm4gdGhpcy5fZm9ybWF0O1xuICB9O1xuICBzZXQgZm9ybWF0KHZhbCkge1xuXG4gICAgdGhpcy5fZm9ybWF0ID0gdmFsO1xuICB9O1xuXG4gIEBJbnB1dCgpXG4gIGdldCBkZWZhdWx0RGF0ZSgpIHtcbiAgICByZXR1cm4gdGhpcy51c2VyRGF0ZTtcbiAgfVxuICBzZXQgZGVmYXVsdERhdGUodmFsOiBzdHJpbmcpIHtcbiAgICB0aGlzLnVzZXJEYXRlID0gKCF2YWwgPyAnJyA6IHZhbCk7XG4gICAgLy8gdGhpcy52YWx1ZSA9IHRoaXMuY29udmVydERhdGVUb0NvbnRyb2xGb3JtYXQodmFsKTtcbiAgICB0aGlzLmRlZmF1bHREYXRlQ2hhbmdlLmVtaXQodGhpcy5kZWZhdWx0RGF0ZSk7XG4gIH1cbiAgY3RybExibDogc3RyaW5nID0gJ0Zvcm0gRGF0ZSc7XG4gIHVzZXJEYXRlOiBzdHJpbmcgPSBtb21lbnQobmV3IERhdGUoJzA5MDkyMDIwJykpLmZvcm1hdCgnREQvTU0vWVlZWScpO1xuICB2YWx1ZTogRGF0ZTtcbiAgX2Zvcm1hdDogc3RyaW5nID0gXCJERC9NTS9ZWVlZXCI7XG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7XG5cbiAgfVxuXG4gIGNvbnN0cnVjdG9yKCkge1xuICAgIGNvbnN0IGN1cnJlbnRZZWFyID0gbmV3IERhdGUoKS5nZXRGdWxsWWVhcigpO1xuICAgIHRoaXMubWluID0gbmV3IERhdGUoY3VycmVudFllYXIgLSAxMDAsIDAsIDEpO1xuICAgIHRoaXMubWF4ID0gbmV3IERhdGUoY3VycmVudFllYXIgKyAxMDAsIDExLCAzMSlcbiAgfVxuXG4gIG5nT25Jbml0KCkge1xuICB9XG5cbiAgb25DaGFuZ2UoZXZlbnQ6IGFueSkge1xuICAgIHRoaXMuZGVmYXVsdERhdGUgPSBldmVudC5zdHJpbmdWYWx1ZTtcbiAgICAvLyB0aGlzLmNoZWNrRGF0ZShldmVudC5kYXRlVmFsdWUpO1xuICB9XG5cbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xuICAgIHRoaXMuZGVmYXVsdERhdGUgPSB2YWw7XG4gIH1cblxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcbiAgfVxuXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xuICB9XG5cbiAgc2V0RGlzYWJsZWRTdGF0ZSh2YWx1ZSk6IHZvaWQge1xuICAgIHRoaXMuZGlzYWJsZWQgPSB2YWx1ZTtcbiAgfVxuXG5cbiAgcHJpdmF0ZSBjb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdChkYXRlOiBzdHJpbmcpOiBEYXRlIHtcbiAgICBsZXQgcmV0dXJuRGF0ZSA9IG5ldyBEYXRlKCk7XG4gICAgZGVidWdnZXI7XG4gICAgaWYgKGRhdGUgJiYgZGF0ZSAhPSAnJykge1xuICAgICAgbGV0IGRheSA9IChkYXRlLnN1YnN0cigwLCAyKSA9PSAnJyA/ICcwMCcgOiBkYXRlLnN1YnN0cigwLCAyKSk7XG4gICAgICBsZXQgbW9udGggPSAoZGF0ZS5zdWJzdHIoMiwgMikgPT0gJycgPyAnMDAnIDogZGF0ZS5zdWJzdHIoMiwgMikpO1xuICAgICAgbGV0IHllYXIgPSAoZGF0ZS5zdWJzdHIoNCwgNCkgPT0gJycgPyAnMDAwMCcgOiBkYXRlLnN1YnN0cig0LCA0KSk7XG4gICAgICByZXR1cm5EYXRlID0gbmV3IERhdGUocGFyc2VJbnQoeWVhciksIHBhcnNlSW50KG1vbnRoKSwgcGFyc2VJbnQoZGF5KSwgMCwgMCwgMCwgMCk7XG4gICAgfVxuXG4gICAgcmV0dXJuIHJldHVybkRhdGU7XG4gIH1cblxuICBwcml2YXRlIGNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KGRhdGVWYWx1ZTogRGF0ZSk6IHN0cmluZyB7XG4gICAgbGV0IHJldHVybkRhdGUgPSAnJztcbiAgICBkZWJ1Z2dlcjtcbiAgICBpZiAoZGF0ZVZhbHVlICYmIGRhdGVWYWx1ZSAhPSBudWxsKSB7XG4gICAgICBsZXQgbW9udGggPSBkYXRlVmFsdWUuZ2V0TW9udGgoKSA8IDEwID8gJzAnICsgZGF0ZVZhbHVlLmdldE1vbnRoKCkgOiBkYXRlVmFsdWUuZ2V0TW9udGgoKTtcbiAgICAgIGxldCBkYXkgPSBkYXRlVmFsdWUuZ2V0RGF0ZSgpIDwgMTAgPyAnMCcgKyBkYXRlVmFsdWUuZ2V0RGF0ZSgpIDogZGF0ZVZhbHVlLmdldERhdGUoKTtcbiAgICAgIGxldCB5ZWFyID0gZGF0ZVZhbHVlLmdldEZ1bGxZZWFyKCk7XG4gICAgICByZXR1cm5EYXRlID0gYCR7ZGF5fSR7bW9udGh9JHt5ZWFyfWA7XG4gICAgfVxuICAgIHJldHVybiByZXR1cm5EYXRlO1xuICB9XG59XG4iXX0=