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
    /** @type {?} */
    IFilter.prototype.hide;
    /** @type {?|undefined} */
    IFilter.prototype.filter;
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
            /** @type {?} */
            var filteredArray = this.allCriteriaList.filter((/**
             * @param {?} filterCol
             * @return {?}
             */
            function (filterCol) {
                return filterCol.filter === true;
            }));
            this.allCriteriaList = filteredArray;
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
            var searchCriteria_1 = value.split(':');
            if (searchCriteria_1.length === 2) {
                if (value.split(':')[1] === '') {
                    return;
                }
                /** @type {?} */
                var valueFilter = this.allCriteriaList
                    .filter((/**
                 * @param {?} option
                 * @param {?} index
                 * @return {?}
                 */
                function (option, index) { return option.headerName.toLowerCase()
                    .indexOf(searchCriteria_1[0].toLowerCase().trim()) === 0; }));
                if (valueFilter && valueFilter.length === 1) {
                    valueFilter[0].hide = true;
                    /** @type {?} */
                    var resultSet = {
                        field: valueFilter[0].field,
                        chipText: value,
                        headerName: valueFilter[0].headerName,
                        value: searchCriteria_1[1].trim(),
                        type: valueFilter[0].type,
                        hide: false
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
            for (var i = 0; i < this.allCriteriaList.length; i++) {
                if (this.allCriteriaList[i].field.toLowerCase() === filterCriteriaCol.field.toLowerCase()) {
                    this.allCriteriaList[i].hide = false;
                    break;
                }
            }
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
        if (calcWidth >= (this.widthcontent - 180)) {
            /** @type {?} */
            var chipWrapper = (this.el.nativeElement)
                .querySelector('.mat-chip-list-wrapper');
            if (chipWrapper) {
                this.renderer.addClass(chipWrapper, 'content');
                chipWrapper.style.height = '54px';
                chipWrapper.style['overflow-y'] = 'auto';
                // this.renderer.listen(chipWrapper, 'click', () => {
                //   removewrapper(chipWrapper);
                // });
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
                    template: "<mat-form-field class=\"example-chip-list chipdxc\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\" [selectable]=\"selectable\"\r\n      [removable]=\"removable\" (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <!-- <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div> -->\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <ng-container *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\">\r\n      <mat-option *ngIf=\"!filterCriteriaCol.hide\" [value]=\"filterCriteriaCol\">\r\n        {{filterCriteriaCol.headerName}}\r\n      </mat-option>\r\n    </ng-container>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBeUIsS0FBSyxFQUFFLE1BQU0sRUFBNEIsWUFBWSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUxSixPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQWdDLGVBQWUsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRy9GLE9BQU8sRUFBRSxHQUFHLEVBQUUsU0FBUyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDaEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDOzs7O0FBQ25FLDZCQVFDOzs7SUFQQyx3QkFBYzs7SUFDZCw2QkFBbUI7O0lBQ25CLDJCQUFpQjs7SUFDakIsdUJBQWM7O0lBQ2QseUJBQWlCOztJQUNqQix1QkFBYzs7SUFDZCx3QkFBZTs7QUFHakI7SUErQkUseUJBQW9CLEVBQWMsRUFBVSxRQUFtQjtRQUM3RCxvRUFBb0U7UUFDcEUsd0JBQXdCO1FBQ3hCLHNFQUFzRTtRQUN0RSwyRUFBMkU7UUFKN0UsaUJBYUM7UUFibUIsT0FBRSxHQUFGLEVBQUUsQ0FBWTtRQUFVLGFBQVEsR0FBUixRQUFRLENBQVc7UUF6QnRELGVBQVUsR0FBbUIsSUFBSSxLQUFLLEVBQVcsQ0FBQztRQUNsRCxhQUFRLEdBQUcsR0FBRyxDQUFDO1FBQ2YsaUJBQVksR0FBRyxDQUFDLENBQUM7UUFFaEIsZ0JBQVcsR0FBMEIsSUFBSSxZQUFZLEVBQVcsQ0FBQztRQUNqRSxjQUFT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QUFLOzhCQUVMLE1BQU07NEJBQ04sTUFBTTs4QkFjTixTQUFTLFNBQUMsYUFBYSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTt3QkFDMUMsU0FBUyxTQUFDLE9BQU8sRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTtrQ0FDdEQsU0FBUyxTQUFDLE1BQU0sRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7MkJBQ25DLFNBQVMsU0FBQyxVQUFVLEVBQUUsRUFBRSxJQUFJLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7O0lBb001RCxzQkFBQztDQUFBLEFBaE9ELElBZ09DO1NBM05ZLGVBQWU7OztJQUMxQixxQ0FBMkQ7O0lBQzNELG1DQUF3Qjs7SUFDeEIsdUNBQTBCOztJQUUxQixzQ0FBMkU7O0lBQzNFLG9DQUF1Rjs7SUFFdkYsa0NBQWU7O0lBQ2YscUNBQWtCOztJQUNsQixvQ0FBaUI7O0lBQ2pCLDZDQUE4Qzs7SUFDOUMscUNBQStCOztJQUMvQiwrQ0FBaUQ7O0lBQ2pELHdDQUFtQzs7SUFDbkMsaUNBQThDOztJQUM5QywwQ0FBcUI7O0lBQ3JCLDBDQUF1RDs7SUFDdkQsb0NBQWM7O0lBRWQsc0NBQXVGOztJQUN2RixnQ0FBMkU7O0lBQzNFLDBDQUF1RTs7SUFDdkUsbUNBQWlGOztJQWlEakYsa0NBR0M7O0lBRUQsaUNBUUM7O0lBQ0Qsa0NBRUM7Ozs7O0lBOURXLDZCQUFzQjs7Ozs7SUFBRSxtQ0FBMkI7Ozs7OztBQW1NakUsU0FBUyxhQUFhLENBQUMsV0FBVztJQUNoQyxXQUFXLENBQUMsS0FBSyxDQUFDLE1BQU0sR0FBRyxFQUFFLENBQUM7SUFDOUIsV0FBVyxDQUFDLEtBQUssQ0FBQyxRQUFRLEdBQUcsRUFBRSxDQUFDO0lBQ2hDLFdBQVcsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDO0FBQ25DLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBBZnRlclZpZXdJbml0LCBJbnB1dCwgT3V0cHV0LCBPbkNoYW5nZXMsIFNpbXBsZUNoYW5nZXMsIEV2ZW50RW1pdHRlciwgUmVuZGVyZXIyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IENPTU1BLCBFTlRFUiB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9rZXljb2Rlcyc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50LCBNYXRBdXRvY29tcGxldGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9hdXRvY29tcGxldGUnO1xyXG5pbXBvcnQgeyBNYXRDaGlwSW5wdXRFdmVudCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2NoaXBzJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBtYXAsIHN0YXJ0V2l0aCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5leHBvcnQgaW50ZXJmYWNlIElGaWx0ZXIge1xyXG4gIGZpZWxkOiBzdHJpbmc7XHJcbiAgaGVhZGVyTmFtZTogc3RyaW5nO1xyXG4gIGNoaXBUZXh0OiBzdHJpbmc7XHJcbiAgaGlkZTogYm9vbGVhbjtcclxuICBmaWx0ZXI/OiBib29sZWFuO1xyXG4gIHR5cGU/OiBzdHJpbmc7XHJcbiAgdmFsdWU/OiBzdHJpbmc7XHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1zZWFyY2gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9zZWFyY2guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3NlYXJjaC5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTZWFyY2hDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQElucHV0KCkgZmlsdGVyTGlzdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBASW5wdXQoKSBvcGVydGFvciA9ICc6JztcclxuICBASW5wdXQoKSB3aWR0aGNvbnRlbnQgPSAwO1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoRXZlbnQ6IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuICBAT3V0cHV0KCkgcmVzdWx0U2V0OiBFdmVudEVtaXR0ZXI8QXJyYXk8SUZpbHRlcj4+ID0gbmV3IEV2ZW50RW1pdHRlcjxBcnJheTxJRmlsdGVyPj4oKTtcclxuXHJcbiAgdmlzaWJsZSA9IHRydWU7XHJcbiAgc2VsZWN0YWJsZSA9IHRydWU7XHJcbiAgcmVtb3ZhYmxlID0gdHJ1ZTtcclxuICBzZXBhcmF0b3JLZXlzQ29kZXM6IG51bWJlcltdID0gW0VOVEVSLCBDT01NQV07XHJcbiAgc2VhcmNoQ3RybCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIGZpbHRlcmVkQ3JpdGVyaWFMaXN0OiBPYnNlcnZhYmxlPEFycmF5PElGaWx0ZXI+PjtcclxuICByZXN1bHREaXNwbGF5OiBBcnJheTxJRmlsdGVyPiA9IFtdO1xyXG4gIHJlc3VsdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBsaXN0ZW5lckhhbmRsZXI6IGFueTtcclxuICBhbGxDcml0ZXJpYUxpc3Q6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgY2hpcENvdW50ID0gMDtcclxuXHJcbiAgQFZpZXdDaGlsZCgnZmlsdGVySW5wdXQnLCB7IHN0YXRpYzogZmFsc2UgfSkgZmlsdGVySW5wdXQ6IEVsZW1lbnRSZWY8SFRNTElucHV0RWxlbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnZmllbGQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnYXV0bycsIHsgc3RhdGljOiBmYWxzZSB9KSBtYXRBdXRvY29tcGxldGU6IE1hdEF1dG9jb21wbGV0ZTtcclxuICBAVmlld0NoaWxkKCdjaGlwTGlzdCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBjaGlwbGlzdDogRWxlbWVudFJlZjtcclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZWw6IEVsZW1lbnRSZWYsIHByaXZhdGUgcmVuZGVyZXI6IFJlbmRlcmVyMikge1xyXG4gICAgLy8gLy8gdGhpcy5maWx0ZXJlZENyaXRlcmlhTGlzdCA9IHRoaXMuc2VhcmNoQ3RybC52YWx1ZUNoYW5nZXMucGlwZShcclxuICAgIC8vIC8vICAgc3RhcnRXaXRoKG51bGwpLFxyXG4gICAgLy8gLy8gICBtYXAoKGZpbHRlckNyaXRlcmlhQ29sOiBJRmlsdGVyIHwgbnVsbCkgPT4gZmlsdGVyQ3JpdGVyaWFDb2wgP1xyXG4gICAgLy8gLy8gICAgIHRoaXMuX2ZpbHRlcihmaWx0ZXJDcml0ZXJpYUNvbCkgOiB0aGlzLmFsbENyaXRlcmlhTGlzdC5zbGljZSgpKSk7XHJcblxyXG4gICAgdGhpcy5maWx0ZXJlZENyaXRlcmlhTGlzdCA9IHRoaXMuc2VhcmNoQ3RybC52YWx1ZUNoYW5nZXNcclxuICAgICAgLnBpcGUoXHJcbiAgICAgICAgc3RhcnRXaXRoKCcnKSxcclxuICAgICAgICBtYXAodmFsdWUgPT4gKFxyXG4gICAgICAgICAgKHR5cGVvZiB2YWx1ZSA9PT0gJ3N0cmluZycpIHx8IHZhbHVlID09PSBudWxsKSA/IHZhbHVlIDogdmFsdWUuaGVhZGVyTmFtZSksXHJcbiAgICAgICAgbWFwKG5hbWUgPT4gbmFtZSA/IHRoaXMuX2ZpbHRlcihuYW1lKSA6IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LnNsaWNlKCkpXHJcbiAgICAgICk7XHJcbiAgfVxyXG5cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIGxldCBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcubWF0LWZvcm0tZmllbGQtaW5maXgnKTtcclxuICAgICAgZWwuc3R5bGUud2lkdGggPSAnYXV0byc7XHJcbiAgICAgIGVsLnN0eWxlWydtYXJnaW4tbGVmdCddID0gJzIlJztcclxuICAgICAgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignaW5wdXQubWF0LWNoaXAtaW5wdXQnKTtcclxuICAgICAgLy8vLyBlbC5zdHlsZS53aWR0aCA9ICc4MDBweCc7XHJcbiAgICAgIGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJ21hdC1mb3JtLWZpZWxkLWZsZXgnKTtcclxuICAgICAgaWYgKGVsKSB7XHJcbiAgICAgICAgZWwuc3R5bGVbJ2JhY2tncm91bmQtY29sb3InXSA9ICcjMjM2MDhhJztcclxuICAgICAgICBlbC5zdHlsZVsnYm9yZGVyLWJvdHRvbSddID0gJzJweCBzb2xpZCB3aGl0ZSc7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9KTtcclxuICB9XHJcbiAgbmdPbkluaXQoKSB7XHJcblxyXG5cclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpIHtcclxuICAgIGlmIChjaGFuZ2VzLmZpbHRlckxpc3QgJiYgKCFjaGFuZ2VzLmZpbHRlckxpc3QuZmlyc3RDaGFuZ2UgJiYgKGNoYW5nZXMuZmlsdGVyTGlzdC5wcmV2aW91c1ZhbHVlICE9PSBjaGFuZ2VzLmZpbHRlckxpc3QuY3VycmVudFZhbHVlKSkpIHtcclxuICAgICAgdGhpcy5hbGxDcml0ZXJpYUxpc3QgPSBjaGFuZ2VzLmZpbHRlckxpc3QuY3VycmVudFZhbHVlO1xyXG4gICAgICBjb25zdCBmaWx0ZXJlZEFycmF5ID0gdGhpcy5hbGxDcml0ZXJpYUxpc3QuZmlsdGVyKChmaWx0ZXJDb2wpID0+IHtcclxuICAgICAgICByZXR1cm4gZmlsdGVyQ29sLmZpbHRlciA9PT0gdHJ1ZTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuYWxsQ3JpdGVyaWFMaXN0ID0gZmlsdGVyZWRBcnJheTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uRm9jdXMgPSAoZXZlbnQpID0+IHtcclxuICAgIC8vLy8gdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkZPQ1VTKTtcclxuICB9XHJcblxyXG4gIG9uQmx1ciA9IChldmVudCkgPT4ge1xyXG4gICAgLy8gY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgLy8gICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgLy8gaWYgKGNoaXBXcmFwcGVyKSB7XHJcbiAgICAvLyAgIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICc0MHB4JztcclxuICAgIC8vICAgY2hpcFdyYXBwZXIuc3R5bGUub3ZlcmZsb3cgPSAnaGlkZGVuJztcclxuICAgIC8vIH1cclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkJMVVIpO1xyXG4gIH1cclxuICBvbkJsdXIxID0gKGV2ZW50KSA9PiB7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5CTFVSKTtcclxuICB9XHJcblxyXG4gIGFkZChldmVudDogTWF0Q2hpcElucHV0RXZlbnQpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0ID0gZXZlbnQuaW5wdXQ7XHJcbiAgICBjb25zdCB2YWx1ZSA9IGV2ZW50LnZhbHVlO1xyXG5cclxuICAgIGlmICgodmFsdWUgfHwgJycpLnRyaW0oKSkge1xyXG4gICAgICBjb25zdCBzZWFyY2hDcml0ZXJpYSA9IHZhbHVlLnNwbGl0KCc6Jyk7XHJcbiAgICAgIGlmIChzZWFyY2hDcml0ZXJpYS5sZW5ndGggPT09IDIpIHtcclxuICAgICAgICBpZiAodmFsdWUuc3BsaXQoJzonKVsxXSA9PT0gJycpIHtcclxuICAgICAgICAgIHJldHVybjtcclxuICAgICAgICB9XHJcbiAgICAgICAgY29uc3QgdmFsdWVGaWx0ZXI6IEFycmF5PElGaWx0ZXI+ID0gdGhpcy5hbGxDcml0ZXJpYUxpc3RcclxuICAgICAgICAgIC5maWx0ZXIoKG9wdGlvbiwgaW5kZXgpID0+IG9wdGlvbi5oZWFkZXJOYW1lLnRvTG93ZXJDYXNlKClcclxuICAgICAgICAgICAgLmluZGV4T2Yoc2VhcmNoQ3JpdGVyaWFbMF0udG9Mb3dlckNhc2UoKS50cmltKCkpID09PSAwKTtcclxuXHJcbiAgICAgICAgaWYgKHZhbHVlRmlsdGVyICYmIHZhbHVlRmlsdGVyLmxlbmd0aCA9PT0gMSkge1xyXG4gICAgICAgICAgdmFsdWVGaWx0ZXJbMF0uaGlkZSA9IHRydWU7XHJcbiAgICAgICAgICBjb25zdCByZXN1bHRTZXQ6IElGaWx0ZXIgPSB7XHJcbiAgICAgICAgICAgIGZpZWxkOiB2YWx1ZUZpbHRlclswXS5maWVsZCxcclxuICAgICAgICAgICAgY2hpcFRleHQ6IHZhbHVlLFxyXG4gICAgICAgICAgICBoZWFkZXJOYW1lOiB2YWx1ZUZpbHRlclswXS5oZWFkZXJOYW1lLFxyXG4gICAgICAgICAgICB2YWx1ZTogc2VhcmNoQ3JpdGVyaWFbMV0udHJpbSgpLFxyXG4gICAgICAgICAgICB0eXBlOiB2YWx1ZUZpbHRlclswXS50eXBlLFxyXG4gICAgICAgICAgICBoaWRlOiBmYWxzZVxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIHRoaXMucmVzdWx0LnB1c2gocmVzdWx0U2V0KTtcclxuICAgICAgICAgIHRoaXMucmVzdWx0RGlzcGxheS5wdXNoKHJlc3VsdFNldCk7XHJcbiAgICAgICAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5BREQpO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2goKTtcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGlucHV0KSB7XHJcbiAgICAgIGlucHV0LnZhbHVlID0gJyc7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5zZWFyY2hDdHJsLnNldFZhbHVlKCcnKTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBzZWFyY2goKTogdm9pZCB7XHJcbiAgICB0aGlzLnJlc3VsdFNldC5lbWl0KHRoaXMucmVzdWx0KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZShmaWx0ZXJDcml0ZXJpYUNvbDogSUZpbHRlcik6IHZvaWQge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdERpc3BsYXkuaW5kZXhPZihmaWx0ZXJDcml0ZXJpYUNvbCk7XHJcbiAgICBjb25zdCByZXN1bHRJbmRleCA9IHRoaXMucmVzdWx0LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgaWYgKGluZGV4ID49IDApIHtcclxuXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5hbGxDcml0ZXJpYUxpc3QubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5hbGxDcml0ZXJpYUxpc3RbaV0uZmllbGQudG9Mb3dlckNhc2UoKSA9PT0gZmlsdGVyQ3JpdGVyaWFDb2wuZmllbGQudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgdGhpcy5hbGxDcml0ZXJpYUxpc3RbaV0uaGlkZSA9IGZhbHNlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLnJlc3VsdERpc3BsYXkuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKHJlc3VsdEluZGV4LCAxKTtcclxuICAgICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uUkVNT1ZFKTtcclxuICAgIH1cclxuICAgIHRoaXMuc2VhcmNoKCk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5yZXN1bHREaXNwbGF5LnB1c2goZXZlbnQub3B0aW9uLnZpZXdWYWx1ZSk7XHJcbiAgICBsZXQgdmFsID0gZXZlbnQub3B0aW9uLnZpZXdWYWx1ZTtcclxuICAgIHZhbCA9IHZhbC5yZXBsYWNlKCc6JywgJycpO1xyXG4gICAgdmFsICs9ICc6JztcclxuICAgIHRoaXMuZmlsdGVySW5wdXQubmF0aXZlRWxlbWVudC52YWx1ZSA9IHZhbDtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkFERCk7XHJcbiAgICB0aGlzLnNlYXJjaEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4odXNlcjogSUZpbHRlcik6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdXNlciAmJiB1c2VyLmhlYWRlck5hbWUgPyB1c2VyLmhlYWRlck5hbWUgOiAnJztcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIF9maWx0ZXIobmFtZTogc3RyaW5nKTogSUZpbHRlcltdIHtcclxuICAgIGNvbnN0IGZpbHRlclZhbHVlID0gbmFtZS50b0xvd2VyQ2FzZSgpO1xyXG5cclxuICAgIHJldHVybiB0aGlzLmFsbENyaXRlcmlhTGlzdC5maWx0ZXIob3B0aW9uID0+IG9wdGlvbi5oZWFkZXJOYW1lLnRvTG93ZXJDYXNlKCkuaW5kZXhPZihmaWx0ZXJWYWx1ZSkgPT09IDApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjYWxjU3R5bGUoKSB7XHJcbiAgICBjb25zdCBjaGlwRWxlbWVudExpc3QgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50IGFzIEhUTUxFbGVtZW50KVxyXG4gICAgICAucXVlcnlTZWxlY3RvckFsbCgnLm1hdC1jaGlwJyk7XHJcbiAgICBsZXQgY2FsY1dpZHRoID0gMDtcclxuICAgIGlmIChjaGlwRWxlbWVudExpc3QpIHtcclxuICAgICAgdGhpcy5jaGlwQ291bnQgPSAwO1xyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBjaGlwRWxlbWVudExpc3QubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjYWxjV2lkdGggKz0gY2hpcEVsZW1lbnRMaXN0W2ldLmNsaWVudFdpZHRoO1xyXG4gICAgICAgIGlmIChjYWxjV2lkdGggPj0gKHRoaXMud2lkdGhjb250ZW50IC0gODApKSB7XHJcblxyXG4gICAgICAgICAgaWYgKGNoaXBFbGVtZW50TGlzdC5sZW5ndGggPT09IChpICsgMSkgJiYgY2FsY1dpZHRoIDwgKHRoaXMud2lkdGhjb250ZW50IC0gODApKSB7XHJcblxyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgdGhpcy5jaGlwQ291bnQgPSBjaGlwRWxlbWVudExpc3QubGVuZ3RoIC0gaTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmIChjYWxjV2lkdGggPj0gKHRoaXMud2lkdGhjb250ZW50IC0gMTgwKSkge1xyXG4gICAgICBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAgICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgICAgaWYgKGNoaXBXcmFwcGVyKSB7XHJcbiAgICAgICAgdGhpcy5yZW5kZXJlci5hZGRDbGFzcyhjaGlwV3JhcHBlciwgJ2NvbnRlbnQnKTtcclxuICAgICAgICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNTRweCc7XHJcbiAgICAgICAgY2hpcFdyYXBwZXIuc3R5bGVbJ292ZXJmbG93LXknXSA9ICdhdXRvJztcclxuICAgICAgICAvLyB0aGlzLnJlbmRlcmVyLmxpc3RlbihjaGlwV3JhcHBlciwgJ2NsaWNrJywgKCkgPT4ge1xyXG4gICAgICAgIC8vICAgcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcik7XHJcbiAgICAgICAgLy8gfSk7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgICAgICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgICByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKTtcclxuICAgIH1cclxuXHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKSB7XHJcbiAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJyc7XHJcbiAgY2hpcFdyYXBwZXIuc3R5bGUub3ZlcmZsb3cgPSAnJztcclxuICBjaGlwV3JhcHBlci5yZW1vdmVBbGxMaXN0ZW5lcnMoKTtcclxufVxyXG4iXX0=