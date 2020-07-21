/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/search/search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ElementRef, ViewChild, Input, Output, EventEmitter, Renderer2 } from '@angular/core';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { FormControl } from '@angular/forms';
import { MatAutocomplete } from '@angular/material/autocomplete';
import { map, startWith } from 'rxjs/operators';
import { EAction } from '../../models/startup/configuration.model';
/**
 * @record
 */
export function IFilter() { }
if (false) {
    /** @type {?} */
    IFilter.prototype.field;
    /** @type {?} */
    IFilter.prototype.headerName;
    /** @type {?} */
    IFilter.prototype.chipText;
    /** @type {?|undefined} */
    IFilter.prototype.type;
    /** @type {?|undefined} */
    IFilter.prototype.value;
}
var SearchComponent = /** @class */ (function () {
    function SearchComponent(el, renderer) {
        // // this.filteredCriteriaList = this.searchCtrl.valueChanges.pipe(
        // //   startWith(null),
        // //   map((filterCriteriaCol: IFilter | null) => filterCriteriaCol ?
        // //     this._filter(filterCriteriaCol) : this.allCriteriaList.slice()));
        var _this = this;
        this.el = el;
        this.renderer = renderer;
        this.filterList = new Array();
        this.opertaor = ':';
        this.widthcontent = 0;
        this.searchEvent = new EventEmitter();
        this.resultSet = new EventEmitter();
        this.visible = true;
        this.selectable = true;
        this.removable = true;
        this.separatorKeysCodes = [ENTER, COMMA];
        this.searchCtrl = new FormControl();
        this.resultDisplay = [];
        this.result = new Array();
        this.allCriteriaList = new Array();
        this.chipCount = 0;
        this.onFocus = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            //// this.calcStyle();
            _this.searchEvent.emit(EAction.FOCUS);
        });
        this.onBlur = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            // const chipWrapper = (this.el.nativeElement)
            //   .querySelector('.mat-chip-list-wrapper');
            // if (chipWrapper) {
            //   chipWrapper.style.height = '40px';
            //   chipWrapper.style.overflow = 'hidden';
            // }
            _this.searchEvent.emit(EAction.BLUR);
        });
        this.onBlur1 = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            _this.searchEvent.emit(EAction.BLUR);
        });
        this.filteredCriteriaList = this.searchCtrl.valueChanges
            .pipe(startWith(''), map((/**
         * @param {?} value
         * @return {?}
         */
        function (value) { return ((typeof value === 'string') || value === null) ? value : value.headerName; })), map((/**
         * @param {?} name
         * @return {?}
         */
        function (name) { return name ? _this._filter(name) : _this.allCriteriaList.slice(); })));
    }
    /**
     * @return {?}
     */
    SearchComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        setTimeout((/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var el = _this.field.nativeElement.querySelector('.mat-form-field-infix');
            el.style.width = 'auto';
            el.style['margin-left'] = '2%';
            el = _this.field.nativeElement.querySelector('input.mat-chip-input');
            //// el.style.width = '800px';
            el = _this.field.nativeElement.querySelector('mat-form-field-flex');
            if (el) {
                el.style['background-color'] = '#23608a';
                el.style['border-bottom'] = '2px solid white';
            }
        }));
    };
    /**
     * @return {?}
     */
    SearchComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    SearchComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        if (changes.filterList && (!changes.filterList.firstChange && (changes.filterList.previousValue !== changes.filterList.currentValue))) {
            this.allCriteriaList = changes.filterList.currentValue;
        }
    };
    /**
     * @param {?} event
     * @return {?}
     */
    SearchComponent.prototype.add = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        var _this = this;
        /** @type {?} */
        var input = event.input;
        /** @type {?} */
        var value = event.value;
        if ((value || '').trim()) {
            /** @type {?} */
            var searchCriteria = value.split(':');
            if (searchCriteria.length === 2) {
                /** @type {?} */
                var valueFilter = this.allCriteriaList.filter((/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) { return option.headerName.toLowerCase()
                    .indexOf(value[0].toLowerCase().trim()) === 0; }));
                if (valueFilter && valueFilter.length === 1) {
                    /** @type {?} */
                    var resultSet = {
                        field: valueFilter[0].field,
                        chipText: value,
                        headerName: valueFilter[0].headerName,
                        value: searchCriteria[1].trim(),
                        type: valueFilter[0].type
                    };
                    this.result.push(resultSet);
                    this.resultDisplay.push(resultSet);
                    this.searchEvent.emit(EAction.ADD);
                    this.search();
                }
            }
        }
        if (input) {
            input.value = '';
        }
        this.searchCtrl.setValue('');
        setTimeout((/**
         * @return {?}
         */
        function () {
            _this.calcStyle();
        }), 0);
    };
    /**
     * @return {?}
     */
    SearchComponent.prototype.search = /**
     * @return {?}
     */
    function () {
        this.resultSet.emit(this.result);
    };
    /**
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    SearchComponent.prototype.remove = /**
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    function (filterCriteriaCol) {
        var _this = this;
        /** @type {?} */
        var index = this.resultDisplay.indexOf(filterCriteriaCol);
        /** @type {?} */
        var resultIndex = this.result.indexOf(filterCriteriaCol);
        if (index >= 0) {
            this.resultDisplay.splice(index, 1);
            this.result.splice(resultIndex, 1);
            this.searchEvent.emit(EAction.REMOVE);
        }
        this.search();
        setTimeout((/**
         * @return {?}
         */
        function () {
            _this.calcStyle();
        }), 0);
    };
    /**
     * @param {?} event
     * @return {?}
     */
    SearchComponent.prototype.selected = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        //// this.resultDisplay.push(event.option.viewValue);
        /** @type {?} */
        var val = event.option.viewValue;
        val = val.replace(':', '');
        val += ':';
        this.filterInput.nativeElement.value = val;
        this.searchEvent.emit(EAction.ADD);
        this.searchCtrl.setValue(null);
    };
    /**
     * @param {?} user
     * @return {?}
     */
    SearchComponent.prototype.displayFn = /**
     * @param {?} user
     * @return {?}
     */
    function (user) {
        return user && user.headerName ? user.headerName : '';
    };
    /**
     * @private
     * @param {?} name
     * @return {?}
     */
    SearchComponent.prototype._filter = /**
     * @private
     * @param {?} name
     * @return {?}
     */
    function (name) {
        /** @type {?} */
        var filterValue = name.toLowerCase();
        return this.allCriteriaList.filter((/**
         * @param {?} option
         * @return {?}
         */
        function (option) { return option.headerName.toLowerCase().indexOf(filterValue) === 0; }));
    };
    /**
     * @private
     * @return {?}
     */
    SearchComponent.prototype.calcStyle = /**
     * @private
     * @return {?}
     */
    function () {
        /** @type {?} */
        var chipElementList = ((/** @type {?} */ (this.el.nativeElement)))
            .querySelectorAll('.mat-chip');
        /** @type {?} */
        var calcWidth = 0;
        if (chipElementList) {
            this.chipCount = 0;
            // tslint:disable-next-line: prefer-for-of
            for (var i = 0; i < chipElementList.length; i++) {
                calcWidth += chipElementList[i].clientWidth;
                if (calcWidth >= (this.widthcontent - 80)) {
                    if (chipElementList.length === (i + 1) && calcWidth < (this.widthcontent - 80)) {
                    }
                    else {
                        this.chipCount = chipElementList.length - i;
                    }
                    break;
                }
            }
        }
        if (calcWidth >= (this.widthcontent - 80)) {
            /** @type {?} */
            var chipWrapper_1 = (this.el.nativeElement)
                .querySelector('.mat-chip-list-wrapper');
            if (chipWrapper_1) {
                chipWrapper_1.style.height = '40px';
                chipWrapper_1.style.overflow = 'hidden';
                this.renderer.listen(chipWrapper_1, 'click', (/**
                 * @return {?}
                 */
                function () {
                    removewrapper(chipWrapper_1);
                }));
            }
        }
        else {
            /** @type {?} */
            var chipWrapper = (this.el.nativeElement)
                .querySelector('.mat-chip-list-wrapper');
            removewrapper(chipWrapper);
        }
    };
    SearchComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-search',
                    template: "<mat-form-field class=\"example-chip-list chipdxc\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\"\r\n    [selectable]=\"selectable\" [removable]=\"removable\"\r\n      (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div>\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <mat-option *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\" [value]=\"filterCriteriaCol\">\r\n      {{filterCriteriaCol.headerName}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
                    styles: [".mat-form-field-infix{display:block;position:relative;-webkit-box-flex:1;flex:auto;min-width:0;width:100%}font{color:#fff}.searchcontainer{width:200px}@media (min-width:576px){.searchcontainer{width:200px}}@media (min-width:768px){.searchcontainer{width:400px}}@media (min-width:992px){.searchcontainer{width:700px}}mat-form-field::ng-deep .mat-form-field-infix{border-top:0!important}.chipfilter{margin-bottom:4%}.chipdxc{top:50%}"]
                }] }
    ];
    /** @nocollapse */
    SearchComponent.ctorParameters = function () { return [
        { type: ElementRef },
        { type: Renderer2 }
    ]; };
    SearchComponent.propDecorators = {
        filterList: [{ type: Input }],
        opertaor: [{ type: Input }],
        widthcontent: [{ type: Input }],
        searchEvent: [{ type: Output }],
        resultSet: [{ type: Output }],
        filterInput: [{ type: ViewChild, args: ['filterInput', { static: false },] }],
        field: [{ type: ViewChild, args: ['field', { read: ElementRef, static: false },] }],
        matAutocomplete: [{ type: ViewChild, args: ['auto', { static: false },] }],
        chiplist: [{ type: ViewChild, args: ['chipList', { read: ElementRef, static: false },] }]
    };
    return SearchComponent;
}());
export { SearchComponent };
if (false) {
    /** @type {?} */
    SearchComponent.prototype.filterList;
    /** @type {?} */
    SearchComponent.prototype.opertaor;
    /** @type {?} */
    SearchComponent.prototype.widthcontent;
    /** @type {?} */
    SearchComponent.prototype.searchEvent;
    /** @type {?} */
    SearchComponent.prototype.resultSet;
    /** @type {?} */
    SearchComponent.prototype.visible;
    /** @type {?} */
    SearchComponent.prototype.selectable;
    /** @type {?} */
    SearchComponent.prototype.removable;
    /** @type {?} */
    SearchComponent.prototype.separatorKeysCodes;
    /** @type {?} */
    SearchComponent.prototype.searchCtrl;
    /** @type {?} */
    SearchComponent.prototype.filteredCriteriaList;
    /** @type {?} */
    SearchComponent.prototype.resultDisplay;
    /** @type {?} */
    SearchComponent.prototype.result;
    /** @type {?} */
    SearchComponent.prototype.listenerHandler;
    /** @type {?} */
    SearchComponent.prototype.allCriteriaList;
    /** @type {?} */
    SearchComponent.prototype.chipCount;
    /** @type {?} */
    SearchComponent.prototype.filterInput;
    /** @type {?} */
    SearchComponent.prototype.field;
    /** @type {?} */
    SearchComponent.prototype.matAutocomplete;
    /** @type {?} */
    SearchComponent.prototype.chiplist;
    /** @type {?} */
    SearchComponent.prototype.onFocus;
    /** @type {?} */
    SearchComponent.prototype.onBlur;
    /** @type {?} */
    SearchComponent.prototype.onBlur1;
    /**
     * @type {?}
     * @private
     */
    SearchComponent.prototype.el;
    /**
     * @type {?}
     * @private
     */
    SearchComponent.prototype.renderer;
}
/**
 * @param {?} chipWrapper
 * @return {?}
 */
