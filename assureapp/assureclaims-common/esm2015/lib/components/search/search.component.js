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
        /** @type {?} */
        const index = this.resultDisplay.indexOf(filterCriteriaCol);
        /** @type {?} */
        const resultIndex = this.result.indexOf(filterCriteriaCol);
        if (index >= 0) {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBeUIsS0FBSyxFQUFFLE1BQU0sRUFBNEIsWUFBWSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUxSixPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQWdDLGVBQWUsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRy9GLE9BQU8sRUFBRSxHQUFHLEVBQUUsU0FBUyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDaEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDOzs7O0FBQ25FLDZCQVFDOzs7SUFQQyx3QkFBYzs7SUFDZCw2QkFBbUI7O0lBQ25CLDJCQUFpQjs7SUFDakIsdUJBQWM7O0lBQ2QseUJBQWlCOztJQUNqQix1QkFBYzs7SUFDZCx3QkFBZTs7QUFRakIsTUFBTSxPQUFPLGVBQWU7Ozs7O0lBMEIxQixZQUFvQixFQUFjLEVBQVUsUUFBbUI7UUFDN0Qsb0VBQW9FO1FBQ3BFLHdCQUF3QjtRQUN4QixzRUFBc0U7UUFDdEUsMkVBQTJFO1FBSnpELE9BQUUsR0FBRixFQUFFLENBQVk7UUFBVSxhQUFRLEdBQVIsUUFBUSxDQUFXO1FBekJ0RCxlQUFVLEdBQW1CLElBQUksS0FBSyxFQUFXLENBQUM7UUFDbEQsYUFBUSxHQUFHLEdBQUcsQ0FBQztRQUNmLGlCQUFZLEdBQUcsQ0FBQyxDQUFDO1FBRWhCLGdCQUFXLEdBQTBCLElBQUksWUFBWSxFQUFXLENBQUM7UUFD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TyxFQUFFLEVBQUUsSUFBSSxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOzhCQUN0RCxTQUFTLFNBQUMsTUFBTSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTt1QkFDbkMsU0FBUyxTQUFDLFVBQVUsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7OztJQXRCMUQscUNBQTJEOztJQUMzRCxtQ0FBd0I7O0lBQ3hCLHVDQUEwQjs7SUFFMUIsc0NBQTJFOztJQUMzRSxvQ0FBdUY7O0lBRXZGLGtDQUFlOztJQUNmLHFDQUFrQjs7SUFDbEIsb0NBQWlCOztJQUNqQiw2Q0FBOEM7O0lBQzlDLHFDQUErQjs7SUFDL0IsK0NBQWlEOztJQUNqRCx3Q0FBbUM7O0lBQ25DLGlDQUE4Qzs7SUFDOUMsMENBQXFCOztJQUNyQiwwQ0FBdUQ7O0lBQ3ZELG9DQUFjOztJQUVkLHNDQUF1Rjs7SUFDdkYsZ0NBQTJFOztJQUMzRSwwQ0FBdUU7O0lBQ3ZFLG1DQUFpRjs7SUFpRGpGLGtDQUdDOztJQUVELGlDQVFDOztJQUNELGtDQUVDOzs7OztJQTlEVyw2QkFBc0I7Ozs7O0lBQUUsbUNBQTJCOzs7Ozs7QUFtTWpFLFNBQVMsYUFBYSxDQUFDLFdBQVc7SUFDaEMsV0FBVyxDQUFDLEtBQUssQ0FBQyxNQUFNLEdBQUcsRUFBRSxDQUFDO0lBQzlCLFdBQVcsQ0FBQyxLQUFLLENBQUMsUUFBUSxHQUFHLEVBQUUsQ0FBQztJQUNoQyxXQUFXLENBQUMsa0JBQWtCLEVBQUUsQ0FBQztBQUNuQyxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgQWZ0ZXJWaWV3SW5pdCwgSW5wdXQsIE91dHB1dCwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzLCBFdmVudEVtaXR0ZXIsIFJlbmRlcmVyMiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBDT01NQSwgRU5URVIgfSBmcm9tICdAYW5ndWxhci9jZGsva2V5Y29kZXMnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGggfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IEVBY3Rpb24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuZXhwb3J0IGludGVyZmFjZSBJRmlsdGVyIHtcclxuICBmaWVsZDogc3RyaW5nO1xyXG4gIGhlYWRlck5hbWU6IHN0cmluZztcclxuICBjaGlwVGV4dDogc3RyaW5nO1xyXG4gIGhpZGU6IGJvb2xlYW47XHJcbiAgZmlsdGVyPzogYm9vbGVhbjtcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIHZhbHVlPzogc3RyaW5nO1xyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tc2VhcmNoJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vc2VhcmNoLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9zZWFyY2guY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2VhcmNoQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMsIEFmdGVyVmlld0luaXQge1xyXG4gIEBJbnB1dCgpIGZpbHRlckxpc3Q6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgQElucHV0KCkgb3BlcnRhb3IgPSAnOic7XHJcbiAgQElucHV0KCkgd2lkdGhjb250ZW50ID0gMDtcclxuXHJcbiAgQE91dHB1dCgpIHNlYXJjaEV2ZW50OiBFdmVudEVtaXR0ZXI8RUFjdGlvbj4gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcbiAgQE91dHB1dCgpIHJlc3VsdFNldDogRXZlbnRFbWl0dGVyPEFycmF5PElGaWx0ZXI+PiA9IG5ldyBFdmVudEVtaXR0ZXI8QXJyYXk8SUZpbHRlcj4+KCk7XHJcblxyXG4gIHZpc2libGUgPSB0cnVlO1xyXG4gIHNlbGVjdGFibGUgPSB0cnVlO1xyXG4gIHJlbW92YWJsZSA9IHRydWU7XHJcbiAgc2VwYXJhdG9yS2V5c0NvZGVzOiBudW1iZXJbXSA9IFtFTlRFUiwgQ09NTUFdO1xyXG4gIHNlYXJjaEN0cmwgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBmaWx0ZXJlZENyaXRlcmlhTGlzdDogT2JzZXJ2YWJsZTxBcnJheTxJRmlsdGVyPj47XHJcbiAgcmVzdWx0RGlzcGxheTogQXJyYXk8SUZpbHRlcj4gPSBbXTtcclxuICByZXN1bHQ6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgbGlzdGVuZXJIYW5kbGVyOiBhbnk7XHJcbiAgYWxsQ3JpdGVyaWFMaXN0OiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGNoaXBDb3VudCA9IDA7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ2ZpbHRlcklucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIGZpbHRlcklucHV0OiBFbGVtZW50UmVmPEhUTUxJbnB1dEVsZW1lbnQ+O1xyXG4gIEBWaWV3Q2hpbGQoJ2ZpZWxkJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGZpZWxkOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2F1dG8nLCB7IHN0YXRpYzogZmFsc2UgfSkgbWF0QXV0b2NvbXBsZXRlOiBNYXRBdXRvY29tcGxldGU7XHJcbiAgQFZpZXdDaGlsZCgnY2hpcExpc3QnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgY2hpcGxpc3Q6IEVsZW1lbnRSZWY7XHJcblxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGVsOiBFbGVtZW50UmVmLCBwcml2YXRlIHJlbmRlcmVyOiBSZW5kZXJlcjIpIHtcclxuICAgIC8vIC8vIHRoaXMuZmlsdGVyZWRDcml0ZXJpYUxpc3QgPSB0aGlzLnNlYXJjaEN0cmwudmFsdWVDaGFuZ2VzLnBpcGUoXHJcbiAgICAvLyAvLyAgIHN0YXJ0V2l0aChudWxsKSxcclxuICAgIC8vIC8vICAgbWFwKChmaWx0ZXJDcml0ZXJpYUNvbDogSUZpbHRlciB8IG51bGwpID0+IGZpbHRlckNyaXRlcmlhQ29sID9cclxuICAgIC8vIC8vICAgICB0aGlzLl9maWx0ZXIoZmlsdGVyQ3JpdGVyaWFDb2wpIDogdGhpcy5hbGxDcml0ZXJpYUxpc3Quc2xpY2UoKSkpO1xyXG5cclxuICAgIHRoaXMuZmlsdGVyZWRDcml0ZXJpYUxpc3QgPSB0aGlzLnNlYXJjaEN0cmwudmFsdWVDaGFuZ2VzXHJcbiAgICAgIC5waXBlKFxyXG4gICAgICAgIHN0YXJ0V2l0aCgnJyksXHJcbiAgICAgICAgbWFwKHZhbHVlID0+IChcclxuICAgICAgICAgICh0eXBlb2YgdmFsdWUgPT09ICdzdHJpbmcnKSB8fCB2YWx1ZSA9PT0gbnVsbCkgPyB2YWx1ZSA6IHZhbHVlLmhlYWRlck5hbWUpLFxyXG4gICAgICAgIG1hcChuYW1lID0+IG5hbWUgPyB0aGlzLl9maWx0ZXIobmFtZSkgOiB0aGlzLmFsbENyaXRlcmlhTGlzdC5zbGljZSgpKVxyXG4gICAgICApO1xyXG4gIH1cclxuXHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpOiB2b2lkIHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICBsZXQgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignLm1hdC1mb3JtLWZpZWxkLWluZml4Jyk7XHJcbiAgICAgIGVsLnN0eWxlLndpZHRoID0gJ2F1dG8nO1xyXG4gICAgICBlbC5zdHlsZVsnbWFyZ2luLWxlZnQnXSA9ICcyJSc7XHJcbiAgICAgIGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJ2lucHV0Lm1hdC1jaGlwLWlucHV0Jyk7XHJcbiAgICAgIC8vLy8gZWwuc3R5bGUud2lkdGggPSAnODAwcHgnO1xyXG4gICAgICBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCdtYXQtZm9ybS1maWVsZC1mbGV4Jyk7XHJcbiAgICAgIGlmIChlbCkge1xyXG4gICAgICAgIGVsLnN0eWxlWydiYWNrZ3JvdW5kLWNvbG9yJ10gPSAnIzIzNjA4YSc7XHJcbiAgICAgICAgZWwuc3R5bGVbJ2JvcmRlci1ib3R0b20nXSA9ICcycHggc29saWQgd2hpdGUnO1xyXG4gICAgICB9XHJcblxyXG4gICAgfSk7XHJcbiAgfVxyXG4gIG5nT25Jbml0KCkge1xyXG5cclxuXHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKSB7XHJcbiAgICBpZiAoY2hhbmdlcy5maWx0ZXJMaXN0ICYmICghY2hhbmdlcy5maWx0ZXJMaXN0LmZpcnN0Q2hhbmdlICYmIChjaGFuZ2VzLmZpbHRlckxpc3QucHJldmlvdXNWYWx1ZSAhPT0gY2hhbmdlcy5maWx0ZXJMaXN0LmN1cnJlbnRWYWx1ZSkpKSB7XHJcbiAgICAgIHRoaXMuYWxsQ3JpdGVyaWFMaXN0ID0gY2hhbmdlcy5maWx0ZXJMaXN0LmN1cnJlbnRWYWx1ZTtcclxuICAgICAgY29uc3QgZmlsdGVyZWRBcnJheSA9IHRoaXMuYWxsQ3JpdGVyaWFMaXN0LmZpbHRlcigoZmlsdGVyQ29sKSA9PiB7XHJcbiAgICAgICAgcmV0dXJuIGZpbHRlckNvbC5maWx0ZXIgPT09IHRydWU7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmFsbENyaXRlcmlhTGlzdCA9IGZpbHRlcmVkQXJyYXk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZvY3VzID0gKGV2ZW50KSA9PiB7XHJcbiAgICAvLy8vIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5GT0NVUyk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZXZlbnQpID0+IHtcclxuICAgIC8vIGNvbnN0IGNoaXBXcmFwcGVyID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudClcclxuICAgIC8vICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgIC8vIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgLy8gICBjaGlwV3JhcHBlci5zdHlsZS5oZWlnaHQgPSAnNDBweCc7XHJcbiAgICAvLyAgIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJ2hpZGRlbic7XHJcbiAgICAvLyB9XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5CTFVSKTtcclxuICB9XHJcbiAgb25CbHVyMSA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQkxVUik7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgY29uc3Qgc2VhcmNoQ3JpdGVyaWEgPSB2YWx1ZS5zcGxpdCgnOicpO1xyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID09PSAyKSB7XHJcbiAgICAgICAgaWYgKHZhbHVlLnNwbGl0KCc6JylbMV0gPT09ICcnKSB7XHJcbiAgICAgICAgICByZXR1cm47XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGNvbnN0IHZhbHVlRmlsdGVyOiBBcnJheTxJRmlsdGVyPiA9IHRoaXMuYWxsQ3JpdGVyaWFMaXN0XHJcbiAgICAgICAgICAuZmlsdGVyKChvcHRpb24sIGluZGV4KSA9PiBvcHRpb24uaGVhZGVyTmFtZS50b0xvd2VyQ2FzZSgpXHJcbiAgICAgICAgICAgIC5pbmRleE9mKHNlYXJjaENyaXRlcmlhWzBdLnRvTG93ZXJDYXNlKCkudHJpbSgpKSA9PT0gMCk7XHJcblxyXG4gICAgICAgIGlmICh2YWx1ZUZpbHRlciAmJiB2YWx1ZUZpbHRlci5sZW5ndGggPT09IDEpIHtcclxuICAgICAgICAgIHZhbHVlRmlsdGVyWzBdLmhpZGUgPSB0cnVlO1xyXG4gICAgICAgICAgY29uc3QgcmVzdWx0U2V0OiBJRmlsdGVyID0ge1xyXG4gICAgICAgICAgICBmaWVsZDogdmFsdWVGaWx0ZXJbMF0uZmllbGQsXHJcbiAgICAgICAgICAgIGNoaXBUZXh0OiB2YWx1ZSxcclxuICAgICAgICAgICAgaGVhZGVyTmFtZTogdmFsdWVGaWx0ZXJbMF0uaGVhZGVyTmFtZSxcclxuICAgICAgICAgICAgdmFsdWU6IHNlYXJjaENyaXRlcmlhWzFdLnRyaW0oKSxcclxuICAgICAgICAgICAgdHlwZTogdmFsdWVGaWx0ZXJbMF0udHlwZSxcclxuICAgICAgICAgICAgaGlkZTogZmFsc2VcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdC5wdXNoKHJlc3VsdFNldCk7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdERpc3BsYXkucHVzaChyZXN1bHRTZXQpO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hFdmVudC5lbWl0KEVBY3Rpb24uQUREKTtcclxuICAgICAgICAgIHRoaXMuc2VhcmNoKCk7XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuc2VhcmNoQ3RybC5zZXRWYWx1ZSgnJyk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoKCk6IHZvaWQge1xyXG4gICAgdGhpcy5yZXN1bHRTZXQuZW1pdCh0aGlzLnJlc3VsdCk7XHJcbiAgfVxyXG5cclxuICByZW1vdmUoZmlsdGVyQ3JpdGVyaWFDb2w6IElGaWx0ZXIpOiB2b2lkIHtcclxuICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHREaXNwbGF5LmluZGV4T2YoZmlsdGVyQ3JpdGVyaWFDb2wpO1xyXG4gICAgY29uc3QgcmVzdWx0SW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKGZpbHRlckNyaXRlcmlhQ29sKTtcclxuICAgIGlmIChpbmRleCA+PSAwKSB7XHJcblxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMuYWxsQ3JpdGVyaWFMaXN0Lmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsQ3JpdGVyaWFMaXN0W2ldLmZpZWxkLnRvTG93ZXJDYXNlKCkgPT09IGZpbHRlckNyaXRlcmlhQ29sLmZpZWxkLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgIHRoaXMuYWxsQ3JpdGVyaWFMaXN0W2ldLmhpZGUgPSBmYWxzZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgdGhpcy5yZXN1bHREaXNwbGF5LnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgIHRoaXMucmVzdWx0LnNwbGljZShyZXN1bHRJbmRleCwgMSk7XHJcbiAgICAgIHRoaXMuc2VhcmNoRXZlbnQuZW1pdChFQWN0aW9uLlJFTU9WRSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNlYXJjaCgpO1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHNlbGVjdGVkKGV2ZW50OiBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50KTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMucmVzdWx0RGlzcGxheS5wdXNoKGV2ZW50Lm9wdGlvbi52aWV3VmFsdWUpO1xyXG4gICAgbGV0IHZhbCA9IGV2ZW50Lm9wdGlvbi52aWV3VmFsdWU7XHJcbiAgICB2YWwgPSB2YWwucmVwbGFjZSgnOicsICcnKTtcclxuICAgIHZhbCArPSAnOic7XHJcbiAgICB0aGlzLmZpbHRlcklucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSB2YWw7XHJcbiAgICB0aGlzLnNlYXJjaEV2ZW50LmVtaXQoRUFjdGlvbi5BREQpO1xyXG4gICAgdGhpcy5zZWFyY2hDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gIH1cclxuXHJcbiAgZGlzcGxheUZuKHVzZXI6IElGaWx0ZXIpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHVzZXIgJiYgdXNlci5oZWFkZXJOYW1lID8gdXNlci5oZWFkZXJOYW1lIDogJyc7XHJcbiAgfVxyXG5cclxuXHJcbiAgcHJpdmF0ZSBfZmlsdGVyKG5hbWU6IHN0cmluZyk6IElGaWx0ZXJbXSB7XHJcbiAgICBjb25zdCBmaWx0ZXJWYWx1ZSA9IG5hbWUudG9Mb3dlckNhc2UoKTtcclxuXHJcbiAgICByZXR1cm4gdGhpcy5hbGxDcml0ZXJpYUxpc3QuZmlsdGVyKG9wdGlvbiA9PiBvcHRpb24uaGVhZGVyTmFtZS50b0xvd2VyQ2FzZSgpLmluZGV4T2YoZmlsdGVyVmFsdWUpID09PSAwKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY1N0eWxlKCkge1xyXG4gICAgY29uc3QgY2hpcEVsZW1lbnRMaXN0ID0gKHRoaXMuZWwubmF0aXZlRWxlbWVudCBhcyBIVE1MRWxlbWVudClcclxuICAgICAgLnF1ZXJ5U2VsZWN0b3JBbGwoJy5tYXQtY2hpcCcpO1xyXG4gICAgbGV0IGNhbGNXaWR0aCA9IDA7XHJcbiAgICBpZiAoY2hpcEVsZW1lbnRMaXN0KSB7XHJcbiAgICAgIHRoaXMuY2hpcENvdW50ID0gMDtcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY2FsY1dpZHRoICs9IGNoaXBFbGVtZW50TGlzdFtpXS5jbGllbnRXaWR0aDtcclxuICAgICAgICBpZiAoY2FsY1dpZHRoID49ICh0aGlzLndpZHRoY29udGVudCAtIDgwKSkge1xyXG5cclxuICAgICAgICAgIGlmIChjaGlwRWxlbWVudExpc3QubGVuZ3RoID09PSAoaSArIDEpICYmIGNhbGNXaWR0aCA8ICh0aGlzLndpZHRoY29udGVudCAtIDgwKSkge1xyXG5cclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMuY2hpcENvdW50ID0gY2hpcEVsZW1lbnRMaXN0Lmxlbmd0aCAtIGk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBpZiAoY2FsY1dpZHRoID49ICh0aGlzLndpZHRoY29udGVudCAtIDE4MCkpIHtcclxuICAgICAgY29uc3QgY2hpcFdyYXBwZXIgPSAodGhpcy5lbC5uYXRpdmVFbGVtZW50KVxyXG4gICAgICAgIC5xdWVyeVNlbGVjdG9yKCcubWF0LWNoaXAtbGlzdC13cmFwcGVyJyk7XHJcbiAgICAgIGlmIChjaGlwV3JhcHBlcikge1xyXG4gICAgICAgIHRoaXMucmVuZGVyZXIuYWRkQ2xhc3MoY2hpcFdyYXBwZXIsICdjb250ZW50Jyk7XHJcbiAgICAgICAgY2hpcFdyYXBwZXIuc3R5bGUuaGVpZ2h0ID0gJzU0cHgnO1xyXG4gICAgICAgIGNoaXBXcmFwcGVyLnN0eWxlWydvdmVyZmxvdy15J10gPSAnYXV0byc7XHJcbiAgICAgICAgLy8gdGhpcy5yZW5kZXJlci5saXN0ZW4oY2hpcFdyYXBwZXIsICdjbGljaycsICgpID0+IHtcclxuICAgICAgICAvLyAgIHJlbW92ZXdyYXBwZXIoY2hpcFdyYXBwZXIpO1xyXG4gICAgICAgIC8vIH0pO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBjb25zdCBjaGlwV3JhcHBlciA9ICh0aGlzLmVsLm5hdGl2ZUVsZW1lbnQpXHJcbiAgICAgICAgLnF1ZXJ5U2VsZWN0b3IoJy5tYXQtY2hpcC1saXN0LXdyYXBwZXInKTtcclxuICAgICAgcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcik7XHJcbiAgICB9XHJcblxyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gcmVtb3Zld3JhcHBlcihjaGlwV3JhcHBlcikge1xyXG4gIGNoaXBXcmFwcGVyLnN0eWxlLmhlaWdodCA9ICcnO1xyXG4gIGNoaXBXcmFwcGVyLnN0eWxlLm92ZXJmbG93ID0gJyc7XHJcbiAgY2hpcFdyYXBwZXIucmVtb3ZlQWxsTGlzdGVuZXJzKCk7XHJcbn1cclxuIl19