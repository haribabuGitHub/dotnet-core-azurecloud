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
export class SearchComponent {
    /**
     * @param {?} el
     * @param {?} renderer
     */
    constructor(el, renderer) {
        // // this.filteredCriteriaList = this.searchCtrl.valueChanges.pipe(
        // //   startWith(null),
        // //   map((filterCriteriaCol: IFilter | null) => filterCriteriaCol ?
        // //     this._filter(filterCriteriaCol) : this.allCriteriaList.slice()));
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
        (event) => {
            //// this.calcStyle();
            this.searchEvent.emit(EAction.FOCUS);
        });
        this.onBlur = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            // const chipWrapper = (this.el.nativeElement)
            //   .querySelector('.mat-chip-list-wrapper');
            // if (chipWrapper) {
            //   chipWrapper.style.height = '40px';
            //   chipWrapper.style.overflow = 'hidden';
            // }
            this.searchEvent.emit(EAction.BLUR);
        });
        this.onBlur1 = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.searchEvent.emit(EAction.BLUR);
        });
        this.filteredCriteriaList = this.searchCtrl.valueChanges
            .pipe(startWith(''), map((/**
         * @param {?} value
         * @return {?}
         */
        value => ((typeof value === 'string') || value === null) ? value : value.headerName)), map((/**
         * @param {?} name
         * @return {?}
         */
        name => name ? this._filter(name) : this.allCriteriaList.slice())));
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        setTimeout((/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            let el = this.field.nativeElement.querySelector('.mat-form-field-infix');
            el.style.width = 'auto';
            el.style['margin-left'] = '2%';
            el = this.field.nativeElement.querySelector('input.mat-chip-input');
            //// el.style.width = '800px';
            el = this.field.nativeElement.querySelector('mat-form-field-flex');
            if (el) {
                el.style['background-color'] = '#23608a';
                el.style['border-bottom'] = '2px solid white';
            }
        }));
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (changes.filterList && (!changes.filterList.firstChange && (changes.filterList.previousValue !== changes.filterList.currentValue))) {
            this.allCriteriaList = changes.filterList.currentValue;
            /** @type {?} */
            const filteredArray = this.allCriteriaList.filter((/**
             * @param {?} filterCol
             * @return {?}
             */
            (filterCol) => {
                return filterCol.filter === true;
            }));
            this.allCriteriaList = filteredArray;
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    add(event) {
        /** @type {?} */
        const input = event.input;
        /** @type {?} */
        const value = event.value;
        if ((value || '').trim()) {
            /** @type {?} */
            const searchCriteria = value.split(':');
            if (searchCriteria.length === 2) {
                if (value.split(':')[1] === '') {
                    return;
                }
                /** @type {?} */
                const valueFilter = this.allCriteriaList
                    .filter((/**
                 * @param {?} option
                 * @param {?} index
                 * @return {?}
                 */
                (option, index) => option.headerName.toLowerCase()
                    .indexOf(searchCriteria[0].toLowerCase().trim()) === 0));
                if (valueFilter && valueFilter.length === 1) {
                    valueFilter[0].hide = true;
                    /** @type {?} */
                    const resultSet = {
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
        () => {
            this.calcStyle();
        }), 0);
    }
    /**
     * @return {?}
     */
    search() {
        this.resultSet.emit(this.result);
    }
    /**
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    remove(filterCriteriaCol) {
        this.remoevFilterOption(filterCriteriaCol);
        this.search();
        setTimeout((/**
         * @return {?}
         */
        () => {
            this.calcStyle();
        }), 0);
    }
    /**
     * @return {?}
     */
    removeAll() {
        /** @type {?} */
        const allfilter = [...this.resultDisplay];
        // tslint:disable-next-line: prefer-for-of
        for (let i = 0; i < allfilter.length; i++) {
            this.remove(allfilter[i]);
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    selected(event) {
        //// this.resultDisplay.push(event.option.viewValue);
        /** @type {?} */
        let val = event.option.viewValue;
        val = val.replace(':', '');
        val += ':';
        this.filterInput.nativeElement.value = val;
        this.searchEvent.emit(EAction.ADD);
        this.searchCtrl.setValue(null);
    }
    /**
     * @param {?} user
     * @return {?}
     */
    displayFn(user) {
        return user && user.headerName ? user.headerName : '';
    }
    /**
     * @private
     * @param {?} name
     * @return {?}
     */
    _filter(name) {
        /** @type {?} */
        const filterValue = name.toLowerCase();
        return this.allCriteriaList.filter((/**
         * @param {?} option
         * @return {?}
         */
        option => option.headerName.toLowerCase().indexOf(filterValue) === 0));
    }
    /**
     * @private
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    remoevFilterOption(filterCriteriaCol) {
        /** @type {?} */
        const index = this.resultDisplay.indexOf(filterCriteriaCol);
        /** @type {?} */
        const resultIndex = this.result.indexOf(filterCriteriaCol);
        if (index >= 0) {
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.allCriteriaList.length; i++) {
                if (this.allCriteriaList[i].field.toLowerCase() === filterCriteriaCol.field.toLowerCase()) {
                    this.allCriteriaList[i].hide = false;
                    break;
                }
            }
            this.resultDisplay.splice(index, 1);
            this.result.splice(resultIndex, 1);
            this.searchEvent.emit(EAction.REMOVE);
        }
    }
    /**
     * @private
     * @return {?}
     */
    calcStyle() {
        /** @type {?} */
        const chipElementList = ((/** @type {?} */ (this.el.nativeElement)))
            .querySelectorAll('.mat-chip');
        /** @type {?} */
        let calcWidth = 0;
        if (chipElementList) {
            this.chipCount = 0;
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < chipElementList.length; i++) {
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
            const chipWrapper = (this.el.nativeElement)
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
            const chipWrapper = (this.el.nativeElement)
                .querySelector('.mat-chip-list-wrapper');
            removewrapper(chipWrapper);
        }
    }
}
SearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-search',
                template: "<mat-form-field class=\"example-chip-list chipdxc\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\" [selectable]=\"selectable\"\r\n      [removable]=\"removable\" (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <!-- <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div> -->\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <ng-container *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\">\r\n      <mat-option *ngIf=\"!filterCriteriaCol.hide\" [value]=\"filterCriteriaCol\">\r\n        {{filterCriteriaCol.headerName}}\r\n      </mat-option>\r\n    </ng-container>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
                styles: [".mat-form-field-infix{display:block;position:relative;-webkit-box-flex:1;flex:auto;min-width:0;width:100%}font{color:#fff}.searchcontainer{width:200px}@media (min-width:576px){.searchcontainer{width:200px}}@media (min-width:768px){.searchcontainer{width:400px}}@media (min-width:992px){.searchcontainer{width:700px}}mat-form-field::ng-deep .mat-form-field-infix{border-top:0!important}.chipfilter{margin-bottom:4%}.chipdxc{top:50%}"]
            }] }
];
/** @nocollapse */
SearchComponent.ctorParameters = () => [
    { type: ElementRef },
    { type: Renderer2 }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2VhcmNoL3NlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQ2hDLEtBQUssRUFBRSxNQUFNLEVBQTRCLFlBQVksRUFBRSxTQUFTLEVBQ2pFLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDckQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBZ0MsZUFBZSxFQUFFLE1BQU0sZ0NBQWdDLENBQUM7QUFHL0YsT0FBTyxFQUFFLEdBQUcsRUFBRSxTQUFTLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNoRCxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sMENBQTBDLENBQUM7Ozs7QUFDbkUsNkJBUUM7OztJQVBDLHdCQUFjOztJQUNkLDZCQUFtQjs7SUFDbkIsMkJBQWlCOztJQUNqQix1QkFBYzs7SUFDZCx5QkFBaUI7O0lBQ2pCLHVCQUFjOztJQUNkLHdCQUFlOztBQVFqQixNQUFNLE9BQU8sZUFBZTs7Ozs7SUEyQjFCLFlBQW9CLEVBQWMsRUFBVSxRQUFtQjtRQUM3RCxvRUFBb0U7UUFDcEUsd0JBQXdCO1FBQ3hCLHNFQUFzRTtRQUN0RSwyRUFBMkU7UUFKekQsT0FBRSxHQUFGLEVBQUUsQ0FBWTtRQUFVLGFBQVEsR0FBUixRQUFRLENBQVc7UUExQnRELGVBQVUsR0FBbUIsSUFBSSxLQUFLLEVBQVcsQ0FBQztRQUNsRCxhQUFRLEdBQUcsR0FBRyxDQUFDO1FBQ2YsaUJBQVksR0FBRyxDQUFDLENBQUM7UUFFaEIsZ0JBQVcsR0FBMEIsSUFBSSxZQUFZLEVBQVcsQ0FBQztRQUNqRSxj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QUMsTUFBTSxHQUFHLEVBQUUsQ0FBQztJQUM5QixXQUFXLENBQUMsS0FBSyxDQUFDLFFBQVEsR0FBRyxFQUFFLENBQUM7SUFDaEMsV0FBVyxDQUFDLGtCQUFrQixFQUFFLENBQUM7QUFDbkMsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgQWZ0ZXJWaWV3SW5pdCxcclxuICBJbnB1dCwgT3V0cHV0LCBPbkNoYW5nZXMsIFNpbXBsZUNoYW5nZXMsIEV2ZW50RW1pdHRlciwgUmVuZGVyZXIyXHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IENPTU1BLCBFTlRFUiB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9rZXljb2Rlcyc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50LCBNYXRBdXRvY29tcGxldGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9hdXRvY29tcGxldGUnO1xyXG5pbXBvcnQgeyBNYXRDaGlwSW5wdXRFdmVudCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2NoaXBzJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBtYXAsIHN0YXJ0V2l0aCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5leHBvcnQgaW50ZXJmYWNlIElGaWx0ZXIge1xyXG4gIGZpZWxkOiBzdHJpbmc7XHJcbiAgaGVhZGVyTmFtZTogc3RyaW5nO1xyXG4gIGNoaXBUZXh0OiBzdHJpbmc7XHJcbiAgaGlkZTogYm9vbGVhbjtcclxuICBmaWx0ZXI/OiBib29sZWFuO1xyXG4gIHR5cGU/OiBzdHJpbmc7XHJcbiAgdmFsdWU/OiBzdHJpbmc7XHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1zZWFyY2gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9zZWFyY2guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3NlYXJjaC5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTZWFyY2hDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQElucHV0KCkgZmlsdGVyTGlzdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBASW5wdXQoKSBvcGVydGFvciA9ICc6JztcclxuICBASW5wdXQoKSB3aWR0aGNvbnRlbnQgPSAwO1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoRXZlbnQ6IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuICBAT3V0cHV0KCkgcmVzdWx0U2V0OiBFdmVudEVtaXR0ZXI8QXJyYXk8SUZpbHRlcj4+ID0gbmV3IEV2ZW50RW1pdHRlcjxBcnJheTxJRmlsdGVyPj4oKTtcclxuXHJcbiAgdmlzaWJsZSA9IHRydWU7XHJcbiAgc2VsZWN0YWJsZSA9IHRydWU7XHJcbiAgcmVtb3ZhYmxlID0gdHJ1ZTtcclxuICBzZXBhcmF0b3JLZXlzQ29kZXM6IG51bWJlcltdID0gW0VOVEVSLCBDT01NQV07XHJcbiAgc2VhcmNoQ3RybCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIGZpbHRlcmVkQ3JpdGVyaWFMaXN0OiBPYnNlcnZhYmxlPEFycmF5PElGaWx0ZXI+PjtcclxuICByZXN1bHREaXNwbGF5OiBBcnJheTxJRmlsdGVyPiA9IFtdO1xyXG4gIHJlc3VsdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBsaXN0ZW5lckhhbmRsZXI6IGFueTtcclxuICBhbGxDcml0ZXJpYUxpc3Q6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgY2hpcENvdW50ID0gMDtcclxuICAvLyBwdWJsaWMgcmVtb3ZlQWxsRmlsdGVyID0gdGhpcy5yZW1vdmVBbGw7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ2ZpbHRlcklucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIGZpbHRlcklucHV0OiBFbGVtZW50UmVmPEhUTUxJbnB1dEVsZW1lbnQ+O1xyXG4gIEBWaWV3Q2hpbGQoJ2ZpZWxkJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGZpZWxkOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2F1dG8nLCB7IHN0YXRpYzogZmFsc2UgfSkgbWF0QXV0b2NvbXBsZXRlOiBNYXRBdXRvY29tcGxldGU7XHJcbiAgQFZpZXdDaGlsZCgnY2hpcExpc3QnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgY2hpcGxpc3Q6IEVsZW1lbnRSZWY7XHJcblxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGVsOiBFbGVtZW50UmVmLCBwcml2YXRlIHJlbmRlcmVyOiBSZW5kZXJlcjIpIHtcclxuICAgIC8vIC8vIHRoaXMuZmlsdGVyZWRDcml0ZXJpYUxpc3QgPSB0aGlzLnNlYXJjaEN0cmwudmFsdWVDaGFuZ2VzLnBpcGUoXHJcbiAgICAvLyAvLyAgIHN0YXJ0V2l0aChudWxsKSxcclxuICAgIC8vIC8vICAgbWFwKChmaWx0ZXJDcml0ZXJpYUNvbDogSUZpbHRlciB8IG51bGwpID0+IGZpbHRlckNyaXRlcmlhQ29sID9cclxuICAgIC8vIC8vICAgICB0aGlzLl9maWx0ZXIoZmlsdGVyQ3JpdGVyaWFDb2wpIDogdGhpcy5hbGxDcml0ZXJpYUxpc3Quc2xpY2UoKSkpO1xyXG5cclxuICAgIHRoaXMuZmlsdGVyZWRDcml0ZXJpYUxpc3QgPSB0aGlzLnNlYXJjaEN0cmwudmFsdWVDaGFuZ2VzXHJcbiAgICAgIC5waXBlKFxyXG4gICAgICAgIHN0YXJ0V2l0aCgnJyksXHJcbiAgICAgICAgbWFwKHZhbHVlID0+IChcclxuICAgICAgICAgICh0eXBlb2YgdmFsdWUgPT09ICdzdHJpbmcnKSB8fCB2YWx1ZSA9PT0gbnVsbCkgPyB2YWx1ZSA6IHZhbHVlLmhlYWRlck5hbWUpLFxyXG4gICAgICAgIG1hcChuYW1lID0+IG5hbWUgPyB0aGlzLl9maWx0ZXIobmFtZSkgOiB0aGlzLmFsbENyaXRlcmlhTGlzdC5zbGljZSgpKVxyXG4gICAgICApO1xyXG4gIH1cclxuXHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpOiB2b2lkIHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICBsZXQgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignLm1hdC1mb3JtLWZpZWxkLWluZml4Jyk7XHJcbiAgICAgIGVsLnN0eWxlLndpZHRoID0gJ2F1dG8nO1xyXG4gICAgICBlbC5zdHlsZVsnbWFyZ2luLWxlZnQnXSA9ICcyJSc7XHJcbiAgICAgIGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJ2lucHV0Lm1hdC1jaGlwLWlucHV0Jyk7XHJcbiAgICAgIC8vLy8gZWwuc3R5bGUud2lkdGggPSAnODAwcHgnO1xyXG4gICAgICBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCdtYXQtZm9ybS1maWVsZC1mbGV4Jyk7XHJcbiAgICAgIGlmIChlbCkge1xyXG4gICAgICAgIGVsLnN0eWxlWydiYWNrZ3JvdW5kLWNvbG9yJ10gPSAnIzIzNjA4YSc7XHJcbiAgICAgICAgZWwuc3R5bGVbJ2JvcmRlci1ib3R0b20nXSA9ICcycHggc29saWQgd2hpdGUnO1xyXG4gICAgICB9XHJcblxyXG4gICAgfSk7XHJcbiAgfVxyXG4gIG5nT25Jbml0KCkge1xyXG5cclxuXHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKSB7XHJcbiAgICBpZiAoY2hhbmdlcy5maWx0ZXJMaXN0ICYmICghY2hhbmdlcy5maWx0ZXJMaXN0LmZpcnN0Q2hhbmdlICYmIChjaGFuZ2VzLmZpbHRlckxpc3QucHJldmlvdXNWYWx1ZSAhPT0gY2hhbmdlcy5maWx0ZXJMaXN0LmN1cnJlbnRWYWx1ZSkpKSB7XHJcbiAgICAgIHRoaXMuYWxsQ3JpdGVyaWFMaXN0ID0gY2hhbmdlcy5maWx0ZXJMaXN0LmN1cnJlbnRWYWx1ZTtcclxuICAgICAgY29uc3QgZmlsdGVyZWRBcnJheSA9IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LmZpbHRlcigoZmlsdGVyQ29sKSA9PiB7XHJcbiAgICAgICAgcmV0dXJuIGZpbHRlckNvbC5maWx0ZXIgPT09IHRydWU7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdCA9IGZpbHRlcmVkQXJyYXk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZvY3VzID0gKGV2ZW50KSA9PiB7XHJcbiAgICAvLy8vIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5GT0NVUyk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZXZlbnQpID0+IHtcclxuICAgIC8vIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgIC8vICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgIC8vIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgLy8gICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNDBweCc7XHJcbiAgICAvLyAgIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJ2hpZGRlbic7XHJcbiAgICAvLyB9XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5CTFVSKTtcclxuICB9XHJcbiAgb25CbHVyMSA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQkxVUik7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgY29uc3Qgc2VhcmNoQ3JpdGVyaWEgPSB2YWx1ZS5zcGxpdCgnOicpO1xyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID09PSAyKSB7XHJcbiAgICAgICAgaWYgKHZhbHVlLnNwbGl0KCc6JylbMV0gPT09ICcnKSB7XHJcbiAgICAgICAgICByZXR1cm47XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGNvbnN0IHZhbHVlRmlsdGVyOiBBcnJheTxJRmlsdGVyPiA9IHRoaXMuYWxsQ3JpdGVyaWFMaXN0XHJcbiAgICAgICAgICAuZmlsdGVyKChvcHRpb24sIGluZGV4KSA9PiBvcHRpb24uaGVhZGVyTmFtZS50b0xvd2VyQ2FzZSgpXHJcbiAgICAgICAgICAgIC5pbmRleE9mKHNlYXJjaENyaXRlcmlhWzBdLnRvTG93ZXJDYXNlKCkudHJpbSgpKSA9PT0gMCk7XHJcblxyXG4gICAgICAgIGlmICh2YWx1ZUZpbHRlciAmJiB2YWx1ZUZpbHRlci5sZW5ndGggPT09IDEpIHtcclxuICAgICAgICAgIHZhbHVlRmlsdGVyWzBdLmhpZGUgPSB0cnVlO1xyXG4gICAgICAgICAgY29uc3QgcmVzdWx0U2V0OiBJRmlsdGVyID0ge1xyXG4gICAgICAgICAgICBmaWVsZDogdmFsdWVGaWx0ZXJbMF0uZmllbGQsXHJcbiAgICAgICAgICAgIGNoaXBUZXh0OiB2YWx1ZSxcclxuICAgICAgICAgICAgaGVhZGVyTmFtZTogdmFsdWVGaWx0ZXJbMF0uaGVhZGVyTmFtZSxcclxuICAgICAgICAgICAgdmFsdWU6IHNlYXJjaENyaXRlcmlhWzFdLnRyaW0oKSxcclxuICAgICAgICAgICAgdHlwZTogdmFsdWVGaWx0ZXJbMF0udHlwZSxcclxuICAgICAgICAgICAgaGlkZTogZmFsc2VcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdC5wdXNoKHJlc3VsdFNldCk7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdERpc3BsYXkucHVzaChyZXN1bHRTZXQpO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQUREKTtcclxuICAgICAgICAgIHRoaXMuc2VhcmNoKCk7XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuc2VhcmNoQ3RybC5zZXRWYWx1ZSgnJyk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoKCk6IHZvaWQge1xyXG4gICAgdGhpcy5yZXN1bHRTZXQuZW1pdCh0aGlzLnJlc3VsdCk7XHJcbiAgfVxyXG5cclxuICByZW1vdmUoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIpOiB2b2lkIHtcclxuICAgIHRoaXMucmVtb2V2RmlsdGVyT3B0aW9uKGZpbHRlckNyaXRlcmlhQ29sKTtcclxuICAgIHRoaXMuc2VhcmNoKCk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlQWxsKCkge1xyXG4gICAgY29uc3QgYWxsZmlsdGVyOiBBcnJheTxJRmlsdGVyPiA9IFsuLi50aGlzLnJlc3VsdERpc3BsYXldO1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IGFsbGZpbHRlci5sZW5ndGg7IGkrKykge1xyXG4gICAgICB0aGlzLnJlbW92ZShhbGxmaWx0ZXJbaV0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5yZXN1bHREaXNwbGF5LnB1c2goZXZlbnQub3B0aW9uLnZpZXdWYWx1ZSk7XHJcbiAgICBsZXQgdmFsID0gZXZlbnQub3B0aW9uLnZpZXdWYWx1ZTtcclxuICAgIHZhbCA9IHZhbC5yZXBsYWNlKCc6JywgJycpO1xyXG4gICAgdmFsICs9ICc6JztcclxuICAgIHRoaXMuZmlsdGVySW5wdXQubmF0aXZlRWxlbWVudC52YWx1ZSA9IHZhbDtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkFERCk7XHJcbiAgICB0aGlzLnNlYXJjaEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4odXNlcjogSUZpbHRlcik6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdXNlciAmJiB1c2VyLmhlYWRlck5hbWUgPyB1c2VyLmhlYWRlck5hbWUgOiAnJztcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIF9maWx0ZXIobmFtZTogc3RyaW5nKTogSUZpbHRlcltdIHtcclxuICAgIGNvbnN0IGZpbHRlclZhbHVlID0gbmFtZS50b0xvd2VyQ2FzZSgpO1xyXG5cclxuICAgIHJldHVybiB0aGlzLmFsbENyaXRlcmlhTGlzdC5maWx0ZXIob3B0aW9uID0+IG9wdGlvbi5oZWFkZXJOYW1lLnRvTG93ZXJDYXNlKCkuaW5kZXhPZihmaWx0ZXJWYWx1ZSkgPT09IDApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSByZW1vZXZGaWx0ZXJPcHRpb24oZmlsdGVyQ3JpdGVyaWFDb2wpIHtcclxuICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHREaXNwbGF5LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgY29uc3QgcmVzdWx0SW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKGZpbHRlckNyaXRlcmlhQ29sKTtcclxuICAgIGlmIChpbmRleCA+PSAwKSB7XHJcblxyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmFsbENyaXRlcmlhTGlzdC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmICh0aGlzLmFsbENyaXRlcmlhTGlzdFtpXS5maWVsZC50b0xvd2VyQ2FzZSgpID09PSBmaWx0ZXJDcml0ZXJpYUNvbC5maWVsZC50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdFtpXS5oaWRlID0gZmFsc2U7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIHRoaXMucmVzdWx0RGlzcGxheS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLnJlc3VsdC5zcGxpY2UocmVzdWx0SW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5SRU1PVkUpO1xyXG4gICAgfVxyXG4gIH1cclxuICBwcml2YXRlIGNhbGNTdHlsZSgpIHtcclxuICAgIGNvbnN0IGNoaXBFbGVtZW50TGlzdCA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQgYXMgSFRNTEVsZW1lbnQpXHJcbiAgICAgIC5xdWVyeVNlbGVjdG9yQWxsKCcubWF0LWNoaXAnKTtcclxuICAgIGxldCBjYWxjV2lkdGggPSAwO1xyXG4gICAgaWYgKGNoaXBFbGVtZW50TGlzdCkge1xyXG4gICAgICB0aGlzLmNoaXBDb3VudCA9IDA7XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGNoaXBFbGVtZW50TGlzdC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNhbGNXaWR0aCArPSBjaGlwRWxlbWVudExpc3RbaV0uY2xpZW50V2lkdGg7XHJcbiAgICAgICAgaWYgKGNhbGNXaWR0aCA+PSAodGhpcy53aWR0aGNvbnRlbnQgLSA4MCkpIHtcclxuXHJcbiAgICAgICAgICBpZiAoY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aCA9PT0gKGkgKyAxKSAmJiBjYWxjV2lkdGggPCAodGhpcy53aWR0aGNvbnRlbnQgLSA4MCkpIHtcclxuXHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLmNoaXBDb3VudCA9IGNoaXBFbGVtZW50TGlzdC5sZW5ndGggLSBpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGNhbGNXaWR0aCA+PSAodGhpcy53aWR0aGNvbnRlbnQgLSAxODApKSB7XHJcbiAgICAgIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgICAgICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgICBpZiAoY2hpcFdyYXBwZXIpIHtcclxuICAgICAgICB0aGlzLnJlbmRlcmVyLmFkZENsYXNzKGNoaXBXcmFwcGVyLCAnY29udGVudCcpO1xyXG4gICAgICAgIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICc1NHB4JztcclxuICAgICAgICBjaGlwV3JhcHBlci5zdHlsZVsnb3ZlcmZsb3cteSddID0gJ2F1dG8nO1xyXG4gICAgICAgIC8vIHRoaXMucmVuZGVyZXIubGlzdGVuKGNoaXBXcmFwcGVyLCAnY2xpY2snLCAoKSA9PiB7XHJcbiAgICAgICAgLy8gICByZW1vdmV3cmFwcGVyKGNoaXBXcmFwcGVyKTtcclxuICAgICAgICAvLyB9KTtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgICAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAgIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpO1xyXG4gICAgfVxyXG5cclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpIHtcclxuICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnJztcclxuICBjaGlwV3JhcHBlci5zdHlsZS5vdmVyZmxvdyA9ICcnO1xyXG4gIGNoaXBXcmFwcGVyLnJlbW92ZUFsbExpc3RlbmVycygpO1xyXG59XHJcbiJdfQ==