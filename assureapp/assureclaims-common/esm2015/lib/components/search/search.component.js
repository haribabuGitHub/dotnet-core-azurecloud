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
                /** @type {?} */
                const valueFilter = this.allCriteriaList.filter((/**
                 * @param {?} option
                 * @return {?}
                 */
                option => option.headerName.toLowerCase()
                    .indexOf(value[0].toLowerCase().trim()) === 0));
                if (valueFilter && valueFilter.length === 1) {
                    /** @type {?} */
                    const resultSet = {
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
        /** @type {?} */
        const index = this.resultDisplay.indexOf(filterCriteriaCol);
        /** @type {?} */
        const resultIndex = this.result.indexOf(filterCriteriaCol);
        if (index >= 0) {
            this.resultDisplay.splice(index, 1);
            this.result.splice(resultIndex, 1);
            this.searchEvent.emit(EAction.REMOVE);
        }
        this.search();
        setTimeout((/**
         * @return {?}
         */
        () => {
            this.calcStyle();
        }), 0);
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
        if (calcWidth >= (this.widthcontent - 80)) {
            /** @type {?} */
            const chipWrapper = (this.el.nativeElement)
                .querySelector('.mat-chip-list-wrapper');
            if (chipWrapper) {
                chipWrapper.style.height = '40px';
                chipWrapper.style.overflow = 'hidden';
                this.renderer.listen(chipWrapper, 'click', (/**
                 * @return {?}
                 */
                () => {
                    removewrapper(chipWrapper);
                }));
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
                template: "<mat-form-field class=\"example-chip-list chipdxc\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\"\r\n    [selectable]=\"selectable\" [removable]=\"removable\"\r\n      (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div>\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <mat-option *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\" [value]=\"filterCriteriaCol\">\r\n      {{filterCriteriaCol.headerName}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBeUIsS0FBSyxFQUFFLE1BQU0sRUFBNEIsWUFBWSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUxSixPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQWdDLGVBQWUsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRy9GLE9BQU8sRUFBRSxHQUFHLEVBQUUsU0FBUyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDaEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDOzs7O0FBQ25FLDZCQU1DOzs7SUFMQyx3QkFBYzs7SUFDZCw2QkFBbUI7O0lBQ25CLDJCQUFpQjs7SUFDakIsdUJBQWM7O0lBQ2Qsd0JBQWU7O0FBUWpCLE1BQU0sT0FBTyxlQUFlOzs7OztJQTBCMUIsWUFBb0IsRUFBYyxFQUFVLFFBQW1CO1FBQzdELG9FQUFvRTtRQUNwRSx3QkFBd0I7UUFDeEIsc0VBQXNFO1FBQ3RFLDJFQUEyRTtRQUp6RCxPQUFFLEdBQUYsRUFBRSxDQUFZO1FBQVUsYUFBUSxHQUFSLFFBQVEsQ0FBVztRQXpCdEQsZUFBVSxHQUFtQixJQUFJLEtBQUssRUFBVyxDQUFDO1FBQ2xELGFBQVEsR0FBRyxHQUFHLENBQUM7UUFDZixpQkFBWSxHQUFHLENBQUMsQ0FBQztRQUVoQixnQkFBVyxHQUEwQixJQUFJLFlBQVksRUFBVyxDQUFDO1FBQ2pFLGNBQVMsR0FBaUMsSUFBSSxZQUFZLEVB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QUcsRUFBRSxDQUFDO0lBQ2hDLFdBQVcsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDO0FBQ25DLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBBZnRlclZpZXdJbml0LCBJbnB1dCwgT3V0cHV0LCBPbkNoYW5nZXMsIFNpbXBsZUNoYW5nZXMsIEV2ZW50RW1pdHRlciwgUmVuZGVyZXIyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IENPTU1BLCBFTlRFUiB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9rZXljb2Rlcyc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50LCBNYXRBdXRvY29tcGxldGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9hdXRvY29tcGxldGUnO1xyXG5pbXBvcnQgeyBNYXRDaGlwSW5wdXRFdmVudCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2NoaXBzJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBtYXAsIHN0YXJ0V2l0aCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5leHBvcnQgaW50ZXJmYWNlIElGaWx0ZXIge1xyXG4gIGZpZWxkOiBzdHJpbmc7XHJcbiAgaGVhZGVyTmFtZTogc3RyaW5nO1xyXG4gIGNoaXBUZXh0OiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxuICB2YWx1ZT86IHN0cmluZztcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXNlYXJjaCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3NlYXJjaC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vc2VhcmNoLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFNlYXJjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzLCBBZnRlclZpZXdJbml0IHtcclxuICBASW5wdXQoKSBmaWx0ZXJMaXN0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIEBJbnB1dCgpIG9wZXJ0YW9yID0gJzonO1xyXG4gIEBJbnB1dCgpIHdpZHRoY29udGVudCA9IDA7XHJcblxyXG4gIEBPdXRwdXQoKSBzZWFyY2hFdmVudDogRXZlbnRFbWl0dGVyPEVBY3Rpb24+ID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG4gIEBPdXRwdXQoKSByZXN1bHRTZXQ6IEV2ZW50RW1pdHRlcjxBcnJheTxJRmlsdGVyPj4gPSBuZXcgRXZlbnRFbWl0dGVyPEFycmF5PElGaWx0ZXI+PigpO1xyXG5cclxuICB2aXNpYmxlID0gdHJ1ZTtcclxuICBzZWxlY3RhYmxlID0gdHJ1ZTtcclxuICByZW1vdmFibGUgPSB0cnVlO1xyXG4gIHNlcGFyYXRvcktleXNDb2RlczogbnVtYmVyW10gPSBbRU5URVIsIENPTU1BXTtcclxuICBzZWFyY2hDdHJsID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgZmlsdGVyZWRDcml0ZXJpYUxpc3Q6IE9ic2VydmFibGU8QXJyYXk8SUZpbHRlcj4+O1xyXG4gIHJlc3VsdERpc3BsYXk6IEFycmF5PElGaWx0ZXI+ID0gW107XHJcbiAgcmVzdWx0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGxpc3RlbmVySGFuZGxlcjogYW55O1xyXG4gIGFsbENyaXRlcmlhTGlzdDogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBjaGlwQ291bnQgPSAwO1xyXG5cclxuICBAVmlld0NoaWxkKCdmaWx0ZXJJbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBmaWx0ZXJJbnB1dDogRWxlbWVudFJlZjxIVE1MSW5wdXRFbGVtZW50PjtcclxuICBAVmlld0NoaWxkKCdmaWVsZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdhdXRvJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdEF1dG9jb21wbGV0ZTogTWF0QXV0b2NvbXBsZXRlO1xyXG4gIEBWaWV3Q2hpbGQoJ2NoaXBMaXN0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGNoaXBsaXN0OiBFbGVtZW50UmVmO1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBlbDogRWxlbWVudFJlZiwgcHJpdmF0ZSByZW5kZXJlcjogUmVuZGVyZXIyKSB7XHJcbiAgICAvLyAvLyB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlcy5waXBlKFxyXG4gICAgLy8gLy8gICBzdGFydFdpdGgobnVsbCksXHJcbiAgICAvLyAvLyAgIG1hcCgoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIgfCBudWxsKSA9PiBmaWx0ZXJDcml0ZXJpYUNvbCA/XHJcbiAgICAvLyAvLyAgICAgdGhpcy5fZmlsdGVyKGZpbHRlckNyaXRlcmlhQ29sKSA6IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LnNsaWNlKCkpKTtcclxuXHJcbiAgICB0aGlzLmZpbHRlcmVkQ3JpdGVyaWFMaXN0ID0gdGhpcy5zZWFyY2hDdHJsLnZhbHVlQ2hhbmdlc1xyXG4gICAgICAucGlwZShcclxuICAgICAgICBzdGFydFdpdGgoJycpLFxyXG4gICAgICAgIG1hcCh2YWx1ZSA9PiAoXHJcbiAgICAgICAgICAodHlwZW9mIHZhbHVlID09PSAnc3RyaW5nJykgfHwgdmFsdWUgPT09IG51bGwpID8gdmFsdWUgOiB2YWx1ZS5oZWFkZXJOYW1lKSxcclxuICAgICAgICBtYXAobmFtZSA9PiBuYW1lID8gdGhpcy5fZmlsdGVyKG5hbWUpIDogdGhpcy5hbGxDcml0ZXJpYUxpc3Quc2xpY2UoKSlcclxuICAgICAgKTtcclxuICB9XHJcblxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgbGV0IGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJy5tYXQtZm9ybS1maWVsZC1pbmZpeCcpO1xyXG4gICAgICBlbC5zdHlsZS53aWR0aCA9ICdhdXRvJztcclxuICAgICAgZWwuc3R5bGVbJ21hcmdpbi1sZWZ0J10gPSAnMiUnO1xyXG4gICAgICBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCdpbnB1dC5tYXQtY2hpcC1pbnB1dCcpO1xyXG4gICAgICAvLy8vIGVsLnN0eWxlLndpZHRoID0gJzgwMHB4JztcclxuICAgICAgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignbWF0LWZvcm0tZmllbGQtZmxleCcpO1xyXG4gICAgICBpZiAoZWwpIHtcclxuICAgICAgICBlbC5zdHlsZVsnYmFja2dyb3VuZC1jb2xvciddID0gJyMyMzYwOGEnO1xyXG4gICAgICAgIGVsLnN0eWxlWydib3JkZXItYm90dG9tJ10gPSAnMnB4IHNvbGlkIHdoaXRlJztcclxuICAgICAgfVxyXG5cclxuICAgIH0pO1xyXG4gIH1cclxuICBuZ09uSW5pdCgpIHtcclxuXHJcblxyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykge1xyXG4gICAgaWYgKGNoYW5nZXMuZmlsdGVyTGlzdCAmJiAoIWNoYW5nZXMuZmlsdGVyTGlzdC5maXJzdENoYW5nZSAmJiAoY2hhbmdlcy5maWx0ZXJMaXN0LnByZXZpb3VzVmFsdWUgIT09IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWUpKSkge1xyXG4gICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdCA9IGNoYW5nZXMuZmlsdGVyTGlzdC5jdXJyZW50VmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZvY3VzID0gKGV2ZW50KSA9PiB7XHJcbiAgICAvLy8vIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5GT0NVUyk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZXZlbnQpID0+IHtcclxuICAgIC8vIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgIC8vICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgIC8vIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgLy8gICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNDBweCc7XHJcbiAgICAvLyAgIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJ2hpZGRlbic7XHJcbiAgICAvLyB9XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5CTFVSKTtcclxuICB9XHJcbiAgb25CbHVyMSA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQkxVUik7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgY29uc3Qgc2VhcmNoQ3JpdGVyaWEgPSB2YWx1ZS5zcGxpdCgnOicpO1xyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID09PSAyKSB7XHJcbiAgICAgICAgY29uc3QgdmFsdWVGaWx0ZXI6IEFycmF5PElGaWx0ZXI+ID0gdGhpcy5hbGxDcml0ZXJpYUxpc3QuZmlsdGVyKG9wdGlvbiA9PiBvcHRpb24uaGVhZGVyTmFtZS50b0xvd2VyQ2FzZSgpXHJcbiAgICAgICAgICAuaW5kZXhPZih2YWx1ZVswXS50b0xvd2VyQ2FzZSgpLnRyaW0oKSkgPT09IDApO1xyXG4gICAgICAgIGlmICh2YWx1ZUZpbHRlciAmJiB2YWx1ZUZpbHRlci5sZW5ndGggPT09IDEpIHtcclxuICAgICAgICAgIGNvbnN0IHJlc3VsdFNldDogSUZpbHRlciA9IHtcclxuICAgICAgICAgICAgZmllbGQ6IHZhbHVlRmlsdGVyWzBdLmZpZWxkLFxyXG4gICAgICAgICAgICBjaGlwVGV4dDogdmFsdWUsXHJcbiAgICAgICAgICAgIGhlYWRlck5hbWU6IHZhbHVlRmlsdGVyWzBdLmhlYWRlck5hbWUsXHJcbiAgICAgICAgICAgIHZhbHVlOiBzZWFyY2hDcml0ZXJpYVsxXS50cmltKCksXHJcbiAgICAgICAgICAgIHR5cGU6IHZhbHVlRmlsdGVyWzBdLnR5cGVcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdC5wdXNoKHJlc3VsdFNldCk7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdERpc3BsYXkucHVzaChyZXN1bHRTZXQpO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQUREKTtcclxuICAgICAgICAgIHRoaXMuc2VhcmNoKCk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGlucHV0KSB7XHJcbiAgICAgIGlucHV0LnZhbHVlID0gJyc7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5zZWFyY2hDdHJsLnNldFZhbHVlKCcnKTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBzZWFyY2goKTogdm9pZCB7XHJcbiAgICB0aGlzLnJlc3VsdFNldC5lbWl0KHRoaXMucmVzdWx0KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZShmaWx0ZXJDcml0ZXJpYUNvbDogSUZpbHRlcik6IHZvaWQge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdERpc3BsYXkuaW5kZXhPZihmaWx0ZXJDcml0ZXJpYUNvbCk7XHJcbiAgICBjb25zdCByZXN1bHRJbmRleCA9IHRoaXMucmVzdWx0LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgaWYgKGluZGV4ID49IDApIHtcclxuICAgICAgdGhpcy5yZXN1bHREaXNwbGF5LnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgIHRoaXMucmVzdWx0LnNwbGljZShyZXN1bHRJbmRleCwgMSk7XHJcbiAgICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLlJFTU9WRSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNlYXJjaCgpO1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHNlbGVjdGVkKGV2ZW50OiBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50KTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMucmVzdWx0RGlzcGxheS5wdXNoKGV2ZW50Lm9wdGlvbi52aWV3VmFsdWUpO1xyXG4gICAgbGV0IHZhbCA9IGV2ZW50Lm9wdGlvbi52aWV3VmFsdWU7XHJcbiAgICB2YWwgPSB2YWwucmVwbGFjZSgnOicsICcnKTtcclxuICAgIHZhbCArPSAnOic7XHJcbiAgICB0aGlzLmZpbHRlcklucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSB2YWw7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5BREQpO1xyXG4gICAgdGhpcy5zZWFyY2hDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gIH1cclxuXHJcbiAgZGlzcGxheUZuKHVzZXI6IElGaWx0ZXIpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHVzZXIgJiYgdXNlci5oZWFkZXJOYW1lID8gdXNlci5oZWFkZXJOYW1lIDogJyc7XHJcbiAgfVxyXG5cclxuXHJcbiAgcHJpdmF0ZSBfZmlsdGVyKG5hbWU6IHN0cmluZyk6IElGaWx0ZXJbXSB7XHJcbiAgICBjb25zdCBmaWx0ZXJWYWx1ZSA9IG5hbWUudG9Mb3dlckNhc2UoKTtcclxuXHJcbiAgICByZXR1cm4gdGhpcy5hbGxDcml0ZXJpYUxpc3QuZmlsdGVyKG9wdGlvbiA9PiBvcHRpb24uaGVhZGVyTmFtZS50b0xvd2VyQ2FzZSgpLmluZGV4T2YoZmlsdGVyVmFsdWUpID09PSAwKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY1N0eWxlKCkge1xyXG4gICAgY29uc3QgY2hpcEVsZW1lbnRMaXN0ID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudCBhcyBIVE1MRWxlbWVudClcclxuICAgICAgLnF1ZXJ5U2VsZWN0b3JBbGwoJy5tYXQtY2hpcCcpO1xyXG4gICAgbGV0IGNhbGNXaWR0aCA9IDA7XHJcbiAgICBpZiAoY2hpcEVsZW1lbnRMaXN0KSB7XHJcbiAgICAgIHRoaXMuY2hpcENvdW50ID0gMDtcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY2FsY1dpZHRoICs9IGNoaXBFbGVtZW50TGlzdFtpXS5jbGllbnRXaWR0aDtcclxuICAgICAgICBpZiAoY2FsY1dpZHRoID49ICh0aGlzLndpZHRoY29udGVudCAtIDgwKSkge1xyXG5cclxuICAgICAgICAgIGlmIChjaGlwRWxlbWVudExpc3QubGVuZ3RoID09PSAoaSArIDEpICYmIGNhbGNXaWR0aCA8ICh0aGlzLndpZHRoY29udGVudCAtIDgwKSkge1xyXG5cclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMuY2hpcENvdW50ID0gY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aCAtIGk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBpZiAoY2FsY1dpZHRoID49ICh0aGlzLndpZHRoY29udGVudCAtIDgwKSkge1xyXG4gICAgICBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAgICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgICAgaWYgKGNoaXBXcmFwcGVyKSB7XHJcbiAgICAgICAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJzQwcHgnO1xyXG4gICAgICAgIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJ2hpZGRlbic7XHJcbiAgICAgICAgdGhpcy5yZW5kZXJlci5saXN0ZW4oY2hpcFdyYXBwZXIsICdjbGljaycsICgpID0+IHtcclxuICAgICAgICAgIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAgICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgICAgcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcik7XHJcbiAgICB9XHJcblxyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcikge1xyXG4gIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICcnO1xyXG4gIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJyc7XHJcbiAgY2hpcFdyYXBwZXIucmVtb3ZlQWxsTGlzdGVuZXJzKCk7XHJcbn1cclxuIl19