function removewrapper(chipWrapper) {
    chipWrapper.style.height = '';
    chipWrapper.style.overflow = '';
    chipWrapper.removeAllListeners();
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBeUIsS0FBSyxFQUFFLE1BQU0sRUFBNEIsWUFBWSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUxSixPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQWdDLGVBQWUsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRy9GLE9BQU8sRUFBRSxHQUFHLEVBQUUsU0FBUyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDaEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDOzs7O0FBQ25FLDZCQU1DOzs7SUFMQyx3QkFBYzs7SUFDZCw2QkFBbUI7O0lBQ25CLDJCQUFpQjs7SUFDakIsdUJBQWM7O0lBQ2Qsd0JBQWU7O0FBR2pCO0lBK0JFLHlCQUFvQixFQUFjLEVBQVUsUUFBbUI7UUFDN0Qsb0VBQW9FO1FBQ3BFLHdCQUF3QjtRQUN4QixzRUFBc0U7UUFDdEUsMkVBQTJFO1FBSjdFLGlCQWFDO1FBYm1CLE9BQUUsR0FBRixFQUFFLENBQVk7UUFBVSxhQUFRLEdBQVIsUUFBUSxDQUFXO1FBekJ0RCxlQUFVLEdBQW1CLElBQUksS0FBSyxFQUFXLENBQUM7UUFDbEQsYUFBUSxHQUFHLEdBQUcsQ0FBQztRQUNmLGlCQUFZLEdBQUcsQ0FBQyxDQUFDO1FBRWhCLGdCQUFXLEdBQTBCLElBQUksWUFBWSxFQUFXLENBQUM7UUFDakUsY0FBUyxHQUFpQyxJQUFJLFlBQVksRUFBa0IsQ0FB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Vyw2QkFBc0I7Ozs7O0lBQUUsbUNBQTJCOzs7Ozs7QUE4S2pFLFNBQVMsYUFBYSxDQUFDLFdBQVc7SUFDaEMsV0FBVyxDQUFDLEtBQUssQ0FBQyxNQUFNLEdBQUcsRUFBRSxDQUFDO0lBQzlCLFdBQVcsQ0FBQyxLQUFLLENBQUMsUUFBUSxHQUFHLEVBQUUsQ0FBQztJQUNoQyxXQUFXLENBQUMsa0JBQWtCLEVBQUUsQ0FBQztBQUNuQyxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgQWZ0ZXJWaWV3SW5pdCwgSW5wdXQsIE91dHB1dCwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzLCBFdmVudEVtaXR0ZXIsIFJlbmRlcmVyMiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBDT01NQSwgRU5URVIgfSBmcm9tICdAYW5ndWxhci9jZGsva2V5Y29kZXMnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGggfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IEVBY3Rpb24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuZXhwb3J0IGludGVyZmFjZSBJRmlsdGVyIHtcclxuICBmaWVsZDogc3RyaW5nO1xyXG4gIGhlYWRlck5hbWU6IHN0cmluZztcclxuICBjaGlwVGV4dDogc3RyaW5nO1xyXG4gIHR5cGU/OiBzdHJpbmc7XHJcbiAgdmFsdWU/OiBzdHJpbmc7XHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1zZWFyY2gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9zZWFyY2guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3NlYXJjaC5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTZWFyY2hDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQElucHV0KCkgZmlsdGVyTGlzdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBASW5wdXQoKSBvcGVydGFvciA9ICc6JztcclxuICBASW5wdXQoKSB3aWR0aGNvbnRlbnQgPSAwO1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoRXZlbnQ6IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuICBAT3V0cHV0KCkgcmVzdWx0U2V0OiBFdmVudEVtaXR0ZXI8QXJyYXk8SUZpbHRlcj4+ID0gbmV3IEV2ZW50RW1pdHRlcjxBcnJheTxJRmlsdGVyPj4oKTtcclxuXHJcbiAgdmlzaWJsZSA9IHRydWU7XHJcbiAgc2VsZWN0YWJsZSA9IHRydWU7XHJcbiAgcmVtb3ZhYmxlID0gdHJ1ZTtcclxuICBzZXBhcmF0b3JLZXlzQ29kZXM6IG51bWJlcltdID0gW0VOVEVSLCBDT01NQV07XHJcbiAgc2VhcmNoQ3RybCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIGZpbHRlcmVkQ3JpdGVyaWFMaXN0OiBPYnNlcnZhYmxlPEFycmF5PElGaWx0ZXI+PjtcclxuICByZXN1bHREaXNwbGF5OiBBcnJheTxJRmlsdGVyPiA9IFtdO1xyXG4gIHJlc3VsdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBsaXN0ZW5lckhhbmRsZXI6IGFueTtcclxuICBhbGxDcml0ZXJpYUxpc3Q6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgY2hpcENvdW50ID0gMDtcclxuXHJcbiAgQFZpZXdDaGlsZCgnZmlsdGVySW5wdXQnLCB7IHN0YXRpYzogZmFsc2UgfSkgZmlsdGVySW5wdXQ6IEVsZW1lbnRSZWY8SFRNTElucHV0RWxlbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnZmllbGQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnYXV0bycsIHsgc3RhdGljOiBmYWxzZSB9KSBtYXRBdXRvY29tcGxldGU6IE1hdEF1dG9jb21wbGV0ZTtcclxuICBAVmlld0NoaWxkKCdjaGlwTGlzdCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBjaGlwbGlzdDogRWxlbWVudFJlZjtcclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZWw6IEVsZW1lbnRSZWYsIHByaXZhdGUgcmVuZGVyZXI6IFJlbmRlcmVyMikge1xyXG4gICAgLy8gLy8gdGhpcy5maWx0ZXJlZENyaXRlcmlhTGlzdCA9IHRoaXMuc2VhcmNoQ3RybC52YWx1ZUNoYW5nZXMucGlwZShcclxuICAgIC8vIC8vICAgc3RhcnRXaXRoKG51bGwpLFxyXG4gICAgLy8gLy8gICBtYXAoKGZpbHRlckNyaXRlcmlhQ29sOiBJRmlsdGVyIHwgbnVsbCkgPT4gZmlsdGVyQ3JpdGVyaWFDb2wgP1xyXG4gICAgLy8gLy8gICAgIHRoaXMuX2ZpbHRlcihmaWx0ZXJDcml0ZXJpYUNvbCkgOiB0aGlzLmFsbENyaXRlcmlhTGlzdC5zbGljZSgpKSk7XHJcblxyXG4gICAgdGhpcy5maWx0ZXJlZENyaXRlcmlhTGlzdCA9IHRoaXMuc2VhcmNoQ3RybC52YWx1ZUNoYW5nZXNcclxuICAgICAgLnBpcGUoXHJcbiAgICAgICAgc3RhcnRXaXRoKCcnKSxcclxuICAgICAgICBtYXAodmFsdWUgPT4gKFxyXG4gICAgICAgICAgKHR5cGVvZiB2YWx1ZSA9PT0gJ3N0cmluZycpIHx8IHZhbHVlID09PSBudWxsKSA/IHZhbHVlIDogdmFsdWUuaGVhZGVyTmFtZSksXHJcbiAgICAgICAgbWFwKG5hbWUgPT4gbmFtZSA/IHRoaXMuX2ZpbHRlcihuYW1lKSA6IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LnNsaWNlKCkpXHJcbiAgICAgICk7XHJcbiAgfVxyXG5cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIGxldCBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcubWF0LWZvcm0tZmllbGQtaW5maXgnKTtcclxuICAgICAgZWwuc3R5bGUud2lkdGggPSAnYXV0byc7XHJcbiAgICAgIGVsLnN0eWxlWydtYXJnaW4tbGVmdCddID0gJzIlJztcclxuICAgICAgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignaW5wdXQubWF0LWNoaXAtaW5wdXQnKTtcclxuICAgICAgLy8vLyBlbC5zdHlsZS53aWR0aCA9ICc4MDBweCc7XHJcbiAgICAgIGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJ21hdC1mb3JtLWZpZWxkLWZsZXgnKTtcclxuICAgICAgaWYgKGVsKSB7XHJcbiAgICAgICAgZWwuc3R5bGVbJ2JhY2tncm91bmQtY29sb3InXSA9ICcjMjM2MDhhJztcclxuICAgICAgICBlbC5zdHlsZVsnYm9yZGVyLWJvdHRvbSddID0gJzJweCBzb2xpZCB3aGl0ZSc7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9KTtcclxuICB9XHJcbiAgbmdPbkluaXQoKSB7XHJcblxyXG5cclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpIHtcclxuICAgIGlmIChjaGFuZ2VzLmZpbHRlckxpc3QgJiYgKCFjaGFuZ2VzLmZpbHRlckxpc3QuZmlyc3RDaGFuZ2UgJiYgKGNoYW5nZXMuZmlsdGVyTGlzdC5wcmV2aW91c1ZhbHVlICE9PSBjaGFuZ2VzLmZpbHRlckxpc3QuY3VycmVudFZhbHVlKSkpIHtcclxuICAgICAgdGhpcy5hbGxDcml0ZXJpYUxpc3QgPSBjaGFuZ2VzLmZpbHRlckxpc3QuY3VycmVudFZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25Gb2N1cyA9IChldmVudCkgPT4ge1xyXG4gICAgLy8vLyB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uRk9DVVMpO1xyXG4gIH1cclxuXHJcbiAgb25CbHVyID0gKGV2ZW50KSA9PiB7XHJcbiAgICAvLyBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAvLyAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAvLyBpZiAoY2hpcFdyYXBwZXIpIHtcclxuICAgIC8vICAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJzQwcHgnO1xyXG4gICAgLy8gICBjaGlwV3JhcHBlci5zdHlsZS5vdmVyZmxvdyA9ICdoaWRkZW4nO1xyXG4gICAgLy8gfVxyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQkxVUik7XHJcbiAgfVxyXG4gIG9uQmx1cjEgPSAoZXZlbnQpID0+IHtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkJMVVIpO1xyXG4gIH1cclxuXHJcbiAgYWRkKGV2ZW50OiBNYXRDaGlwSW5wdXRFdmVudCk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXQgPSBldmVudC5pbnB1dDtcclxuICAgIGNvbnN0IHZhbHVlID0gZXZlbnQudmFsdWU7XHJcblxyXG4gICAgaWYgKCh2YWx1ZSB8fCAnJykudHJpbSgpKSB7XHJcbiAgICAgIGNvbnN0IHNlYXJjaENyaXRlcmlhID0gdmFsdWUuc3BsaXQoJzonKTtcclxuICAgICAgaWYgKHNlYXJjaENyaXRlcmlhLmxlbmd0aCA9PT0gMikge1xyXG4gICAgICAgIGNvbnN0IHZhbHVlRmlsdGVyOiBBcnJheTxJRmlsdGVyPiA9IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LmZpbHRlcihvcHRpb24gPT4gb3B0aW9uLmhlYWRlck5hbWUudG9Mb3dlckNhc2UoKVxyXG4gICAgICAgICAgLmluZGV4T2YodmFsdWVbMF0udG9Mb3dlckNhc2UoKS50cmltKCkpID09PSAwKTtcclxuICAgICAgICBpZiAodmFsdWVGaWx0ZXIgJiYgdmFsdWVGaWx0ZXIubGVuZ3RoID09PSAxKSB7XHJcbiAgICAgICAgICBjb25zdCByZXN1bHRTZXQ6IElGaWx0ZXIgPSB7XHJcbiAgICAgICAgICAgIGZpZWxkOiB2YWx1ZUZpbHRlclswXS5maWVsZCxcclxuICAgICAgICAgICAgY2hpcFRleHQ6IHZhbHVlLFxyXG4gICAgICAgICAgICBoZWFkZXJOYW1lOiB2YWx1ZUZpbHRlclswXS5oZWFkZXJOYW1lLFxyXG4gICAgICAgICAgICB2YWx1ZTogc2VhcmNoQ3JpdGVyaWFbMV0udHJpbSgpLFxyXG4gICAgICAgICAgICB0eXBlOiB2YWx1ZUZpbHRlclswXS50eXBlXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQucHVzaChyZXN1bHRTZXQpO1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHREaXNwbGF5LnB1c2gocmVzdWx0U2V0KTtcclxuICAgICAgICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkFERCk7XHJcbiAgICAgICAgICB0aGlzLnNlYXJjaCgpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuc2VhcmNoQ3RybC5zZXRWYWx1ZSgnJyk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoKCk6IHZvaWQge1xyXG4gICAgdGhpcy5yZXN1bHRTZXQuZW1pdCh0aGlzLnJlc3VsdCk7XHJcbiAgfVxyXG5cclxuICByZW1vdmUoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIpOiB2b2lkIHtcclxuICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHREaXNwbGF5LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgY29uc3QgcmVzdWx0SW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKGZpbHRlckNyaXRlcmlhQ29sKTtcclxuICAgIGlmIChpbmRleCA+PSAwKSB7XHJcbiAgICAgIHRoaXMucmVzdWx0RGlzcGxheS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLnJlc3VsdC5zcGxpY2UocmVzdWx0SW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5SRU1PVkUpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5zZWFyY2goKTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBzZWxlY3RlZChldmVudDogTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCk6IHZvaWQge1xyXG4gICAgLy8vLyB0aGlzLnJlc3VsdERpc3BsYXkucHVzaChldmVudC5vcHRpb24udmlld1ZhbHVlKTtcclxuICAgIGxldCB2YWwgPSBldmVudC5vcHRpb24udmlld1ZhbHVlO1xyXG4gICAgdmFsID0gdmFsLnJlcGxhY2UoJzonLCAnJyk7XHJcbiAgICB2YWwgKz0gJzonO1xyXG4gICAgdGhpcy5maWx0ZXJJbnB1dC5uYXRpdmVFbGVtZW50LnZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQUREKTtcclxuICAgIHRoaXMuc2VhcmNoQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbih1c2VyOiBJRmlsdGVyKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB1c2VyICYmIHVzZXIuaGVhZGVyTmFtZSA/IHVzZXIuaGVhZGVyTmFtZSA6ICcnO1xyXG4gIH1cclxuXHJcblxyXG4gIHByaXZhdGUgX2ZpbHRlcihuYW1lOiBzdHJpbmcpOiBJRmlsdGVyW10ge1xyXG4gICAgY29uc3QgZmlsdGVyVmFsdWUgPSBuYW1lLnRvTG93ZXJDYXNlKCk7XHJcblxyXG4gICAgcmV0dXJuIHRoaXMuYWxsQ3JpdGVyaWFMaXN0LmZpbHRlcihvcHRpb24gPT4gb3B0aW9uLmhlYWRlck5hbWUudG9Mb3dlckNhc2UoKS5pbmRleE9mKGZpbHRlclZhbHVlKSA9PT0gMCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGNTdHlsZSgpIHtcclxuICAgIGNvbnN0IGNoaXBFbGVtZW50TGlzdCA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQgYXMgSFRNTEVsZW1lbnQpXHJcbiAgICAgIC5xdWVyeVNlbGVjdG9yQWxsKCcubWF0LWNoaXAnKTtcclxuICAgIGxldCBjYWxjV2lkdGggPSAwO1xyXG4gICAgaWYgKGNoaXBFbGVtZW50TGlzdCkge1xyXG4gICAgICB0aGlzLmNoaXBDb3VudCA9IDA7XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGNoaXBFbGVtZW50TGlzdC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNhbGNXaWR0aCArPSBjaGlwRWxlbWVudExpc3RbaV0uY2xpZW50V2lkdGg7XHJcbiAgICAgICAgaWYgKGNhbGNXaWR0aCA+PSAodGhpcy53aWR0aGNvbnRlbnQgLSA4MCkpIHtcclxuXHJcbiAgICAgICAgICBpZiAoY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aCA9PT0gKGkgKyAxKSAmJiBjYWxjV2lkdGggPCAodGhpcy53aWR0aGNvbnRlbnQgLSA4MCkpIHtcclxuXHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLmNoaXBDb3VudCA9IGNoaXBFbGVtZW50TGlzdC5sZW5ndGggLSBpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGNhbGNXaWR0aCA+PSAodGhpcy53aWR0aGNvbnRlbnQgLSA4MCkpIHtcclxuICAgICAgY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgICAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAgIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgICAgIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICc0MHB4JztcclxuICAgICAgICBjaGlwV3JhcHBlci5zdHlsZS5vdmVyZmxvdyA9ICdoaWRkZW4nO1xyXG4gICAgICAgIHRoaXMucmVuZGVyZXIubGlzdGVuKGNoaXBXcmFwcGVyLCAnY2xpY2snLCAoKSA9PiB7XHJcbiAgICAgICAgICByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgICAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAgIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpO1xyXG4gICAgfVxyXG5cclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpIHtcclxuICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnJztcclxuICBjaGlwV3JhcHBlci5zdHlsZS5vdmVyZmxvdyA9ICcnO1xyXG4gIGNoaXBXcmFwcGVyLnJlbW92ZUFsbExpc3RlbmVycygpO1xyXG59XHJcbiJdfQ==