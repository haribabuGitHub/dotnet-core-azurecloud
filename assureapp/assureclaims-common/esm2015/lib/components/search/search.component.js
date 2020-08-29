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
                selector: 'assureclaims-common-search',
                template: "<mat-form-field class=\"example-chip-list chipdxc\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\" [selectable]=\"selectable\"\r\n      [removable]=\"removable\" (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <!-- <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div> -->\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <ng-container *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\">\r\n      <mat-option *ngIf=\"!filterCriteriaCol.hide\" [value]=\"filterCriteriaCol\">\r\n        {{filterCriteriaCol.headerName}}\r\n      </mat-option>\r\n    </ng-container>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
                styles: [".mat-form-field-infix{display:block;position:relative;-webkit-box-flex:1;flex:auto;min-width:0;width:100%}font{color:#fff}.searchcontainer{width:200px}@media (min-width:576px){.searchcontainer{width:200px}}@media (min-width:768px){.searchcontainer{width:400px}}@media (min-width:992px){.searchcontainer{width:700px}}mat-form-field::ng-deep .mat-form-field-infix{border-top:0!important}.chipfilter{margin-bottom:4%}.chipdxc{top:50%}assureclaims-common-search .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFDaEMsS0FBSyxFQUFFLE1BQU0sRUFBNEIsWUFBWSxFQUFFLFNBQVMsRUFDakUsTUFBTSxlQUFlLENBQUM7QUFFdkIsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUNyRCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFnQyxlQUFlLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUcvRixPQUFPLEVBQUUsR0FBRyxFQUFFLFNBQVMsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2hELE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQzs7OztBQUNuRSw2QkFRQzs7O0lBUEMsd0JBQWM7O0lBQ2QsNkJBQW1COztJQUNuQiwyQkFBaUI7O0lBQ2pCLHVCQUFjOztJQUNkLHlCQUFpQjs7SUFDakIsdUJBQWM7O0lBQ2Qsd0JBQWU7O0FBUWpCLE1BQU0sT0FBTyxlQUFlOzs7OztJQTJCMUIsWUFBb0IsRUFBYyxFQUFVLFFBQW1CO1FBQzdELG9FQUFvRTtRQUNwRSx3QkFBd0I7UUFDeEIsc0VBQXNFO1FBQ3RFLDJFQUEyRTtRQUp6RCxPQUFFLEdBQUYsRUFBRSxDQUFZO1FBQVUsYUFBUSxHQUFSLFFBQVEsQ0FBVztRQTFCdEQsZUFBVSxHQUFtQixJQUFJLEtBQUssRUFBVyxDQUFDO1FBQ2xELGFBQVEsR0FBRyxHQUFHLENBQUM7UUFDZixpQkFBWSxHQUFHLENBQUMsQ0FBQztRQUVoQixnQkFBVyxHQUEwQixJQUFJLFlBQVksRUFBVyxDQUFDO1FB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QUssQ0FBQyxNQUFNLEdBQUcsRUFBRSxDQUFDO0lBQzlCLFdBQVcsQ0FBQyxLQUFLLENBQUMsUUFBUSxHQUFHLEVBQUUsQ0FBQztJQUNoQyxXQUFXLENBQUMsa0JBQWtCLEVBQUUsQ0FBQztBQUNuQyxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBBZnRlclZpZXdJbml0LFxyXG4gIElucHV0LCBPdXRwdXQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcywgRXZlbnRFbWl0dGVyLCBSZW5kZXJlcjJcclxufSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgQ09NTUEsIEVOVEVSIH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2tleWNvZGVzJztcclxuaW1wb3J0IHsgRm9ybUNvbnRyb2wgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQsIE1hdEF1dG9jb21wbGV0ZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2F1dG9jb21wbGV0ZSc7XHJcbmltcG9ydCB7IE1hdENoaXBJbnB1dEV2ZW50IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvY2hpcHMnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgc3RhcnRXaXRoIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZpbHRlciB7XHJcbiAgZmllbGQ6IHN0cmluZztcclxuICBoZWFkZXJOYW1lOiBzdHJpbmc7XHJcbiAgY2hpcFRleHQ6IHN0cmluZztcclxuICBoaWRlOiBib29sZWFuO1xyXG4gIGZpbHRlcj86IGJvb2xlYW47XHJcbiAgdHlwZT86IHN0cmluZztcclxuICB2YWx1ZT86IHN0cmluZztcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXNlYXJjaCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3NlYXJjaC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vc2VhcmNoLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFNlYXJjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzLCBBZnRlclZpZXdJbml0IHtcclxuICBASW5wdXQoKSBmaWx0ZXJMaXN0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIEBJbnB1dCgpIG9wZXJ0YW9yID0gJzonO1xyXG4gIEBJbnB1dCgpIHdpZHRoY29udGVudCA9IDA7XHJcblxyXG4gIEBPdXRwdXQoKSBzZWFyY2hFdmVudDogRXZlbnRFbWl0dGVyPEVBY3Rpb24+ID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG4gIEBPdXRwdXQoKSByZXN1bHRTZXQ6IEV2ZW50RW1pdHRlcjxBcnJheTxJRmlsdGVyPj4gPSBuZXcgRXZlbnRFbWl0dGVyPEFycmF5PElGaWx0ZXI+PigpO1xyXG5cclxuICB2aXNpYmxlID0gdHJ1ZTtcclxuICBzZWxlY3RhYmxlID0gdHJ1ZTtcclxuICByZW1vdmFibGUgPSB0cnVlO1xyXG4gIHNlcGFyYXRvcktleXNDb2RlczogbnVtYmVyW10gPSBbRU5URVIsIENPTU1BXTtcclxuICBzZWFyY2hDdHJsID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgZmlsdGVyZWRDcml0ZXJpYUxpc3Q6IE9ic2VydmFibGU8QXJyYXk8SUZpbHRlcj4+O1xyXG4gIHJlc3VsdERpc3BsYXk6IEFycmF5PElGaWx0ZXI+ID0gW107XHJcbiAgcmVzdWx0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGxpc3RlbmVySGFuZGxlcjogYW55O1xyXG4gIGFsbENyaXRlcmlhTGlzdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBjaGlwQ291bnQgPSAwO1xyXG4gIC8vIHB1YmxpYyByZW1vdmVBbGxGaWx0ZXIgPSB0aGlzLnJlbW92ZUFsbDtcclxuXHJcbiAgQFZpZXdDaGlsZCgnZmlsdGVySW5wdXQnLCB7IHN0YXRpYzogZmFsc2UgfSkgZmlsdGVySW5wdXQ6IEVsZW1lbnRSZWY8SFRNTElucHV0RWxlbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnZmllbGQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnYXV0bycsIHsgc3RhdGljOiBmYWxzZSB9KSBtYXRBdXRvY29tcGxldGU6IE1hdEF1dG9jb21wbGV0ZTtcclxuICBAVmlld0NoaWxkKCdjaGlwTGlzdCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBjaGlwbGlzdDogRWxlbWVudFJlZjtcclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZWw6IEVsZW1lbnRSZWYsIHByaXZhdGUgcmVuZGVyZXI6IFJlbmRlcmVyMikge1xyXG4gICAgLy8gLy8gdGhpcy5maWx0ZXJlZENyaXRlcmlhTGlzdCA9IHRoaXMuc2VhcmNoQ3RybC52YWx1ZUNoYW5nZXMucGlwZShcclxuICAgIC8vIC8vICAgc3RhcnRXaXRoKG51bGwpLFxyXG4gICAgLy8gLy8gICBtYXAoKGZpbHRlckNyaXRlcmlhQ29sOiBJRmlsdGVyIHwgbnVsbCkgPT4gZmlsdGVyQ3JpdGVyaWFDb2wgP1xyXG4gICAgLy8gLy8gICAgIHRoaXMuX2ZpbHRlcihmaWx0ZXJDcml0ZXJpYUNvbCkgOiB0aGlzLmFsbENyaXRlcmlhTGlzdC5zbGljZSgpKSk7XHJcblxyXG4gICAgdGhpcy5maWx0ZXJlZENyaXRlcmlhTGlzdCA9IHRoaXMuc2VhcmNoQ3RybC52YWx1ZUNoYW5nZXNcclxuICAgICAgLnBpcGUoXHJcbiAgICAgICAgc3RhcnRXaXRoKCcnKSxcclxuICAgICAgICBtYXAodmFsdWUgPT4gKFxyXG4gICAgICAgICAgKHR5cGVvZiB2YWx1ZSA9PT0gJ3N0cmluZycpIHx8IHZhbHVlID09PSBudWxsKSA/IHZhbHVlIDogdmFsdWUuaGVhZGVyTmFtZSksXHJcbiAgICAgICAgbWFwKG5hbWUgPT4gbmFtZSA/IHRoaXMuX2ZpbHRlcihuYW1lKSA6IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LnNsaWNlKCkpXHJcbiAgICAgICk7XHJcbiAgfVxyXG5cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIGxldCBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcubWF0LWZvcm0tZmllbGQtaW5maXgnKTtcclxuICAgICAgZWwuc3R5bGUud2lkdGggPSAnYXV0byc7XHJcbiAgICAgIGVsLnN0eWxlWydtYXJnaW4tbGVmdCddID0gJzIlJztcclxuICAgICAgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignaW5wdXQubWF0LWNoaXAtaW5wdXQnKTtcclxuICAgICAgLy8vLyBlbC5zdHlsZS53aWR0aCA9ICc4MDBweCc7XHJcbiAgICAgIGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJ21hdC1mb3JtLWZpZWxkLWZsZXgnKTtcclxuICAgICAgaWYgKGVsKSB7XHJcbiAgICAgICAgZWwuc3R5bGVbJ2JhY2tncm91bmQtY29sb3InXSA9ICcjMjM2MDhhJztcclxuICAgICAgICBlbC5zdHlsZVsnYm9yZGVyLWJvdHRvbSddID0gJzJweCBzb2xpZCB3aGl0ZSc7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9KTtcclxuICB9XHJcbiAgbmdPbkluaXQoKSB7XHJcblxyXG5cclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpIHtcclxuICAgIGlmIChjaGFuZ2VzLmZpbHRlckxpc3QgJiYgKCFjaGFuZ2VzLmZpbHRlckxpc3QuZmlyc3RDaGFuZ2UgJiYgKGNoYW5nZXMuZmlsdGVyTGlzdC5wcmV2aW91c1ZhbHVlICE9PSBjaGFuZ2VzLmZpbHRlckxpc3QuY3VycmVudFZhbHVlKSkpIHtcclxuICAgICAgdGhpcy5hbGxDcml0ZXJpYUxpc3QgPSBjaGFuZ2VzLmZpbHRlckxpc3QuY3VycmVudFZhbHVlO1xyXG4gICAgICBjb25zdCBmaWx0ZXJlZEFycmF5ID0gdGhpcy5hbGxDcml0ZXJpYUxpc3QuZmlsdGVyKChmaWx0ZXJDb2wpID0+IHtcclxuICAgICAgICByZXR1cm4gZmlsdGVyQ29sLmZpbHRlciA9PT0gdHJ1ZTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuYWxsQ3JpdGVyaWFMaXN0ID0gZmlsdGVyZWRBcnJheTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uRm9jdXMgPSAoZXZlbnQpID0+IHtcclxuICAgIC8vLy8gdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkZPQ1VTKTtcclxuICB9XHJcblxyXG4gIG9uQmx1ciA9IChldmVudCkgPT4ge1xyXG4gICAgLy8gY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgLy8gICAucXVlcnlTZWxlY3RvcignLm1hdC1jaGlwLWxpc3Qtd3JhcHBlcicpO1xyXG4gICAgLy8gaWYgKGNoaXBXcmFwcGVyKSB7XHJcbiAgICAvLyAgIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICc0MHB4JztcclxuICAgIC8vICAgY2hpcFdyYXBwZXIuc3R5bGUub3ZlcmZsb3cgPSAnaGlkZGVuJztcclxuICAgIC8vIH1cclxuICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLkJMVVIpO1xyXG4gIH1cclxuICBvbkJsdXIxID0gKGV2ZW50KSA9PiB7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5CTFVSKTtcclxuICB9XHJcblxyXG4gIGFkZChldmVudDogTWF0Q2hpcElucHV0RXZlbnQpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0ID0gZXZlbnQuaW5wdXQ7XHJcbiAgICBjb25zdCB2YWx1ZSA9IGV2ZW50LnZhbHVlO1xyXG5cclxuICAgIGlmICgodmFsdWUgfHwgJycpLnRyaW0oKSkge1xyXG4gICAgICBjb25zdCBzZWFyY2hDcml0ZXJpYSA9IHZhbHVlLnNwbGl0KCc6Jyk7XHJcbiAgICAgIGlmIChzZWFyY2hDcml0ZXJpYS5sZW5ndGggPT09IDIpIHtcclxuICAgICAgICBpZiAodmFsdWUuc3BsaXQoJzonKVsxXSA9PT0gJycpIHtcclxuICAgICAgICAgIHJldHVybjtcclxuICAgICAgICB9XHJcbiAgICAgICAgY29uc3QgdmFsdWVGaWx0ZXI6IEFycmF5PElGaWx0ZXI+ID0gdGhpcy5hbGxDcml0ZXJpYUxpc3RcclxuICAgICAgICAgIC5maWx0ZXIoKG9wdGlvbiwgaW5kZXgpID0+IG9wdGlvbi5oZWFkZXJOYW1lLnRvTG93ZXJDYXNlKClcclxuICAgICAgICAgICAgLmluZGV4T2Yoc2VhcmNoQ3JpdGVyaWFbMF0udG9Mb3dlckNhc2UoKS50cmltKCkpID09PSAwKTtcclxuXHJcbiAgICAgICAgaWYgKHZhbHVlRmlsdGVyICYmIHZhbHVlRmlsdGVyLmxlbmd0aCA9PT0gMSkge1xyXG4gICAgICAgICAgdmFsdWVGaWx0ZXJbMF0uaGlkZSA9IHRydWU7XHJcbiAgICAgICAgICBjb25zdCByZXN1bHRTZXQ6IElGaWx0ZXIgPSB7XHJcbiAgICAgICAgICAgIGZpZWxkOiB2YWx1ZUZpbHRlclswXS5maWVsZCxcclxuICAgICAgICAgICAgY2hpcFRleHQ6IHZhbHVlLFxyXG4gICAgICAgICAgICBoZWFkZXJOYW1lOiB2YWx1ZUZpbHRlclswXS5oZWFkZXJOYW1lLFxyXG4gICAgICAgICAgICB2YWx1ZTogc2VhcmNoQ3JpdGVyaWFbMV0udHJpbSgpLFxyXG4gICAgICAgICAgICB0eXBlOiB2YWx1ZUZpbHRlclswXS50eXBlLFxyXG4gICAgICAgICAgICBoaWRlOiBmYWxzZVxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIHRoaXMucmVzdWx0LnB1c2gocmVzdWx0U2V0KTtcclxuICAgICAgICAgIHRoaXMucmVzdWx0RGlzcGxheS5wdXNoKHJlc3VsdFNldCk7XHJcbiAgICAgICAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5BREQpO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2goKTtcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGlucHV0KSB7XHJcbiAgICAgIGlucHV0LnZhbHVlID0gJyc7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5zZWFyY2hDdHJsLnNldFZhbHVlKCcnKTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBzZWFyY2goKTogdm9pZCB7XHJcbiAgICB0aGlzLnJlc3VsdFNldC5lbWl0KHRoaXMucmVzdWx0KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZShmaWx0ZXJDcml0ZXJpYUNvbDogSUZpbHRlcik6IHZvaWQge1xyXG4gICAgdGhpcy5yZW1vZXZGaWx0ZXJPcHRpb24oZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgdGhpcy5zZWFyY2goKTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICByZW1vdmVBbGwoKSB7XHJcbiAgICBjb25zdCBhbGxmaWx0ZXI6IEFycmF5PElGaWx0ZXI+ID0gWy4uLnRoaXMucmVzdWx0RGlzcGxheV07XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgYWxsZmlsdGVyLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIHRoaXMucmVtb3ZlKGFsbGZpbHRlcltpXSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZWxlY3RlZChldmVudDogTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCk6IHZvaWQge1xyXG4gICAgLy8vLyB0aGlzLnJlc3VsdERpc3BsYXkucHVzaChldmVudC5vcHRpb24udmlld1ZhbHVlKTtcclxuICAgIGxldCB2YWwgPSBldmVudC5vcHRpb24udmlld1ZhbHVlO1xyXG4gICAgdmFsID0gdmFsLnJlcGxhY2UoJzonLCAnJyk7XHJcbiAgICB2YWwgKz0gJzonO1xyXG4gICAgdGhpcy5maWx0ZXJJbnB1dC5uYXRpdmVFbGVtZW50LnZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQUREKTtcclxuICAgIHRoaXMuc2VhcmNoQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbih1c2VyOiBJRmlsdGVyKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB1c2VyICYmIHVzZXIuaGVhZGVyTmFtZSA/IHVzZXIuaGVhZGVyTmFtZSA6ICcnO1xyXG4gIH1cclxuXHJcblxyXG4gIHByaXZhdGUgX2ZpbHRlcihuYW1lOiBzdHJpbmcpOiBJRmlsdGVyW10ge1xyXG4gICAgY29uc3QgZmlsdGVyVmFsdWUgPSBuYW1lLnRvTG93ZXJDYXNlKCk7XHJcblxyXG4gICAgcmV0dXJuIHRoaXMuYWxsQ3JpdGVyaWFMaXN0LmZpbHRlcihvcHRpb24gPT4gb3B0aW9uLmhlYWRlck5hbWUudG9Mb3dlckNhc2UoKS5pbmRleE9mKGZpbHRlclZhbHVlKSA9PT0gMCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHJlbW9ldkZpbHRlck9wdGlvbihmaWx0ZXJDcml0ZXJpYUNvbCkge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdERpc3BsYXkuaW5kZXhPZihmaWx0ZXJDcml0ZXJpYUNvbCk7XHJcbiAgICBjb25zdCByZXN1bHRJbmRleCA9IHRoaXMucmVzdWx0LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgaWYgKGluZGV4ID49IDApIHtcclxuXHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMuYWxsQ3JpdGVyaWFMaXN0Lmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsQ3JpdGVyaWFMaXN0W2ldLmZpZWxkLnRvTG93ZXJDYXNlKCkgPT09IGZpbHRlckNyaXRlcmlhQ29sLmZpZWxkLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgIHRoaXMuYWxsQ3JpdGVyaWFMaXN0W2ldLmhpZGUgPSBmYWxzZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgdGhpcy5yZXN1bHREaXNwbGF5LnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgIHRoaXMucmVzdWx0LnNwbGljZShyZXN1bHRJbmRleCwgMSk7XHJcbiAgICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLlJFTU9WRSk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIHByaXZhdGUgY2FsY1N0eWxlKCkge1xyXG4gICAgY29uc3QgY2hpcEVsZW1lbnRMaXN0ID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudCBhcyBIVE1MRWxlbWVudClcclxuICAgICAgLnF1ZXJ5U2VsZWN0b3JBbGwoJy5tYXQtY2hpcCcpO1xyXG4gICAgbGV0IGNhbGNXaWR0aCA9IDA7XHJcbiAgICBpZiAoY2hpcEVsZW1lbnRMaXN0KSB7XHJcbiAgICAgIHRoaXMuY2hpcENvdW50ID0gMDtcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY2FsY1dpZHRoICs9IGNoaXBFbGVtZW50TGlzdFtpXS5jbGllbnRXaWR0aDtcclxuICAgICAgICBpZiAoY2FsY1dpZHRoID49ICh0aGlzLndpZHRoY29udGVudCAtIDgwKSkge1xyXG5cclxuICAgICAgICAgIGlmIChjaGlwRWxlbWVudExpc3QubGVuZ3RoID09PSAoaSArIDEpICYmIGNhbGNXaWR0aCA8ICh0aGlzLndpZHRoY29udGVudCAtIDgwKSkge1xyXG5cclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMuY2hpcENvdW50ID0gY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aCAtIGk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBpZiAoY2FsY1dpZHRoID49ICh0aGlzLndpZHRoY29udGVudCAtIDE4MCkpIHtcclxuICAgICAgY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgICAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAgIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgICAgIHRoaXMucmVuZGVyZXIuYWRkQ2xhc3MoY2hpcFdyYXBwZXIsICdjb250ZW50Jyk7XHJcbiAgICAgICAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJzU0cHgnO1xyXG4gICAgICAgIGNoaXBXcmFwcGVyLnN0eWxlWydvdmVyZmxvdy15J10gPSAnYXV0byc7XHJcbiAgICAgICAgLy8gdGhpcy5yZW5kZXJlci5saXN0ZW4oY2hpcFdyYXBwZXIsICdjbGljaycsICgpID0+IHtcclxuICAgICAgICAvLyAgIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpO1xyXG4gICAgICAgIC8vIH0pO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAgICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgICAgcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcik7XHJcbiAgICB9XHJcblxyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcikge1xyXG4gIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICcnO1xyXG4gIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJyc7XHJcbiAgY2hpcFdyYXBwZXIucmVtb3ZlQWxsTGlzdGVuZXJzKCk7XHJcbn1cclxuIl19