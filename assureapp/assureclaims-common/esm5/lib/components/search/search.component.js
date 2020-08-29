/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/search/search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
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
        this.remoevFilterOption(filterCriteriaCol);
        this.search();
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
    SearchComponent.prototype.removeAll = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var allfilter = tslib_1.__spread(this.resultDisplay);
        // tslint:disable-next-line: prefer-for-of
        for (var i = 0; i < allfilter.length; i++) {
            this.remove(allfilter[i]);
        }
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
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    SearchComponent.prototype.remoevFilterOption = /**
     * @private
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    function (filterCriteriaCol) {
        /** @type {?} */
        var index = this.resultDisplay.indexOf(filterCriteriaCol);
        /** @type {?} */
        var resultIndex = this.result.indexOf(filterCriteriaCol);
        if (index >= 0) {
            // tslint:disable-next-line: prefer-for-of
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
                    styles: [".mat-form-field-infix{display:block;position:relative;-webkit-box-flex:1;flex:auto;min-width:0;width:100%}font{color:#fff}.searchcontainer{width:200px}@media (min-width:576px){.searchcontainer{width:200px}}@media (min-width:768px){.searchcontainer{width:400px}}@media (min-width:992px){.searchcontainer{width:700px}}mat-form-field::ng-deep .mat-form-field-infix{border-top:0!important}.chipfilter{margin-bottom:4%}.chipdxc{top:50%}assureclaims-common-search .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQ2hDLEtBQUssRUFBRSxNQUFNLEVBQTRCLFlBQVksRUFBRSxTQUFTLEVBQ2pFLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDckQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBZ0MsZUFBZSxFQUFFLE1BQU0sZ0NBQWdDLENBQUM7QUFHL0YsT0FBTyxFQUFFLEdBQUcsRUFBRSxTQUFTLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNoRCxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sMENBQTBDLENBQUM7Ozs7QUFDbkUsNkJBUUM7OztJQVBDLHdCQUFjOztJQUNkLDZCQUFtQjs7SUFDbkIsMkJBQWlCOztJQUNqQix1QkFBYzs7SUFDZCx5QkFBaUI7O0lBQ2pCLHVCQUFjOztJQUNkLHdCQUFlOztBQUdqQjtJQWdDRSx5QkFBb0IsRUFBYyxFQUFVLFFBQW1CO1FBQzdELG9FQUFvRTtRQUNwRSx3QkFBd0I7UUFDeEIsc0VBQXNFO1FBQ3RFLDJFQUEyRTtRQUo3RSxpQkFhQztRQWJtQixPQUFFLEdBQUYsRUFBRSxDQUFZO1FBQVUsYUFBUSxHQUFSLFFBQVEsQ0FBVztRQTFCdEQsZUFBVSxHQUFtQixJQUFJLEtBQUssRUFBVyxDQUFDO1FBQ2xELGFBQVEsR0FBRyxHQUFHLENBQUM7UUFDZixpQkFBWSxHQUFHLENBQUMsQ0FBQztRQUVoQixnQkFBVyxHQUEwQixJQUFJLFlBQVksRUFBVyxDQUFDO1FBQ2pFLGNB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QzNFLDBDQUF1RTs7SUFDdkUsbUNBQWlGOztJQWlEakYsa0NBR0M7O0lBRUQsaUNBUUM7O0lBQ0Qsa0NBRUM7Ozs7O0lBOURXLDZCQUFzQjs7Ozs7SUFBRSxtQ0FBMkI7Ozs7OztBQStNakUsU0FBUyxhQUFhLENBQUMsV0FBVztJQUNoQyxXQUFXLENBQUMsS0FBSyxDQUFDLE1BQU0sR0FBRyxFQUFFLENBQUM7SUFDOUIsV0FBVyxDQUFDLEtBQUssQ0FBQyxRQUFRLEdBQUcsRUFBRSxDQUFDO0lBQ2hDLFdBQVcsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDO0FBQ25DLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIEFmdGVyVmlld0luaXQsXHJcbiAgSW5wdXQsIE91dHB1dCwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzLCBFdmVudEVtaXR0ZXIsIFJlbmRlcmVyMlxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBDT01NQSwgRU5URVIgfSBmcm9tICdAYW5ndWxhci9jZGsva2V5Y29kZXMnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGggfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IEVBY3Rpb24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuZXhwb3J0IGludGVyZmFjZSBJRmlsdGVyIHtcclxuICBmaWVsZDogc3RyaW5nO1xyXG4gIGhlYWRlck5hbWU6IHN0cmluZztcclxuICBjaGlwVGV4dDogc3RyaW5nO1xyXG4gIGhpZGU6IGJvb2xlYW47XHJcbiAgZmlsdGVyPzogYm9vbGVhbjtcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIHZhbHVlPzogc3RyaW5nO1xyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tc2VhcmNoJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vc2VhcmNoLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9zZWFyY2guY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2VhcmNoQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMsIEFmdGVyVmlld0luaXQge1xyXG4gIEBJbnB1dCgpIGZpbHRlckxpc3Q6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgQElucHV0KCkgb3BlcnRhb3IgPSAnOic7XHJcbiAgQElucHV0KCkgd2lkdGhjb250ZW50ID0gMDtcclxuXHJcbiAgQE91dHB1dCgpIHNlYXJjaEV2ZW50OiBFdmVudEVtaXR0ZXI8RUFjdGlvbj4gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcbiAgQE91dHB1dCgpIHJlc3VsdFNldDogRXZlbnRFbWl0dGVyPEFycmF5PElGaWx0ZXI+PiA9IG5ldyBFdmVudEVtaXR0ZXI8QXJyYXk8SUZpbHRlcj4+KCk7XHJcblxyXG4gIHZpc2libGUgPSB0cnVlO1xyXG4gIHNlbGVjdGFibGUgPSB0cnVlO1xyXG4gIHJlbW92YWJsZSA9IHRydWU7XHJcbiAgc2VwYXJhdG9yS2V5c0NvZGVzOiBudW1iZXJbXSA9IFtFTlRFUiwgQ09NTUFdO1xyXG4gIHNlYXJjaEN0cmwgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBmaWx0ZXJlZENyaXRlcmlhTGlzdDogT2JzZXJ2YWJsZTxBcnJheTxJRmlsdGVyPj47XHJcbiAgcmVzdWx0RGlzcGxheTogQXJyYXk8SUZpbHRlcj4gPSBbXTtcclxuICByZXN1bHQ6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgbGlzdGVuZXJIYW5kbGVyOiBhbnk7XHJcbiAgYWxsQ3JpdGVyaWFMaXN0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGNoaXBDb3VudCA9IDA7XHJcbiAgLy8gcHVibGljIHJlbW92ZUFsbEZpbHRlciA9IHRoaXMucmVtb3ZlQWxsO1xyXG5cclxuICBAVmlld0NoaWxkKCdmaWx0ZXJJbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBmaWx0ZXJJbnB1dDogRWxlbWVudFJlZjxIVE1MSW5wdXRFbGVtZW50PjtcclxuICBAVmlld0NoaWxkKCdmaWVsZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdhdXRvJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdEF1dG9jb21wbGV0ZTogTWF0QXV0b2NvbXBsZXRlO1xyXG4gIEBWaWV3Q2hpbGQoJ2NoaXBMaXN0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGNoaXBsaXN0OiBFbGVtZW50UmVmO1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBlbDogRWxlbWVudFJlZiwgcHJpdmF0ZSByZW5kZXJlcjogUmVuZGVyZXIyKSB7XHJcbiAgICAvLyAvLyB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlcy5waXBlKFxyXG4gICAgLy8gLy8gICBzdGFydFdpdGgobnVsbCksXHJcbiAgICAvLyAvLyAgIG1hcCgoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIgfCBudWxsKSA9PiBmaWx0ZXJDcml0ZXJpYUNvbCA/XHJcbiAgICAvLyAvLyAgICAgdGhpcy5fZmlsdGVyKGZpbHRlckNyaXRlcmlhQ29sKSA6IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LnNsaWNlKCkpKTtcclxuXHJcbiAgICB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlc1xyXG4gICAgICAucGlwZShcclxuICAgICAgICBzdGFydFdpdGgoJycpLFxyXG4gICAgICAgIG1hcCh2YWx1ZSA9PiAoXHJcbiAgICAgICAgICAodHlwZW9mIHZhbHVlID09PSAnc3RyaW5nJykgfHwgdmFsdWUgPT09IG51bGwpID8gdmFsdWUgOiB2YWx1ZS5oZWFkZXJOYW1lKSxcclxuICAgICAgICBtYXAobmFtZSA9PiBuYW1lID8gdGhpcy5fZmlsdGVyKG5hbWUpIDogdGhpcy5hbGxDcml0ZXJpYUxpc3Quc2xpY2UoKSlcclxuICAgICAgKTtcclxuICB9XHJcblxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgbGV0IGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJy5tYXQtZm9ybS1maWVsZC1pbmZpeCcpO1xyXG4gICAgICBlbC5zdHlsZS53aWR0aCA9ICdhdXRvJztcclxuICAgICAgZWwuc3R5bGVbJ21hcmdpbi1sZWZ0J10gPSAnMiUnO1xyXG4gICAgICBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCdpbnB1dC5tYXQtY2hpcC1pbnB1dCcpO1xyXG4gICAgICAvLy8vIGVsLnN0eWxlLndpZHRoID0gJzgwMHB4JztcclxuICAgICAgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignbWF0LWZvcm0tZmllbGQtZmxleCcpO1xyXG4gICAgICBpZiAoZWwpIHtcclxuICAgICAgICBlbC5zdHlsZVsnYmFja2dyb3VuZC1jb2xvciddID0gJyMyMzYwOGEnO1xyXG4gICAgICAgIGVsLnN0eWxlWydib3JkZXItYm90dG9tJ10gPSAnMnB4IHNvbGlkIHdoaXRlJztcclxuICAgICAgfVxyXG5cclxuICAgIH0pO1xyXG4gIH1cclxuICBuZ09uSW5pdCgpIHtcclxuXHJcblxyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykge1xyXG4gICAgaWYgKGNoYW5nZXMuZmlsdGVyTGlzdCAmJiAoIWNoYW5nZXMuZmlsdGVyTGlzdC5maXJzdENoYW5nZSAmJiAoY2hhbmdlcy5maWx0ZXJMaXN0LnByZXZpb3VzVmFsdWUgIT09IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWUpKSkge1xyXG4gICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdCA9IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWU7XHJcbiAgICAgIGNvbnN0IGZpbHRlcmVkQXJyYXkgPSB0aGlzLmFsbENyaXRlcmlhTGlzdC5maWx0ZXIoKGZpbHRlckNvbCkgPT4ge1xyXG4gICAgICAgIHJldHVybiBmaWx0ZXJDb2wuZmlsdGVyID09PSB0cnVlO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5hbGxDcml0ZXJpYUxpc3QgPSBmaWx0ZXJlZEFycmF5O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25Gb2N1cyA9IChldmVudCkgPT4ge1xyXG4gICAgLy8vLyB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uRk9DVVMpO1xyXG4gIH1cclxuXHJcbiAgb25CbHVyID0gKGV2ZW50KSA9PiB7XHJcbiAgICAvLyBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAvLyAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAvLyBpZiAoY2hpcFdyYXBwZXIpIHtcclxuICAgIC8vICAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJzQwcHgnO1xyXG4gICAgLy8gICBjaGlwV3JhcHBlci5zdHlsZS5vdmVyZmxvdyA9ICdoaWRkZW4nO1xyXG4gICAgLy8gfVxyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQkxVUik7XHJcbiAgfVxyXG4gIG9uQmx1cjEgPSAoZXZlbnQpID0+IHtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkJMVVIpO1xyXG4gIH1cclxuXHJcbiAgYWRkKGV2ZW50OiBNYXRDaGlwSW5wdXRFdmVudCk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXQgPSBldmVudC5pbnB1dDtcclxuICAgIGNvbnN0IHZhbHVlID0gZXZlbnQudmFsdWU7XHJcblxyXG4gICAgaWYgKCh2YWx1ZSB8fCAnJykudHJpbSgpKSB7XHJcbiAgICAgIGNvbnN0IHNlYXJjaENyaXRlcmlhID0gdmFsdWUuc3BsaXQoJzonKTtcclxuICAgICAgaWYgKHNlYXJjaENyaXRlcmlhLmxlbmd0aCA9PT0gMikge1xyXG4gICAgICAgIGlmICh2YWx1ZS5zcGxpdCgnOicpWzFdID09PSAnJykge1xyXG4gICAgICAgICAgcmV0dXJuO1xyXG4gICAgICAgIH1cclxuICAgICAgICBjb25zdCB2YWx1ZUZpbHRlcjogQXJyYXk8SUZpbHRlcj4gPSB0aGlzLmFsbENyaXRlcmlhTGlzdFxyXG4gICAgICAgICAgLmZpbHRlcigob3B0aW9uLCBpbmRleCkgPT4gb3B0aW9uLmhlYWRlck5hbWUudG9Mb3dlckNhc2UoKVxyXG4gICAgICAgICAgICAuaW5kZXhPZihzZWFyY2hDcml0ZXJpYVswXS50b0xvd2VyQ2FzZSgpLnRyaW0oKSkgPT09IDApO1xyXG5cclxuICAgICAgICBpZiAodmFsdWVGaWx0ZXIgJiYgdmFsdWVGaWx0ZXIubGVuZ3RoID09PSAxKSB7XHJcbiAgICAgICAgICB2YWx1ZUZpbHRlclswXS5oaWRlID0gdHJ1ZTtcclxuICAgICAgICAgIGNvbnN0IHJlc3VsdFNldDogSUZpbHRlciA9IHtcclxuICAgICAgICAgICAgZmllbGQ6IHZhbHVlRmlsdGVyWzBdLmZpZWxkLFxyXG4gICAgICAgICAgICBjaGlwVGV4dDogdmFsdWUsXHJcbiAgICAgICAgICAgIGhlYWRlck5hbWU6IHZhbHVlRmlsdGVyWzBdLmhlYWRlck5hbWUsXHJcbiAgICAgICAgICAgIHZhbHVlOiBzZWFyY2hDcml0ZXJpYVsxXS50cmltKCksXHJcbiAgICAgICAgICAgIHR5cGU6IHZhbHVlRmlsdGVyWzBdLnR5cGUsXHJcbiAgICAgICAgICAgIGhpZGU6IGZhbHNlXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQucHVzaChyZXN1bHRTZXQpO1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHREaXNwbGF5LnB1c2gocmVzdWx0U2V0KTtcclxuICAgICAgICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkFERCk7XHJcbiAgICAgICAgICB0aGlzLnNlYXJjaCgpO1xyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBpZiAoaW5wdXQpIHtcclxuICAgICAgaW5wdXQudmFsdWUgPSAnJztcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLnNlYXJjaEN0cmwuc2V0VmFsdWUoJycpO1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHNlYXJjaCgpOiB2b2lkIHtcclxuICAgIHRoaXMucmVzdWx0U2V0LmVtaXQodGhpcy5yZXN1bHQpO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlKGZpbHRlckNyaXRlcmlhQ29sOiBJRmlsdGVyKTogdm9pZCB7XHJcbiAgICB0aGlzLnJlbW9ldkZpbHRlck9wdGlvbihmaWx0ZXJDcml0ZXJpYUNvbCk7XHJcbiAgICB0aGlzLnNlYXJjaCgpO1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHJlbW92ZUFsbCgpIHtcclxuICAgIGNvbnN0IGFsbGZpbHRlcjogQXJyYXk8SUZpbHRlcj4gPSBbLi4udGhpcy5yZXN1bHREaXNwbGF5XTtcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCBhbGxmaWx0ZXIubGVuZ3RoOyBpKyspIHtcclxuICAgICAgdGhpcy5yZW1vdmUoYWxsZmlsdGVyW2ldKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNlbGVjdGVkKGV2ZW50OiBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50KTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMucmVzdWx0RGlzcGxheS5wdXNoKGV2ZW50Lm9wdGlvbi52aWV3VmFsdWUpO1xyXG4gICAgbGV0IHZhbCA9IGV2ZW50Lm9wdGlvbi52aWV3VmFsdWU7XHJcbiAgICB2YWwgPSB2YWwucmVwbGFjZSgnOicsICcnKTtcclxuICAgIHZhbCArPSAnOic7XHJcbiAgICB0aGlzLmZpbHRlcklucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSB2YWw7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5BREQpO1xyXG4gICAgdGhpcy5zZWFyY2hDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gIH1cclxuXHJcbiAgZGlzcGxheUZuKHVzZXI6IElGaWx0ZXIpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHVzZXIgJiYgdXNlci5oZWFkZXJOYW1lID8gdXNlci5oZWFkZXJOYW1lIDogJyc7XHJcbiAgfVxyXG5cclxuXHJcbiAgcHJpdmF0ZSBfZmlsdGVyKG5hbWU6IHN0cmluZyk6IElGaWx0ZXJbXSB7XHJcbiAgICBjb25zdCBmaWx0ZXJWYWx1ZSA9IG5hbWUudG9Mb3dlckNhc2UoKTtcclxuXHJcbiAgICByZXR1cm4gdGhpcy5hbGxDcml0ZXJpYUxpc3QuZmlsdGVyKG9wdGlvbiA9PiBvcHRpb24uaGVhZGVyTmFtZS50b0xvd2VyQ2FzZSgpLmluZGV4T2YoZmlsdGVyVmFsdWUpID09PSAwKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVtb2V2RmlsdGVyT3B0aW9uKGZpbHRlckNyaXRlcmlhQ29sKSB7XHJcbiAgICBjb25zdCBpbmRleCA9IHRoaXMucmVzdWx0RGlzcGxheS5pbmRleE9mKGZpbHRlckNyaXRlcmlhQ29sKTtcclxuICAgIGNvbnN0IHJlc3VsdEluZGV4ID0gdGhpcy5yZXN1bHQuaW5kZXhPZihmaWx0ZXJDcml0ZXJpYUNvbCk7XHJcbiAgICBpZiAoaW5kZXggPj0gMCkge1xyXG5cclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5hbGxDcml0ZXJpYUxpc3QubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5hbGxDcml0ZXJpYUxpc3RbaV0uZmllbGQudG9Mb3dlckNhc2UoKSA9PT0gZmlsdGVyQ3JpdGVyaWFDb2wuZmllbGQudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgdGhpcy5hbGxDcml0ZXJpYUxpc3RbaV0uaGlkZSA9IGZhbHNlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLnJlc3VsdERpc3BsYXkuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKHJlc3VsdEluZGV4LCAxKTtcclxuICAgICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uUkVNT1ZFKTtcclxuICAgIH1cclxuICB9XHJcbiAgcHJpdmF0ZSBjYWxjU3R5bGUoKSB7XHJcbiAgICBjb25zdCBjaGlwRWxlbWVudExpc3QgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50IGFzIEhUTUxFbGVtZW50KVxyXG4gICAgICAucXVlcnlTZWxlY3RvckFsbCgnLm1hdC1jaGlwJyk7XHJcbiAgICBsZXQgY2FsY1dpZHRoID0gMDtcclxuICAgIGlmIChjaGlwRWxlbWVudExpc3QpIHtcclxuICAgICAgdGhpcy5jaGlwQ291bnQgPSAwO1xyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBjaGlwRWxlbWVudExpc3QubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjYWxjV2lkdGggKz0gY2hpcEVsZW1lbnRMaXN0W2ldLmNsaWVudFdpZHRoO1xyXG4gICAgICAgIGlmIChjYWxjV2lkdGggPj0gKHRoaXMud2lkdGhjb250ZW50IC0gODApKSB7XHJcblxyXG4gICAgICAgICAgaWYgKGNoaXBFbGVtZW50TGlzdC5sZW5ndGggPT09IChpICsgMSkgJiYgY2FsY1dpZHRoIDwgKHRoaXMud2lkdGhjb250ZW50IC0gODApKSB7XHJcblxyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgdGhpcy5jaGlwQ291bnQgPSBjaGlwRWxlbWVudExpc3QubGVuZ3RoIC0gaTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmIChjYWxjV2lkdGggPj0gKHRoaXMud2lkdGhjb250ZW50IC0gMTgwKSkge1xyXG4gICAgICBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAgICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgICAgaWYgKGNoaXBXcmFwcGVyKSB7XHJcbiAgICAgICAgdGhpcy5yZW5kZXJlci5hZGRDbGFzcyhjaGlwV3JhcHBlciwgJ2NvbnRlbnQnKTtcclxuICAgICAgICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNTRweCc7XHJcbiAgICAgICAgY2hpcFdyYXBwZXIuc3R5bGVbJ292ZXJmbG93LXknXSA9ICdhdXRvJztcclxuICAgICAgICAvLyB0aGlzLnJlbmRlcmVyLmxpc3RlbihjaGlwV3JhcHBlciwgJ2NsaWNrJywgKCkgPT4ge1xyXG4gICAgICAgIC8vICAgcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcik7XHJcbiAgICAgICAgLy8gfSk7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgICAgICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgICByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKTtcclxuICAgIH1cclxuXHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKSB7XHJcbiAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJyc7XHJcbiAgY2hpcFdyYXBwZXIuc3R5bGUub3ZlcmZsb3cgPSAnJztcclxuICBjaGlwV3JhcHBlci5yZW1vdmVBbGxMaXN0ZW5lcnMoKTtcclxufVxyXG4iXX0=