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
    IFilter.prototype.allowfilter;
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
                return filterCol.allowfilter === true;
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
                    selector: 'dxc-claims-search',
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2VhcmNoL3NlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFBRSxVQUFVLEVBQUUsU0FBUyxFQUNoQyxLQUFLLEVBQUUsTUFBTSxFQUE0QixZQUFZLEVBQUUsU0FBUyxFQUNqRSxNQUFNLGVBQWUsQ0FBQztBQUV2QixPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQWdDLGVBQWUsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRy9GLE9BQU8sRUFBRSxHQUFHLEVBQUUsU0FBUyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDaEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDOzs7O0FBQ25FLDZCQVFDOzs7SUFQQyx3QkFBYzs7SUFDZCw2QkFBbUI7O0lBQ25CLDJCQUFpQjs7SUFDakIsdUJBQWM7O0lBQ2QsOEJBQXNCOztJQUN0Qix1QkFBYzs7SUFDZCx3QkFBZTs7QUFHakI7SUFnQ0UseUJBQW9CLEVBQWMsRUFBVSxRQUFtQjtRQUM3RCxvRUFBb0U7UUFDcEUsd0JBQXdCO1FBQ3hCLHNFQUFzRTtRQUN0RSwyRUFBMkU7UUFKN0UsaUJBYUM7UUFibUIsT0FBRSxHQUFGLEVBQUUsQ0FBWTtRQUFVLGFBQVEsR0FBUixRQUFRLENBQVc7UUExQnRELGVBQVUsR0FBbUIsSUFBSSxLQUFLLEVBQVcsQ0FBQztRQUNsRCxhQUFRLEdBQUcsR0FBRyxDQUFDO1FBQ2YsaUJBQVksR0FBRyxDQUFDLENBQUM7UUFFaEIsZ0JBQVcsR0FBMEIsSUFBSSxZQUFZLEVBQVcsQ0FBQztRQUNqRSxjQUFTLEdBQWlDLElBQUksWUFBWSxFQUFrQixDQUFDO1FBRXZGLFlBQU8sR0FBRyxJQUFJLENBQUM7UUFDZixlQUFVLEdBQUcsSUFBSSxDQUFDO1FBQ2xCLGNBQVMsR0FBRyxJQUFJLENBQUM7UUFDakIsdUJBQWtCLEdBQWEsQ0FBQyxLQUFLLEVBQUUsS0FBSyxDQUFDLENBQUM7UUFDOUMsZUFBVSxHQUFHLElBQUksV0FBVyxFQUFFLENBQUM7UUFFL0Isa0JBQWEsR0FBbUIsRUFBRSxDQUFDO1FBQ25DLFdBQU0sR0FBbUIsSUFBSSxLQUFLLEVBQVcsQ0FBQztRQUU5QyxvQkFBZSxHQUFtQixJQUFJLEtBQUssRUFBVyxDQUFDO1FBQ3ZELGNBQVMsR0FBRyxDQUFDLENBQUM7UUF1RGQsWUFBTzs7OztRQUFHLFVBQUMsS0FBSztZQUNkLHNCQUFzQjtZQUN0QixLQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDdkMsQ0FBQyxFQUFBO1FBRUQsV0FBTTs7OztRQUFHLFVBQUMsS0FBSztZQUNiLDhDQUE4QztZQUM5Qyw4Q0FBOEM7WUFDOUMscUJBQXFCO1lBQ3JCLHVDQUF1QztZQUN2QywyQ0FBMkM7WUFDM0MsSUFBSTtZQUNKLEtBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQztRQUN0QyxDQUFDLEVBQUE7UUFDRCxZQUFPOzs7O1FBQUcsVUFBQyxLQUFLO1lBQ2QsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDO1FBQ3RDLENBQUMsRUFBQTtRQXhEQyxJQUFJLENBQUMsb0JBQW9CLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxZQUFZO2FBQ3JELElBQUksQ0FDSCxTQUFTLENBQUMsRUFBRSxDQUFDLEVBQ2IsR0FBRzs7OztRQUFDLFVBQUEsS0FBSyxJQUFJLE9BQUEsQ0FDWCxDQUFDLE9BQU8sS0FBSyxLQUFLLFFBQVEsQ0FBQyxJQUFJLEtBQUssS0FBSyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxLQUFLLENBQUMsVUFBVSxFQUQ5RCxDQUM4RCxFQUFDLEVBQzVFLEdBQUc7Ozs7UUFBQyxVQUFBLElBQUksSUFBSSxPQUFBLElBQUksQ0FBQyxDQUFDLENBQUMsS0FBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSSxDQUFDLGVBQWUsQ0FBQyxLQUFLLEVBQUUsRUFBeEQsQ0FBd0QsRUFBQyxDQUN0RSxDQUFDO0lBQ04sQ0FBQzs7OztJQUdELHlDQUFlOzs7SUFBZjtRQUFBLGlCQWNDO1FBYkMsVUFBVTs7O1FBQUM7O2dCQUNMLEVBQUUsR0FBRyxLQUFJLENBQUMsS0FBSyxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsdUJBQXVCLENBQUM7WUFDeEUsRUFBRSxDQUFDLEtBQUssQ0FBQyxLQUFLLEdBQUcsTUFBTSxDQUFDO1lBQ3hCLEVBQUUsQ0FBQyxLQUFLLENBQUMsYUFBYSxDQUFDLEdBQUcsSUFBSSxDQUFDO1lBQy9CLEVBQUUsR0FBRyxLQUFJLENBQUMsS0FBSyxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsc0JBQXNCLENBQUMsQ0FBQztZQUNwRSw4QkFBOEI7WUFDOUIsRUFBRSxHQUFHLEtBQUksQ0FBQyxLQUFLLENBQUMsYUFBYSxDQUFDLGFBQWEsQ0FBQyxxQkFBcUIsQ0FBQyxDQUFDO1lBQ25FLElBQUksRUFBRSxFQUFFO2dCQUNOLEVBQUUsQ0FBQyxLQUFLLENBQUMsa0JBQWtCLENBQUMsR0FBRyxTQUFTLENBQUM7Z0JBQ3pDLEVBQUUsQ0FBQyxLQUFLLENBQUMsZUFBZSxDQUFDLEdBQUcsaUJBQWlCLENBQUM7YUFDL0M7UUFFSCxDQUFDLEVBQUMsQ0FBQztJQUNMLENBQUM7Ozs7SUFDRCxrQ0FBUTs7O0lBQVI7SUFHQSxDQUFDOzs7OztJQUVELHFDQUFXOzs7O0lBQVgsVUFBWSxPQUFzQjtRQUNoQyxJQUFJLE9BQU8sQ0FBQyxVQUFVLElBQUksQ0FBQyxDQUFDLE9BQU8sQ0FBQyxVQUFVLENBQUMsV0FBVyxJQUFJLENBQUMsT0FBTyxDQUFDLFVBQVUsQ0FBQyxhQUFhLEtBQUssT0FBTyxDQUFDLFVBQVUsQ0FBQyxZQUFZLENBQUMsQ0FBQyxFQUFFO1lBQ3JJLElBQUksQ0FBQyxlQUFlLEdBQUcsT0FBTyxDQUFDLFVBQVUsQ0FBQyxZQUFZLENBQUM7O2dCQUNqRCxhQUFhLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxNQUFNOzs7O1lBQUMsVUFBQyxTQUFTO2dCQUMxRCxPQUFPLFNBQVMsQ0FBQyxXQUFXLEtBQUssSUFBSSxDQUFDO1lBQ3hDLENBQUMsRUFBQztZQUNGLElBQUksQ0FBQyxlQUFlLEdBQUcsYUFBYSxDQUFDO1NBQ3RDO0lBQ0gsQ0FBQzs7Ozs7SUFvQkQsNkJBQUc7Ozs7SUFBSCxVQUFJLEtBQXdCO1FBQTVCLGlCQXlDQzs7WUF4Q08sS0FBSyxHQUFHLEtBQUssQ0FBQyxLQUFLOztZQUNuQixLQUFLLEdBQUcsS0FBSyxDQUFDLEtBQUs7UUFFekIsSUFBSSxDQUFDLEtBQUssSUFBSSxFQUFFLENBQUMsQ0FBQyxJQUFJLEVBQUUsRUFBRTs7Z0JBQ2xCLGdCQUFjLEdBQUcsS0FBSyxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUM7WUFDdkMsSUFBSSxnQkFBYyxDQUFDLE1BQU0sS0FBSyxDQUFDLEVBQUU7Z0JBQy9CLElBQUksS0FBSyxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUFFLEVBQUU7b0JBQzlCLE9BQU87aUJBQ1I7O29CQUNLLFdBQVcsR0FBbUIsSUFBSSxDQUFDLGVBQWU7cUJBQ3JELE1BQU07Ozs7O2dCQUFDLFVBQUMsTUFBTSxFQUFFLEtBQUssSUFBSyxPQUFBLE1BQU0sQ0FBQyxVQUFVLENBQUMsV0FBVyxFQUFFO3FCQUN2RCxPQUFPLENBQUMsZ0JBQWMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxXQUFXLEVBQUUsQ0FBQyxJQUFJLEVBQUUsQ0FBQyxLQUFLLENBQUMsRUFEN0IsQ0FDNkIsRUFBQztnQkFFM0QsSUFBSSxXQUFXLElBQUksV0FBVyxDQUFDLE1BQU0sS0FBSyxDQUFDLEVBQUU7b0JBQzNDLFdBQVcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJLEdBQUcsSUFBSSxDQUFDOzt3QkFDckIsU0FBUyxHQUFZO3dCQUN6QixLQUFLLEVBQUUsV0FBVyxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUs7d0JBQzNCLFFBQVEsRUFBRSxLQUFLO3dCQUNmLFVBQVUsRUFBRSxXQUFXLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVTt3QkFDckMsS0FBSyxFQUFFLGdCQUFjLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxFQUFFO3dCQUMvQixJQUFJLEVBQUUsV0FBVyxDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUk7d0JBQ3pCLElBQUksRUFBRSxLQUFLO3FCQUNaO29CQUNELElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDO29CQUM1QixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQztvQkFDbkMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxDQUFDO29CQUNuQyxJQUFJLENBQUMsTUFBTSxFQUFFLENBQUM7aUJBRWY7YUFDRjtTQUNGO1FBRUQsSUFBSSxLQUFLLEVBQUU7WUFDVCxLQUFLLENBQUMsS0FBSyxHQUFHLEVBQUUsQ0FBQztTQUNsQjtRQUVELElBQUksQ0FBQyxVQUFVLENBQUMsUUFBUSxDQUFDLEVBQUUsQ0FBQyxDQUFDO1FBQzdCLFVBQVU7OztRQUFDO1lBQ1QsS0FBSSxDQUFDLFNBQVMsRUFBRSxDQUFDO1FBQ25CLENBQUMsR0FBRSxDQUFDLENBQUMsQ0FBQztJQUNSLENBQUM7Ozs7SUFFRCxnQ0FBTTs7O0lBQU47UUFDRSxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDbkMsQ0FBQzs7Ozs7SUFFRCxnQ0FBTTs7OztJQUFOLFVBQU8saUJBQTBCO1FBQWpDLGlCQU1DO1FBTEMsSUFBSSxDQUFDLGtCQUFrQixDQUFDLGlCQUFpQixDQUFDLENBQUM7UUFDM0MsSUFBSSxDQUFDLE1BQU0sRUFBRSxDQUFDO1FBQ2QsVUFBVTs7O1FBQUM7WUFDVCxLQUFJLENBQUMsU0FBUyxFQUFFLENBQUM7UUFDbkIsQ0FBQyxHQUFFLENBQUMsQ0FBQyxDQUFDO0lBQ1IsQ0FBQzs7OztJQUVELG1DQUFTOzs7SUFBVDs7WUFDUSxTQUFTLG9CQUF1QixJQUFJLENBQUMsYUFBYSxDQUFDO1FBQ3pELDBDQUEwQztRQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsU0FBUyxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTtZQUN6QyxJQUFJLENBQUMsTUFBTSxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO1NBQzNCO0lBQ0gsQ0FBQzs7Ozs7SUFFRCxrQ0FBUTs7OztJQUFSLFVBQVMsS0FBbUM7OztZQUV0QyxHQUFHLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxTQUFTO1FBQ2hDLEdBQUcsR0FBRyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsRUFBRSxFQUFFLENBQUMsQ0FBQztRQUMzQixHQUFHLElBQUksR0FBRyxDQUFDO1FBQ1gsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsS0FBSyxHQUFHLEdBQUcsQ0FBQztRQUMzQyxJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDLENBQUM7UUFDbkMsSUFBSSxDQUFDLFVBQVUsQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDakMsQ0FBQzs7Ozs7SUFFRCxtQ0FBUzs7OztJQUFULFVBQVUsSUFBYTtRQUNyQixPQUFPLElBQUksSUFBSSxJQUFJLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUM7SUFDeEQsQ0FBQzs7Ozs7O0lBR08saUNBQU87Ozs7O0lBQWYsVUFBZ0IsSUFBWTs7WUFDcEIsV0FBVyxHQUFHLElBQUksQ0FBQyxXQUFXLEVBQUU7UUFFdEMsT0FBTyxJQUFJLENBQUMsZUFBZSxDQUFDLE1BQU07Ozs7UUFBQyxVQUFBLE1BQU0sSUFBSSxPQUFBLE1BQU0sQ0FBQyxVQUFVLENBQUMsV0FBVyxFQUFFLENBQUMsT0FBTyxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsRUFBMUQsQ0FBMEQsRUFBQyxDQUFDO0lBQzNHLENBQUM7Ozs7OztJQUVPLDRDQUFrQjs7Ozs7SUFBMUIsVUFBMkIsaUJBQWlCOztZQUNwQyxLQUFLLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxPQUFPLENBQUMsaUJBQWlCLENBQUM7O1lBQ3JELFdBQVcsR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxpQkFBaUIsQ0FBQztRQUMxRCxJQUFJLEtBQUssSUFBSSxDQUFDLEVBQUU7WUFFZCwwQ0FBMEM7WUFDMUMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO2dCQUNwRCxJQUFJLElBQUksQ0FBQyxlQUFlLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLFdBQVcsRUFBRSxLQUFLLGlCQUFpQixDQUFDLEtBQUssQ0FBQyxXQUFXLEVBQUUsRUFBRTtvQkFDekYsSUFBSSxDQUFDLGVBQWUsQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJLEdBQUcsS0FBSyxDQUFDO29CQUNyQyxNQUFNO2lCQUNQO2FBQ0Y7WUFFRCxJQUFJLENBQUMsYUFBYSxDQUFDLE1BQU0sQ0FBQyxLQUFLLEVBQUUsQ0FBQyxDQUFDLENBQUM7WUFDcEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsV0FBVyxFQUFFLENBQUMsQ0FBQyxDQUFDO1lBQ25DLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztTQUN2QztJQUNILENBQUM7Ozs7O0lBQ08sbUNBQVM7Ozs7SUFBakI7O1lBQ1EsZUFBZSxHQUFHLENBQUMsbUJBQUEsSUFBSSxDQUFDLEVBQUUsQ0FBQyxhQUFhLEVBQWUsQ0FBQzthQUMzRCxnQkFBZ0IsQ0FBQyxXQUFXLENBQUM7O1lBQzVCLFNBQVMsR0FBRyxDQUFDO1FBQ2pCLElBQUksZUFBZSxFQUFFO1lBQ25CLElBQUksQ0FBQyxTQUFTLEdBQUcsQ0FBQyxDQUFDO1lBQ25CLDBDQUEwQztZQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsZUFBZSxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTtnQkFDL0MsU0FBUyxJQUFJLGVBQWUsQ0FBQyxDQUFDLENBQUMsQ0FBQyxXQUFXLENBQUM7Z0JBQzVDLElBQUksU0FBUyxJQUFJLENBQUMsSUFBSSxDQUFDLFlBQVksR0FBRyxFQUFFLENBQUMsRUFBRTtvQkFFekMsSUFBSSxlQUFlLENBQUMsTUFBTSxLQUFLLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQyxJQUFJLFNBQVMsR0FBRyxDQUFDLElBQUksQ0FBQyxZQUFZLEdBQUcsRUFBRSxDQUFDLEVBQUU7cUJBRS9FO3lCQUFNO3dCQUNMLElBQUksQ0FBQyxTQUFTLEdBQUcsZUFBZSxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUM7cUJBQzdDO29CQUNELE1BQU07aUJBQ1A7YUFDRjtTQUNGO1FBRUQsSUFBSSxTQUFTLElBQUksQ0FBQyxJQUFJLENBQUMsWUFBWSxHQUFHLEdBQUcsQ0FBQyxFQUFFOztnQkFDcEMsV0FBVyxHQUFHLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxhQUFhLENBQUM7aUJBQ3hDLGFBQWEsQ0FBQyx3QkFBd0IsQ0FBQztZQUMxQyxJQUFJLFdBQVcsRUFBRTtnQkFDZixJQUFJLENBQUMsUUFBUSxDQUFDLFFBQVEsQ0FBQyxXQUFXLEVBQUUsU0FBUyxDQUFDLENBQUM7Z0JBQy9DLFdBQVcsQ0FBQyxLQUFLLENBQUMsTUFBTSxHQUFHLE1BQU0sQ0FBQztnQkFDbEMsV0FBVyxDQUFDLEtBQUssQ0FBQyxZQUFZLENBQUMsR0FBRyxNQUFNLENBQUM7Z0JBQ3pDLHFEQUFxRDtnQkFDckQsZ0NBQWdDO2dCQUNoQyxNQUFNO2FBQ1A7U0FDRjthQUFNOztnQkFDQyxXQUFXLEdBQUcsQ0FBQyxJQUFJLENBQUMsRUFBRSxDQUFDLGFBQWEsQ0FBQztpQkFDeEMsYUFBYSxDQUFDLHdCQUF3QixDQUFDO1lBQzFDLGFBQWEsQ0FBQyxXQUFXLENBQUMsQ0FBQztTQUM1QjtJQUVILENBQUM7O2dCQTVPRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtvQkFDN0IsazFEQUFzQzs7aUJBRXZDOzs7O2dCQXpCWSxVQUFVO2dCQUNrQyxTQUFTOzs7NkJBMEIvRCxLQUFLOzJCQUNMLEtBQUs7K0JBQ0wsS0FBSzs4QkFFTCxNQUFNOzRCQUNOLE1BQU07OEJBZU4sU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7d0JBQzFDLFNBQVMsU0FBQyxPQUFPLEVBQUUsRUFBRSxJQUFJLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7a0NBQ3RELFNBQVMsU0FBQyxNQUFNLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOzJCQUNuQyxTQUFTLFNBQUMsVUFBVSxFQUFFLEVBQUUsSUFBSSxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOztJQWdONUQsc0JBQUM7Q0FBQSxBQTdPRCxJQTZPQztTQXhPWSxlQUFlOzs7SUFDMUIscUNBQTJEOztJQUMzRCxtQ0FBd0I7O0lBQ3hCLHVDQUEwQjs7SUFFMUIsc0NBQTJFOztJQUMzRSxvQ0FBdUY7O0lBRXZGLGtDQUFlOztJQUNmLHFDQUFrQjs7SUFDbEIsb0NBQWlCOztJQUNqQiw2Q0FBOEM7O0lBQzlDLHFDQUErQjs7SUFDL0IsK0NBQWlEOztJQUNqRCx3Q0FBbUM7O0lBQ25DLGlDQUE4Qzs7SUFDOUMsMENBQXFCOztJQUNyQiwwQ0FBdUQ7O0lBQ3ZELG9DQUFjOztJQUdkLHNDQUF1Rjs7SUFDdkYsZ0NBQTJFOztJQUMzRSwwQ0FBdUU7O0lBQ3ZFLG1DQUFpRjs7SUFpRGpGLGtDQUdDOztJQUVELGlDQVFDOztJQUNELGtDQUVDOzs7OztJQTlEVyw2QkFBc0I7Ozs7O0lBQUUsbUNBQTJCOzs7Ozs7QUErTWpFLFNBQVMsYUFBYSxDQUFDLFdBQVc7SUFDaEMsV0FBVyxDQUFDLEtBQUssQ0FBQyxNQUFNLEdBQUcsRUFBRSxDQUFDO0lBQzlCLFdBQVcsQ0FBQyxLQUFLLENBQUMsUUFBUSxHQUFHLEVBQUUsQ0FBQztJQUNoQyxXQUFXLENBQUMsa0JBQWtCLEVBQUUsQ0FBQztBQUNuQyxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBBZnRlclZpZXdJbml0LFxyXG4gIElucHV0LCBPdXRwdXQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcywgRXZlbnRFbWl0dGVyLCBSZW5kZXJlcjJcclxufSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgQ09NTUEsIEVOVEVSIH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2tleWNvZGVzJztcclxuaW1wb3J0IHsgRm9ybUNvbnRyb2wgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQsIE1hdEF1dG9jb21wbGV0ZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2F1dG9jb21wbGV0ZSc7XHJcbmltcG9ydCB7IE1hdENoaXBJbnB1dEV2ZW50IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvY2hpcHMnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgc3RhcnRXaXRoIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZpbHRlciB7XHJcbiAgZmllbGQ6IHN0cmluZztcclxuICBoZWFkZXJOYW1lOiBzdHJpbmc7XHJcbiAgY2hpcFRleHQ6IHN0cmluZztcclxuICBoaWRlOiBib29sZWFuO1xyXG4gIGFsbG93ZmlsdGVyPzogYm9vbGVhbjtcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIHZhbHVlPzogc3RyaW5nO1xyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtc2VhcmNoJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vc2VhcmNoLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9zZWFyY2guY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2VhcmNoQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMsIEFmdGVyVmlld0luaXQge1xyXG4gIEBJbnB1dCgpIGZpbHRlckxpc3Q6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgQElucHV0KCkgb3BlcnRhb3IgPSAnOic7XHJcbiAgQElucHV0KCkgd2lkdGhjb250ZW50ID0gMDtcclxuXHJcbiAgQE91dHB1dCgpIHNlYXJjaEV2ZW50OiBFdmVudEVtaXR0ZXI8RUFjdGlvbj4gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcbiAgQE91dHB1dCgpIHJlc3VsdFNldDogRXZlbnRFbWl0dGVyPEFycmF5PElGaWx0ZXI+PiA9IG5ldyBFdmVudEVtaXR0ZXI8QXJyYXk8SUZpbHRlcj4+KCk7XHJcblxyXG4gIHZpc2libGUgPSB0cnVlO1xyXG4gIHNlbGVjdGFibGUgPSB0cnVlO1xyXG4gIHJlbW92YWJsZSA9IHRydWU7XHJcbiAgc2VwYXJhdG9yS2V5c0NvZGVzOiBudW1iZXJbXSA9IFtFTlRFUiwgQ09NTUFdO1xyXG4gIHNlYXJjaEN0cmwgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBmaWx0ZXJlZENyaXRlcmlhTGlzdDogT2JzZXJ2YWJsZTxBcnJheTxJRmlsdGVyPj47XHJcbiAgcmVzdWx0RGlzcGxheTogQXJyYXk8SUZpbHRlcj4gPSBbXTtcclxuICByZXN1bHQ6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgbGlzdGVuZXJIYW5kbGVyOiBhbnk7XHJcbiAgYWxsQ3JpdGVyaWFMaXN0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGNoaXBDb3VudCA9IDA7XHJcbiAgLy8gcHVibGljIHJlbW92ZUFsbEZpbHRlciA9IHRoaXMucmVtb3ZlQWxsO1xyXG5cclxuICBAVmlld0NoaWxkKCdmaWx0ZXJJbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBmaWx0ZXJJbnB1dDogRWxlbWVudFJlZjxIVE1MSW5wdXRFbGVtZW50PjtcclxuICBAVmlld0NoaWxkKCdmaWVsZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdhdXRvJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdEF1dG9jb21wbGV0ZTogTWF0QXV0b2NvbXBsZXRlO1xyXG4gIEBWaWV3Q2hpbGQoJ2NoaXBMaXN0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGNoaXBsaXN0OiBFbGVtZW50UmVmO1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBlbDogRWxlbWVudFJlZiwgcHJpdmF0ZSByZW5kZXJlcjogUmVuZGVyZXIyKSB7XHJcbiAgICAvLyAvLyB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlcy5waXBlKFxyXG4gICAgLy8gLy8gICBzdGFydFdpdGgobnVsbCksXHJcbiAgICAvLyAvLyAgIG1hcCgoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIgfCBudWxsKSA9PiBmaWx0ZXJDcml0ZXJpYUNvbCA/XHJcbiAgICAvLyAvLyAgICAgdGhpcy5fZmlsdGVyKGZpbHRlckNyaXRlcmlhQ29sKSA6IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LnNsaWNlKCkpKTtcclxuXHJcbiAgICB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlc1xyXG4gICAgICAucGlwZShcclxuICAgICAgICBzdGFydFdpdGgoJycpLFxyXG4gICAgICAgIG1hcCh2YWx1ZSA9PiAoXHJcbiAgICAgICAgICAodHlwZW9mIHZhbHVlID09PSAnc3RyaW5nJykgfHwgdmFsdWUgPT09IG51bGwpID8gdmFsdWUgOiB2YWx1ZS5oZWFkZXJOYW1lKSxcclxuICAgICAgICBtYXAobmFtZSA9PiBuYW1lID8gdGhpcy5fZmlsdGVyKG5hbWUpIDogdGhpcy5hbGxDcml0ZXJpYUxpc3Quc2xpY2UoKSlcclxuICAgICAgKTtcclxuICB9XHJcblxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgbGV0IGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJy5tYXQtZm9ybS1maWVsZC1pbmZpeCcpO1xyXG4gICAgICBlbC5zdHlsZS53aWR0aCA9ICdhdXRvJztcclxuICAgICAgZWwuc3R5bGVbJ21hcmdpbi1sZWZ0J10gPSAnMiUnO1xyXG4gICAgICBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCdpbnB1dC5tYXQtY2hpcC1pbnB1dCcpO1xyXG4gICAgICAvLy8vIGVsLnN0eWxlLndpZHRoID0gJzgwMHB4JztcclxuICAgICAgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignbWF0LWZvcm0tZmllbGQtZmxleCcpO1xyXG4gICAgICBpZiAoZWwpIHtcclxuICAgICAgICBlbC5zdHlsZVsnYmFja2dyb3VuZC1jb2xvciddID0gJyMyMzYwOGEnO1xyXG4gICAgICAgIGVsLnN0eWxlWydib3JkZXItYm90dG9tJ10gPSAnMnB4IHNvbGlkIHdoaXRlJztcclxuICAgICAgfVxyXG5cclxuICAgIH0pO1xyXG4gIH1cclxuICBuZ09uSW5pdCgpIHtcclxuXHJcblxyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykge1xyXG4gICAgaWYgKGNoYW5nZXMuZmlsdGVyTGlzdCAmJiAoIWNoYW5nZXMuZmlsdGVyTGlzdC5maXJzdENoYW5nZSAmJiAoY2hhbmdlcy5maWx0ZXJMaXN0LnByZXZpb3VzVmFsdWUgIT09IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWUpKSkge1xyXG4gICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdCA9IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWU7XHJcbiAgICAgIGNvbnN0IGZpbHRlcmVkQXJyYXkgPSB0aGlzLmFsbENyaXRlcmlhTGlzdC5maWx0ZXIoKGZpbHRlckNvbCkgPT4ge1xyXG4gICAgICAgIHJldHVybiBmaWx0ZXJDb2wuYWxsb3dmaWx0ZXIgPT09IHRydWU7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdCA9IGZpbHRlcmVkQXJyYXk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZvY3VzID0gKGV2ZW50KSA9PiB7XHJcbiAgICAvLy8vIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5GT0NVUyk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZXZlbnQpID0+IHtcclxuICAgIC8vIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgIC8vICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgIC8vIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgLy8gICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNDBweCc7XHJcbiAgICAvLyAgIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJ2hpZGRlbic7XHJcbiAgICAvLyB9XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5CTFVSKTtcclxuICB9XHJcbiAgb25CbHVyMSA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQkxVUik7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgY29uc3Qgc2VhcmNoQ3JpdGVyaWEgPSB2YWx1ZS5zcGxpdCgnOicpO1xyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID09PSAyKSB7XHJcbiAgICAgICAgaWYgKHZhbHVlLnNwbGl0KCc6JylbMV0gPT09ICcnKSB7XHJcbiAgICAgICAgICByZXR1cm47XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGNvbnN0IHZhbHVlRmlsdGVyOiBBcnJheTxJRmlsdGVyPiA9IHRoaXMuYWxsQ3JpdGVyaWFMaXN0XHJcbiAgICAgICAgICAuZmlsdGVyKChvcHRpb24sIGluZGV4KSA9PiBvcHRpb24uaGVhZGVyTmFtZS50b0xvd2VyQ2FzZSgpXHJcbiAgICAgICAgICAgIC5pbmRleE9mKHNlYXJjaENyaXRlcmlhWzBdLnRvTG93ZXJDYXNlKCkudHJpbSgpKSA9PT0gMCk7XHJcblxyXG4gICAgICAgIGlmICh2YWx1ZUZpbHRlciAmJiB2YWx1ZUZpbHRlci5sZW5ndGggPT09IDEpIHtcclxuICAgICAgICAgIHZhbHVlRmlsdGVyWzBdLmhpZGUgPSB0cnVlO1xyXG4gICAgICAgICAgY29uc3QgcmVzdWx0U2V0OiBJRmlsdGVyID0ge1xyXG4gICAgICAgICAgICBmaWVsZDogdmFsdWVGaWx0ZXJbMF0uZmllbGQsXHJcbiAgICAgICAgICAgIGNoaXBUZXh0OiB2YWx1ZSxcclxuICAgICAgICAgICAgaGVhZGVyTmFtZTogdmFsdWVGaWx0ZXJbMF0uaGVhZGVyTmFtZSxcclxuICAgICAgICAgICAgdmFsdWU6IHNlYXJjaENyaXRlcmlhWzFdLnRyaW0oKSxcclxuICAgICAgICAgICAgdHlwZTogdmFsdWVGaWx0ZXJbMF0udHlwZSxcclxuICAgICAgICAgICAgaGlkZTogZmFsc2VcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdC5wdXNoKHJlc3VsdFNldCk7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdERpc3BsYXkucHVzaChyZXN1bHRTZXQpO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQUREKTtcclxuICAgICAgICAgIHRoaXMuc2VhcmNoKCk7XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuc2VhcmNoQ3RybC5zZXRWYWx1ZSgnJyk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoKCk6IHZvaWQge1xyXG4gICAgdGhpcy5yZXN1bHRTZXQuZW1pdCh0aGlzLnJlc3VsdCk7XHJcbiAgfVxyXG5cclxuICByZW1vdmUoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIpOiB2b2lkIHtcclxuICAgIHRoaXMucmVtb2V2RmlsdGVyT3B0aW9uKGZpbHRlckNyaXRlcmlhQ29sKTtcclxuICAgIHRoaXMuc2VhcmNoKCk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlQWxsKCkge1xyXG4gICAgY29uc3QgYWxsZmlsdGVyOiBBcnJheTxJRmlsdGVyPiA9IFsuLi50aGlzLnJlc3VsdERpc3BsYXldO1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IGFsbGZpbHRlci5sZW5ndGg7IGkrKykge1xyXG4gICAgICB0aGlzLnJlbW92ZShhbGxmaWx0ZXJbaV0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5yZXN1bHREaXNwbGF5LnB1c2goZXZlbnQub3B0aW9uLnZpZXdWYWx1ZSk7XHJcbiAgICBsZXQgdmFsID0gZXZlbnQub3B0aW9uLnZpZXdWYWx1ZTtcclxuICAgIHZhbCA9IHZhbC5yZXBsYWNlKCc6JywgJycpO1xyXG4gICAgdmFsICs9ICc6JztcclxuICAgIHRoaXMuZmlsdGVySW5wdXQubmF0aXZlRWxlbWVudC52YWx1ZSA9IHZhbDtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkFERCk7XHJcbiAgICB0aGlzLnNlYXJjaEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4odXNlcjogSUZpbHRlcik6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdXNlciAmJiB1c2VyLmhlYWRlck5hbWUgPyB1c2VyLmhlYWRlck5hbWUgOiAnJztcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIF9maWx0ZXIobmFtZTogc3RyaW5nKTogSUZpbHRlcltdIHtcclxuICAgIGNvbnN0IGZpbHRlclZhbHVlID0gbmFtZS50b0xvd2VyQ2FzZSgpO1xyXG5cclxuICAgIHJldHVybiB0aGlzLmFsbENyaXRlcmlhTGlzdC5maWx0ZXIob3B0aW9uID0+IG9wdGlvbi5oZWFkZXJOYW1lLnRvTG93ZXJDYXNlKCkuaW5kZXhPZihmaWx0ZXJWYWx1ZSkgPT09IDApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSByZW1vZXZGaWx0ZXJPcHRpb24oZmlsdGVyQ3JpdGVyaWFDb2wpIHtcclxuICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHREaXNwbGF5LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgY29uc3QgcmVzdWx0SW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKGZpbHRlckNyaXRlcmlhQ29sKTtcclxuICAgIGlmIChpbmRleCA+PSAwKSB7XHJcblxyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmFsbENyaXRlcmlhTGlzdC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmICh0aGlzLmFsbENyaXRlcmlhTGlzdFtpXS5maWVsZC50b0xvd2VyQ2FzZSgpID09PSBmaWx0ZXJDcml0ZXJpYUNvbC5maWVsZC50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdFtpXS5oaWRlID0gZmFsc2U7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIHRoaXMucmVzdWx0RGlzcGxheS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLnJlc3VsdC5zcGxpY2UocmVzdWx0SW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5SRU1PVkUpO1xyXG4gICAgfVxyXG4gIH1cclxuICBwcml2YXRlIGNhbGNTdHlsZSgpIHtcclxuICAgIGNvbnN0IGNoaXBFbGVtZW50TGlzdCA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQgYXMgSFRNTEVsZW1lbnQpXHJcbiAgICAgIC5xdWVyeVNlbGVjdG9yQWxsKCcubWF0LWNoaXAnKTtcclxuICAgIGxldCBjYWxjV2lkdGggPSAwO1xyXG4gICAgaWYgKGNoaXBFbGVtZW50TGlzdCkge1xyXG4gICAgICB0aGlzLmNoaXBDb3VudCA9IDA7XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGNoaXBFbGVtZW50TGlzdC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNhbGNXaWR0aCArPSBjaGlwRWxlbWVudExpc3RbaV0uY2xpZW50V2lkdGg7XHJcbiAgICAgICAgaWYgKGNhbGNXaWR0aCA+PSAodGhpcy53aWR0aGNvbnRlbnQgLSA4MCkpIHtcclxuXHJcbiAgICAgICAgICBpZiAoY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aCA9PT0gKGkgKyAxKSAmJiBjYWxjV2lkdGggPCAodGhpcy53aWR0aGNvbnRlbnQgLSA4MCkpIHtcclxuXHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLmNoaXBDb3VudCA9IGNoaXBFbGVtZW50TGlzdC5sZW5ndGggLSBpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGNhbGNXaWR0aCA+PSAodGhpcy53aWR0aGNvbnRlbnQgLSAxODApKSB7XHJcbiAgICAgIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgICAgICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgICBpZiAoY2hpcFdyYXBwZXIpIHtcclxuICAgICAgICB0aGlzLnJlbmRlcmVyLmFkZENsYXNzKGNoaXBXcmFwcGVyLCAnY29udGVudCcpO1xyXG4gICAgICAgIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICc1NHB4JztcclxuICAgICAgICBjaGlwV3JhcHBlci5zdHlsZVsnb3ZlcmZsb3cteSddID0gJ2F1dG8nO1xyXG4gICAgICAgIC8vIHRoaXMucmVuZGVyZXIubGlzdGVuKGNoaXBXcmFwcGVyLCAnY2xpY2snLCAoKSA9PiB7XHJcbiAgICAgICAgLy8gICByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKTtcclxuICAgICAgICAvLyB9KTtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgICAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAgIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpO1xyXG4gICAgfVxyXG5cclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpIHtcclxuICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnJztcclxuICBjaGlwV3JhcHBlci5zdHlsZS5vdmVyZmxvdyA9ICcnO1xyXG4gIGNoaXBXcmFwcGVyLnJlbW92ZUFsbExpc3RlbmVycygpO1xyXG59XHJcbiJdfQ==