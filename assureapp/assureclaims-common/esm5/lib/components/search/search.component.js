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
                var valueFilter = this.allCriteriaList
                    .filter((/**
                 * @param {?} option
                 * @param {?} index
                 * @return {?}
                 */
                function (option, index) { return option.headerName.toLowerCase()
                    .indexOf(value[0].toLowerCase().trim()) === 0; }));
                if (valueFilter && valueFilter.length === 1) {
                    valueFilter[0].hide = true;
                    /** @type {?} */
                    var resultSet = {
                        field: valueFilter[0].field,
                        chipText: value,
                        headerName: valueFilter[0].headerName,
                        value: searchCriteria[1].trim(),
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
                    template: "<mat-form-field class=\"example-chip-list chipdxc\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\" [selectable]=\"selectable\"\r\n      [removable]=\"removable\" (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div>\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <ng-container *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\">\r\n      <mat-option *ngIf=\"!filterCriteriaCol.hide\" [value]=\"filterCriteriaCol\">\r\n        {{filterCriteriaCol.headerName}}\r\n      </mat-option>\r\n    </ng-container>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBeUIsS0FBSyxFQUFFLE1BQU0sRUFBNEIsWUFBWSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUxSixPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQWdDLGVBQWUsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRy9GLE9BQU8sRUFBRSxHQUFHLEVBQUUsU0FBUyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDaEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDOzs7O0FBQ25FLDZCQU9DOzs7SUFOQyx3QkFBYzs7SUFDZCw2QkFBbUI7O0lBQ25CLDJCQUFpQjs7SUFDakIsdUJBQWM7O0lBQ2QsdUJBQWM7O0lBQ2Qsd0JBQWU7O0FBR2pCO0lBK0JFLHlCQUFvQixFQUFjLEVBQVUsUUFBbUI7UUFDN0Qsb0VBQW9FO1FBQ3BFLHdCQUF3QjtRQUN4QixzRUFBc0U7UUFDdEUsMkVBQTJFO1FBSjdFLGlCQWFDO1FBYm1CLE9BQUUsR0FBRixFQUFFLENBQVk7UUFBVSxhQUFRLEdBQVIsUUFBUSxDQUFXO1FBekJ0RCxlQUFVLEdBQW1CLElBQUksS0FBSyxFQUFXLENBQUM7UUFDbEQsYUFBUSxHQUFHLEdBQUcsQ0FBQztRQUNmLGlCQUFZLEdBQUcsQ0FBQyxDQUFDO1FBRWhCLGdCQUFXLEdBQTBCLElBQUksWUFBWSxFQUFXLENBQUM7UUFDakUsY0FBUyxHQUFpQyxJQUFJLFlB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QUFNLEVBQUUsS0FBSyxFQUFFOztJQTRMNUQsc0JBQUM7Q0FBQSxBQXhORCxJQXdOQztTQW5OWSxlQUFlOzs7SUFDMUIscUNBQTJEOztJQUMzRCxtQ0FBd0I7O0lBQ3hCLHVDQUEwQjs7SUFFMUIsc0NBQTJFOztJQUMzRSxvQ0FBdUY7O0lBRXZGLGtDQUFlOztJQUNmLHFDQUFrQjs7SUFDbEIsb0NBQWlCOztJQUNqQiw2Q0FBOEM7O0lBQzlDLHFDQUErQjs7SUFDL0IsK0NBQWlEOztJQUNqRCx3Q0FBbUM7O0lBQ25DLGlDQUE4Qzs7SUFDOUMsMENBQXFCOztJQUNyQiwwQ0FBdUQ7O0lBQ3ZELG9DQUFjOztJQUVkLHNDQUF1Rjs7SUFDdkYsZ0NBQTJFOztJQUMzRSwwQ0FBdUU7O0lBQ3ZFLG1DQUFpRjs7SUE2Q2pGLGtDQUdDOztJQUVELGlDQVFDOztJQUNELGtDQUVDOzs7OztJQTFEVyw2QkFBc0I7Ozs7O0lBQUUsbUNBQTJCOzs7Ozs7QUEyTGpFLFNBQVMsYUFBYSxDQUFDLFdBQVc7SUFDaEMsV0FBVyxDQUFDLEtBQUssQ0FBQyxNQUFNLEdBQUcsRUFBRSxDQUFDO0lBQzlCLFdBQVcsQ0FBQyxLQUFLLENBQUMsUUFBUSxHQUFHLEVBQUUsQ0FBQztJQUNoQyxXQUFXLENBQUMsa0JBQWtCLEVBQUUsQ0FBQztBQUNuQyxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgQWZ0ZXJWaWV3SW5pdCwgSW5wdXQsIE91dHB1dCwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzLCBFdmVudEVtaXR0ZXIsIFJlbmRlcmVyMiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBDT01NQSwgRU5URVIgfSBmcm9tICdAYW5ndWxhci9jZGsva2V5Y29kZXMnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGggfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IEVBY3Rpb24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuZXhwb3J0IGludGVyZmFjZSBJRmlsdGVyIHtcclxuICBmaWVsZDogc3RyaW5nO1xyXG4gIGhlYWRlck5hbWU6IHN0cmluZztcclxuICBjaGlwVGV4dDogc3RyaW5nO1xyXG4gIGhpZGU6IGJvb2xlYW47XHJcbiAgdHlwZT86IHN0cmluZztcclxuICB2YWx1ZT86IHN0cmluZztcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXNlYXJjaCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3NlYXJjaC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vc2VhcmNoLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFNlYXJjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzLCBBZnRlclZpZXdJbml0IHtcclxuICBASW5wdXQoKSBmaWx0ZXJMaXN0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIEBJbnB1dCgpIG9wZXJ0YW9yID0gJzonO1xyXG4gIEBJbnB1dCgpIHdpZHRoY29udGVudCA9IDA7XHJcblxyXG4gIEBPdXRwdXQoKSBzZWFyY2hFdmVudDogRXZlbnRFbWl0dGVyPEVBY3Rpb24+ID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG4gIEBPdXRwdXQoKSByZXN1bHRTZXQ6IEV2ZW50RW1pdHRlcjxBcnJheTxJRmlsdGVyPj4gPSBuZXcgRXZlbnRFbWl0dGVyPEFycmF5PElGaWx0ZXI+PigpO1xyXG5cclxuICB2aXNpYmxlID0gdHJ1ZTtcclxuICBzZWxlY3RhYmxlID0gdHJ1ZTtcclxuICByZW1vdmFibGUgPSB0cnVlO1xyXG4gIHNlcGFyYXRvcktleXNDb2RlczogbnVtYmVyW10gPSBbRU5URVIsIENPTU1BXTtcclxuICBzZWFyY2hDdHJsID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgZmlsdGVyZWRDcml0ZXJpYUxpc3Q6IE9ic2VydmFibGU8QXJyYXk8SUZpbHRlcj4+O1xyXG4gIHJlc3VsdERpc3BsYXk6IEFycmF5PElGaWx0ZXI+ID0gW107XHJcbiAgcmVzdWx0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGxpc3RlbmVySGFuZGxlcjogYW55O1xyXG4gIGFsbENyaXRlcmlhTGlzdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBjaGlwQ291bnQgPSAwO1xyXG5cclxuICBAVmlld0NoaWxkKCdmaWx0ZXJJbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBmaWx0ZXJJbnB1dDogRWxlbWVudFJlZjxIVE1MSW5wdXRFbGVtZW50PjtcclxuICBAVmlld0NoaWxkKCdmaWVsZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdhdXRvJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdEF1dG9jb21wbGV0ZTogTWF0QXV0b2NvbXBsZXRlO1xyXG4gIEBWaWV3Q2hpbGQoJ2NoaXBMaXN0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGNoaXBsaXN0OiBFbGVtZW50UmVmO1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBlbDogRWxlbWVudFJlZiwgcHJpdmF0ZSByZW5kZXJlcjogUmVuZGVyZXIyKSB7XHJcbiAgICAvLyAvLyB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlcy5waXBlKFxyXG4gICAgLy8gLy8gICBzdGFydFdpdGgobnVsbCksXHJcbiAgICAvLyAvLyAgIG1hcCgoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIgfCBudWxsKSA9PiBmaWx0ZXJDcml0ZXJpYUNvbCA/XHJcbiAgICAvLyAvLyAgICAgdGhpcy5fZmlsdGVyKGZpbHRlckNyaXRlcmlhQ29sKSA6IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LnNsaWNlKCkpKTtcclxuXHJcbiAgICB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlc1xyXG4gICAgICAucGlwZShcclxuICAgICAgICBzdGFydFdpdGgoJycpLFxyXG4gICAgICAgIG1hcCh2YWx1ZSA9PiAoXHJcbiAgICAgICAgICAodHlwZW9mIHZhbHVlID09PSAnc3RyaW5nJykgfHwgdmFsdWUgPT09IG51bGwpID8gdmFsdWUgOiB2YWx1ZS5oZWFkZXJOYW1lKSxcclxuICAgICAgICBtYXAobmFtZSA9PiBuYW1lID8gdGhpcy5fZmlsdGVyKG5hbWUpIDogdGhpcy5hbGxDcml0ZXJpYUxpc3Quc2xpY2UoKSlcclxuICAgICAgKTtcclxuICB9XHJcblxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgbGV0IGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJy5tYXQtZm9ybS1maWVsZC1pbmZpeCcpO1xyXG4gICAgICBlbC5zdHlsZS53aWR0aCA9ICdhdXRvJztcclxuICAgICAgZWwuc3R5bGVbJ21hcmdpbi1sZWZ0J10gPSAnMiUnO1xyXG4gICAgICBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCdpbnB1dC5tYXQtY2hpcC1pbnB1dCcpO1xyXG4gICAgICAvLy8vIGVsLnN0eWxlLndpZHRoID0gJzgwMHB4JztcclxuICAgICAgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignbWF0LWZvcm0tZmllbGQtZmxleCcpO1xyXG4gICAgICBpZiAoZWwpIHtcclxuICAgICAgICBlbC5zdHlsZVsnYmFja2dyb3VuZC1jb2xvciddID0gJyMyMzYwOGEnO1xyXG4gICAgICAgIGVsLnN0eWxlWydib3JkZXItYm90dG9tJ10gPSAnMnB4IHNvbGlkIHdoaXRlJztcclxuICAgICAgfVxyXG5cclxuICAgIH0pO1xyXG4gIH1cclxuICBuZ09uSW5pdCgpIHtcclxuXHJcblxyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykge1xyXG4gICAgaWYgKGNoYW5nZXMuZmlsdGVyTGlzdCAmJiAoIWNoYW5nZXMuZmlsdGVyTGlzdC5maXJzdENoYW5nZSAmJiAoY2hhbmdlcy5maWx0ZXJMaXN0LnByZXZpb3VzVmFsdWUgIT09IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWUpKSkge1xyXG4gICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdCA9IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZvY3VzID0gKGV2ZW50KSA9PiB7XHJcbiAgICAvLy8vIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5GT0NVUyk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZXZlbnQpID0+IHtcclxuICAgIC8vIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgIC8vICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgIC8vIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgLy8gICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNDBweCc7XHJcbiAgICAvLyAgIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJ2hpZGRlbic7XHJcbiAgICAvLyB9XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5CTFVSKTtcclxuICB9XHJcbiAgb25CbHVyMSA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQkxVUik7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgY29uc3Qgc2VhcmNoQ3JpdGVyaWEgPSB2YWx1ZS5zcGxpdCgnOicpO1xyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID09PSAyKSB7XHJcbiAgICAgICAgY29uc3QgdmFsdWVGaWx0ZXI6IEFycmF5PElGaWx0ZXI+ID0gdGhpcy5hbGxDcml0ZXJpYUxpc3RcclxuICAgICAgICAgIC5maWx0ZXIoKG9wdGlvbiwgaW5kZXgpID0+IG9wdGlvbi5oZWFkZXJOYW1lLnRvTG93ZXJDYXNlKClcclxuICAgICAgICAgICAgLmluZGV4T2YodmFsdWVbMF0udG9Mb3dlckNhc2UoKS50cmltKCkpID09PSAwKTtcclxuXHJcbiAgICAgICAgaWYgKHZhbHVlRmlsdGVyICYmIHZhbHVlRmlsdGVyLmxlbmd0aCA9PT0gMSkge1xyXG4gICAgICAgICAgdmFsdWVGaWx0ZXJbMF0uaGlkZSA9IHRydWU7XHJcbiAgICAgICAgICBjb25zdCByZXN1bHRTZXQ6IElGaWx0ZXIgPSB7XHJcbiAgICAgICAgICAgIGZpZWxkOiB2YWx1ZUZpbHRlclswXS5maWVsZCxcclxuICAgICAgICAgICAgY2hpcFRleHQ6IHZhbHVlLFxyXG4gICAgICAgICAgICBoZWFkZXJOYW1lOiB2YWx1ZUZpbHRlclswXS5oZWFkZXJOYW1lLFxyXG4gICAgICAgICAgICB2YWx1ZTogc2VhcmNoQ3JpdGVyaWFbMV0udHJpbSgpLFxyXG4gICAgICAgICAgICB0eXBlOiB2YWx1ZUZpbHRlclswXS50eXBlLFxyXG4gICAgICAgICAgICBoaWRlOiBmYWxzZVxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIHRoaXMucmVzdWx0LnB1c2gocmVzdWx0U2V0KTtcclxuICAgICAgICAgIHRoaXMucmVzdWx0RGlzcGxheS5wdXNoKHJlc3VsdFNldCk7XHJcbiAgICAgICAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5BREQpO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2goKTtcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGlucHV0KSB7XHJcbiAgICAgIGlucHV0LnZhbHVlID0gJyc7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5zZWFyY2hDdHJsLnNldFZhbHVlKCcnKTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBzZWFyY2goKTogdm9pZCB7XHJcbiAgICB0aGlzLnJlc3VsdFNldC5lbWl0KHRoaXMucmVzdWx0KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZShmaWx0ZXJDcml0ZXJpYUNvbDogSUZpbHRlcik6IHZvaWQge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdERpc3BsYXkuaW5kZXhPZihmaWx0ZXJDcml0ZXJpYUNvbCk7XHJcbiAgICBjb25zdCByZXN1bHRJbmRleCA9IHRoaXMucmVzdWx0LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgaWYgKGluZGV4ID49IDApIHtcclxuXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5hbGxDcml0ZXJpYUxpc3QubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5hbGxDcml0ZXJpYUxpc3RbaV0uZmllbGQudG9Mb3dlckNhc2UoKSA9PT0gZmlsdGVyQ3JpdGVyaWFDb2wuZmllbGQudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgdGhpcy5hbGxDcml0ZXJpYUxpc3RbaV0uaGlkZSA9IGZhbHNlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLnJlc3VsdERpc3BsYXkuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKHJlc3VsdEluZGV4LCAxKTtcclxuICAgICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uUkVNT1ZFKTtcclxuICAgIH1cclxuICAgIHRoaXMuc2VhcmNoKCk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5yZXN1bHREaXNwbGF5LnB1c2goZXZlbnQub3B0aW9uLnZpZXdWYWx1ZSk7XHJcbiAgICBsZXQgdmFsID0gZXZlbnQub3B0aW9uLnZpZXdWYWx1ZTtcclxuICAgIHZhbCA9IHZhbC5yZXBsYWNlKCc6JywgJycpO1xyXG4gICAgdmFsICs9ICc6JztcclxuICAgIHRoaXMuZmlsdGVySW5wdXQubmF0aXZlRWxlbWVudC52YWx1ZSA9IHZhbDtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkFERCk7XHJcbiAgICB0aGlzLnNlYXJjaEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4odXNlcjogSUZpbHRlcik6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdXNlciAmJiB1c2VyLmhlYWRlck5hbWUgPyB1c2VyLmhlYWRlck5hbWUgOiAnJztcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIF9maWx0ZXIobmFtZTogc3RyaW5nKTogSUZpbHRlcltdIHtcclxuICAgIGNvbnN0IGZpbHRlclZhbHVlID0gbmFtZS50b0xvd2VyQ2FzZSgpO1xyXG5cclxuICAgIHJldHVybiB0aGlzLmFsbENyaXRlcmlhTGlzdC5maWx0ZXIob3B0aW9uID0+IG9wdGlvbi5oZWFkZXJOYW1lLnRvTG93ZXJDYXNlKCkuaW5kZXhPZihmaWx0ZXJWYWx1ZSkgPT09IDApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjYWxjU3R5bGUoKSB7XHJcbiAgICBjb25zdCBjaGlwRWxlbWVudExpc3QgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50IGFzIEhUTUxFbGVtZW50KVxyXG4gICAgICAucXVlcnlTZWxlY3RvckFsbCgnLm1hdC1jaGlwJyk7XHJcbiAgICBsZXQgY2FsY1dpZHRoID0gMDtcclxuICAgIGlmIChjaGlwRWxlbWVudExpc3QpIHtcclxuICAgICAgdGhpcy5jaGlwQ291bnQgPSAwO1xyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBjaGlwRWxlbWVudExpc3QubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjYWxjV2lkdGggKz0gY2hpcEVsZW1lbnRMaXN0W2ldLmNsaWVudFdpZHRoO1xyXG4gICAgICAgIGlmIChjYWxjV2lkdGggPj0gKHRoaXMud2lkdGhjb250ZW50IC0gODApKSB7XHJcblxyXG4gICAgICAgICAgaWYgKGNoaXBFbGVtZW50TGlzdC5sZW5ndGggPT09IChpICsgMSkgJiYgY2FsY1dpZHRoIDwgKHRoaXMud2lkdGhjb250ZW50IC0gODApKSB7XHJcblxyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgdGhpcy5jaGlwQ291bnQgPSBjaGlwRWxlbWVudExpc3QubGVuZ3RoIC0gaTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmIChjYWxjV2lkdGggPj0gKHRoaXMud2lkdGhjb250ZW50IC0gODApKSB7XHJcbiAgICAgIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgICAgICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgICBpZiAoY2hpcFdyYXBwZXIpIHtcclxuICAgICAgICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNDBweCc7XHJcbiAgICAgICAgY2hpcFdyYXBwZXIuc3R5bGUub3ZlcmZsb3cgPSAnaGlkZGVuJztcclxuICAgICAgICB0aGlzLnJlbmRlcmVyLmxpc3RlbihjaGlwV3JhcHBlciwgJ2NsaWNrJywgKCkgPT4ge1xyXG4gICAgICAgICAgcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcik7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgICAgICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgICByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKTtcclxuICAgIH1cclxuXHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKSB7XHJcbiAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJyc7XHJcbiAgY2hpcFdyYXBwZXIuc3R5bGUub3ZlcmZsb3cgPSAnJztcclxuICBjaGlwV3JhcHBlci5yZW1vdmVBbGxMaXN0ZW5lcnMoKTtcclxufVxyXG4iXX0=