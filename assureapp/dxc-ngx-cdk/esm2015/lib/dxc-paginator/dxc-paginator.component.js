/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-paginator/dxc-paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { coerceNumberProperty, coerceArray } from '@angular/cdk/coercion';
export class DxcPaginatorComponent {
    constructor() {
        this.firstFunction = new EventEmitter();
        this.nextFunction = new EventEmitter();
        this.prevFunction = new EventEmitter();
        this.lastFunction = new EventEmitter();
        this.buttonMargin = { left: 'xxsmall', right: 'xxsmall' };
        this.firstImgSrc = "../../assets/previousPage.svg";
        this.prevImgSrc = "../../assets/previous.svg";
        this.nextImgSrc = "../../assets/next.svg";
        this.lastImgSrc = "../../assets/nextPage.svg";
        this.showFirst = false;
        this.showLast = false;
        this.showNext = false;
        this.showPrev = false;
        this.defaultInputs = new BehaviorSubject({
            currentPage: 1,
            itemsPerPage: 5,
            totalItems: 1,
            paginationActions: 0,
        });
        this.currentPage = 1;
        this.itemsPerPage = 5;
        this.totalItems = 1;
    }
    /**
     * @return {?}
     */
    get currentPage() { return this._currentPage; }
    /**
     * @param {?} value
     * @return {?}
     */
    set currentPage(value) {
        this._currentPage = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get itemsPerPage() { return this._itemsPerPage; }
    /**
     * @param {?} value
     * @return {?}
     */
    set itemsPerPage(value) {
        this._itemsPerPage = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get totalItems() { return this._totalItems; }
    /**
     * @param {?} value
     * @return {?}
     */
    set totalItems(value) {
        this._totalItems = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get paginationActions() { return this._paginationActions; }
    /**
     * @param {?} value
     * @return {?}
     */
    set paginationActions(value) {
        this._paginationActions = coerceArray(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.calculateInternalValues(this.defaultInputs.getValue());
        this.setButtonVisibility(this.paginationActions);
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.calculateInternalValues(this.defaultInputs.getValue());
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onFirstHandler($event) {
        this.firstFunction.emit(1);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onNextHandler($event) {
        this.nextFunction.emit(+this.currentPage + 1);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onPrevHandler($event) {
        this.prevFunction.emit(+this.currentPage - 1);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onLastHandler($event) {
        this.lastFunction.emit(this.totalPages);
    }
    /**
     * @private
     * @param {?} paginationActions
     * @return {?}
     */
    setButtonVisibility(paginationActions) {
        if (paginationActions) {
            paginationActions.forEach((/**
             * @param {?} item
             * @return {?}
             */
            item => {
                switch (item) {
                    case 'first':
                        this.showFirst = true;
                        break;
                    case 'next':
                        this.showNext = true;
                        break;
                    case 'prev':
                        this.showPrev = true;
                        break;
                    case 'last':
                        this.showLast = true;
                        break;
                }
                ;
            }));
        }
        else {
            this.showFirst = true;
            this.showNext = true;
            this.showPrev = true;
            this.showLast = true;
        }
    }
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    calculateInternalValues(input) {
        this.totalPages = Math.ceil(input.totalItems / input.itemsPerPage);
        this.currentPageInternal = input.currentPage === -1 ? input.totalPages : input.currentPage;
        this.minItemsPerPage = this.currentPageInternal === 1 ? this.currentPageInternal : (this.currentPageInternal - 1) * input.itemsPerPage + 1;
        this.maxItemsPerPage = this.minItemsPerPage - 1 + input.itemsPerPage > input.totalItems ? input.totalItems : this.minItemsPerPage - 1 + input.itemsPerPage;
    }
}
DxcPaginatorComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-paginator',
                template: "<div class=\"paginator-container\">\r\n  <div class=\"labels-container\">\r\n    <span class=\"total-items-container\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <span>\r\n      Page: {{ currentPageInternal }} of {{ totalPages }}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n  </div>\r\n</div>\r\n",
                styles: [".pagination{margin-top:20px;display:flex;flex-direction:row;justify-content:center;align-items:center}.paginator-container{display:flex;height:64px;background-color:#eee}.paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}.total-items-container{margin-right:30px}.labels-container{display:flex;width:100%;justify-content:flex-end;align-items:center;margin:0 40px 0 20px;font-size:14px}"]
            }] }
];
/** @nocollapse */
DxcPaginatorComponent.ctorParameters = () => [];
DxcPaginatorComponent.propDecorators = {
    currentPage: [{ type: Input }],
    itemsPerPage: [{ type: Input }],
    totalItems: [{ type: Input }],
    paginationActions: [{ type: Input }],
    firstFunction: [{ type: Output }],
    nextFunction: [{ type: Output }],
    prevFunction: [{ type: Output }],
    lastFunction: [{ type: Output }]
};
if (false) {
    /**
     * @type {?}
     * @private
     */
    DxcPaginatorComponent.prototype._currentPage;
    /**
     * @type {?}
     * @private
     */
    DxcPaginatorComponent.prototype._itemsPerPage;
    /**
     * @type {?}
     * @private
     */
    DxcPaginatorComponent.prototype._totalItems;
    /**
     * @type {?}
     * @private
     */
    DxcPaginatorComponent.prototype._paginationActions;
    /** @type {?} */
    DxcPaginatorComponent.prototype.firstFunction;
    /** @type {?} */
    DxcPaginatorComponent.prototype.nextFunction;
    /** @type {?} */
    DxcPaginatorComponent.prototype.prevFunction;
    /** @type {?} */
    DxcPaginatorComponent.prototype.lastFunction;
    /** @type {?} */
    DxcPaginatorComponent.prototype.buttonMargin;
    /** @type {?} */
    DxcPaginatorComponent.prototype.firstImgSrc;
    /** @type {?} */
    DxcPaginatorComponent.prototype.prevImgSrc;
    /** @type {?} */
    DxcPaginatorComponent.prototype.nextImgSrc;
    /** @type {?} */
    DxcPaginatorComponent.prototype.lastImgSrc;
    /** @type {?} */
    DxcPaginatorComponent.prototype.totalPages;
    /** @type {?} */
    DxcPaginatorComponent.prototype.currentPageInternal;
    /** @type {?} */
    DxcPaginatorComponent.prototype.minItemsPerPage;
    /** @type {?} */
    DxcPaginatorComponent.prototype.maxItemsPerPage;
    /** @type {?} */
    DxcPaginatorComponent.prototype.showFirst;
    /** @type {?} */
    DxcPaginatorComponent.prototype.showLast;
    /** @type {?} */
    DxcPaginatorComponent.prototype.showNext;
    /** @type {?} */
    DxcPaginatorComponent.prototype.showPrev;
    /** @type {?} */
    DxcPaginatorComponent.prototype.defaultInputs;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXBhZ2luYXRvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtcGFnaW5hdG9yL2R4Yy1wYWdpbmF0b3IuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDOUYsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsb0JBQW9CLEVBQUUsV0FBVyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFPMUUsTUFBTSxPQUFPLHFCQUFxQjtJQTBEaEM7UUE1QlUsa0JBQWEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMzRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDMUQsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUVwRSxpQkFBWSxHQUFHLEVBQUMsSUFBSSxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsU0FBUyxFQUFDLENBQUM7UUFDbkQsZ0JBQVcsR0FBRywrQkFBK0IsQ0FBQztRQUM5QyxlQUFVLEdBQUUsMkJBQTJCLENBQUM7UUFDeEMsZUFBVSxHQUFHLHVCQUF1QixDQUFDO1FBQ3JDLGVBQVUsR0FBRywyQkFBMkIsQ0FBQztRQU96QyxjQUFTLEdBQWEsS0FBSyxDQUFDO1FBQzVCLGFBQVEsR0FBYSxLQUFLLENBQUM7UUFDM0IsYUFBUSxHQUFhLEtBQUssQ0FBQztRQUMzQixhQUFRLEdBQWEsS0FBSyxDQUFDO1FBRTNCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsV0FBVyxFQUFFLENBQUM7WUFDZCxZQUFZLEVBQUUsQ0FBQztZQUNmLFVBQVUsRUFBRSxDQUFDO1lBQ2Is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WSxHQUFHLENBQUMsQ0FBQztRQUMzSSxJQUFJLENBQUMsZUFBZSxHQUFHLElBQUksQ0FBQyxlQUFlLEdBQUcsQ0FBQyxHQUFHLEtBQUssQ0FBQyxZQUFZLEdBQUcsS0FBSyxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLGVBQWUsR0FBRyxDQUFDLEdBQUcsS0FBSyxDQUFDLFlBQVksQ0FBQztJQUM3SixDQUFDOzs7WUE5SEYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxlQUFlO2dCQUN6Qix5d0NBQTZDOzthQUU5Qzs7Ozs7MEJBR0UsS0FBSzsyQkFPTCxLQUFLO3lCQU9MLEtBQUs7Z0NBT0wsS0FBSzs0QkFPTCxNQUFNOzJCQUNOLE1BQU07MkJBQ04sTUFBTTsyQkFDTixNQUFNOzs7Ozs7O0lBMUJQLDZDQUFxQjs7Ozs7SUFPckIsOENBQXNCOzs7OztJQU90Qiw0Q0FBb0I7Ozs7O0lBT3BCLG1EQUEyQjs7SUFFM0IsOENBQXFFOztJQUNyRSw2Q0FBb0U7O0lBQ3BFLDZDQUFvRTs7SUFDcEUsNkNBQW9FOztJQUVwRSw2Q0FBbUQ7O0lBQ25ELDRDQUE4Qzs7SUFDOUMsMkNBQXdDOztJQUN4QywyQ0FBcUM7O0lBQ3JDLDJDQUF5Qzs7SUFFekMsMkNBQW9COztJQUNwQixvREFBNkI7O0lBQzdCLGdEQUF5Qjs7SUFDekIsZ0RBQXlCOztJQUV6QiwwQ0FBNEI7O0lBQzVCLHlDQUEyQjs7SUFDM0IseUNBQTJCOztJQUMzQix5Q0FBMkI7O0lBRTNCLDhDQUtHIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHksIGNvZXJjZUFycmF5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLXBhZ2luYXRvcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy1wYWdpbmF0b3IuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy1wYWdpbmF0b3IuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjUGFnaW5hdG9yQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgY3VycmVudFBhZ2UoKTogbnVtYmVyIHsgcmV0dXJuIHRoaXMuX2N1cnJlbnRQYWdlOyB9XHJcbiAgc2V0IGN1cnJlbnRQYWdlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2N1cnJlbnRQYWdlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9jdXJyZW50UGFnZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgaXRlbXNQZXJQYWdlKCk6IG51bWJlciB7IHJldHVybiB0aGlzLl9pdGVtc1BlclBhZ2U7IH1cclxuICBzZXQgaXRlbXNQZXJQYWdlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2l0ZW1zUGVyUGFnZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfaXRlbXNQZXJQYWdlO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0b3RhbEl0ZW1zKCk6IG51bWJlciB7IHJldHVybiB0aGlzLl90b3RhbEl0ZW1zOyB9XHJcbiAgc2V0IHRvdGFsSXRlbXModmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdG90YWxJdGVtcyA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdG90YWxJdGVtcztcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcGFnaW5hdGlvbkFjdGlvbnMoKTogQXJyYXk8c3RyaW5nPiB7IHJldHVybiB0aGlzLl9wYWdpbmF0aW9uQWN0aW9uczsgfVxyXG4gIHNldCBwYWdpbmF0aW9uQWN0aW9ucyh2YWx1ZTogQXJyYXk8c3RyaW5nPikge1xyXG4gICAgdGhpcy5fcGFnaW5hdGlvbkFjdGlvbnMgPSBjb2VyY2VBcnJheSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3BhZ2luYXRpb25BY3Rpb25zO1xyXG5cclxuICBAT3V0cHV0KCkgZmlyc3RGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgbmV4dEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwcmV2RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGxhc3RGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgYnV0dG9uTWFyZ2luID0ge2xlZnQ6ICd4eHNtYWxsJywgcmlnaHQ6ICd4eHNtYWxsJ307XHJcbiAgZmlyc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9wcmV2aW91c1BhZ2Uuc3ZnXCI7XHJcbiAgcHJldkltZ1NyYyA9XCIuLi8uLi9hc3NldHMvcHJldmlvdXMuc3ZnXCI7XHJcbiAgbmV4dEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL25leHQuc3ZnXCI7XHJcbiAgbGFzdEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL25leHRQYWdlLnN2Z1wiO1xyXG5cclxuICB0b3RhbFBhZ2VzIDogbnVtYmVyO1xyXG4gIGN1cnJlbnRQYWdlSW50ZXJuYWwgOiBudW1iZXI7XHJcbiAgbWluSXRlbXNQZXJQYWdlIDogbnVtYmVyO1xyXG4gIG1heEl0ZW1zUGVyUGFnZSA6IG51bWJlcjtcclxuICBcclxuICBzaG93Rmlyc3QgOiBib29sZWFuID0gZmFsc2U7XHJcbiAgc2hvd0xhc3QgOiBib29sZWFuID0gZmFsc2U7XHJcbiAgc2hvd05leHQgOiBib29sZWFuID0gZmFsc2U7XHJcbiAgc2hvd1ByZXYgOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgY3VycmVudFBhZ2U6IDEsXHJcbiAgICBpdGVtc1BlclBhZ2U6IDUsXHJcbiAgICB0b3RhbEl0ZW1zOiAxLFxyXG4gICAgcGFnaW5hdGlvbkFjdGlvbnM6IDAsXHJcbiAgfSk7XHJcbiAgXHJcbiAgY29uc3RydWN0b3IoKSB7IFxyXG4gICAgdGhpcy5jdXJyZW50UGFnZSA9IDE7XHJcbiAgICB0aGlzLml0ZW1zUGVyUGFnZSA9IDU7XHJcbiAgICB0aGlzLnRvdGFsSXRlbXMgPSAxO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICAgIHRoaXMuc2V0QnV0dG9uVmlzaWJpbGl0eSh0aGlzLnBhZ2luYXRpb25BY3Rpb25zKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uRmlyc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmZpcnN0RnVuY3Rpb24uZW1pdCgxKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbk5leHRIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm5leHRGdW5jdGlvbi5lbWl0KCt0aGlzLmN1cnJlbnRQYWdlICsgMSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25QcmV2SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5wcmV2RnVuY3Rpb24uZW1pdCgrdGhpcy5jdXJyZW50UGFnZSAtIDEpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uTGFzdEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMubGFzdEZ1bmN0aW9uLmVtaXQodGhpcy50b3RhbFBhZ2VzKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0QnV0dG9uVmlzaWJpbGl0eShwYWdpbmF0aW9uQWN0aW9ucyA6IEFycmF5PHN0cmluZz4pIHtcclxuICAgIGlmIChwYWdpbmF0aW9uQWN0aW9ucykge1xyXG4gICAgICBwYWdpbmF0aW9uQWN0aW9ucy5mb3JFYWNoKGl0ZW0gPT4ge1xyXG4gICAgICAgIHN3aXRjaCAoaXRlbSkge1xyXG4gICAgICAgICAgY2FzZSAnZmlyc3QnIDogdGhpcy5zaG93Rmlyc3QgPSB0cnVlO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ25leHQnIDogdGhpcy5zaG93TmV4dCA9IHRydWU7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAncHJldicgOiB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICdsYXN0JyA6IHRoaXMuc2hvd0xhc3QgPSB0cnVlO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9O1xyXG4gICAgICB9KTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TmV4dCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd1ByZXYgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXMoaW5wdXQgOiBhbnkpIHtcclxuICAgIHRoaXMudG90YWxQYWdlcyA9IE1hdGguY2VpbChpbnB1dC50b3RhbEl0ZW1zIC8gaW5wdXQuaXRlbXNQZXJQYWdlKTtcclxuICAgIHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA9IGlucHV0LmN1cnJlbnRQYWdlID09PSAtMSA/IGlucHV0LnRvdGFsUGFnZXMgOiBpbnB1dC5jdXJyZW50UGFnZTtcclxuICAgIHRoaXMubWluSXRlbXNQZXJQYWdlID0gdGhpcy5jdXJyZW50UGFnZUludGVybmFsID09PSAxID8gdGhpcy5jdXJyZW50UGFnZUludGVybmFsIDogKHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCAtIDEpICogaW5wdXQuaXRlbXNQZXJQYWdlICsgMTtcclxuICAgIHRoaXMubWF4SXRlbXNQZXJQYWdlID0gdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlID4gaW5wdXQudG90YWxJdGVtcyA/IGlucHV0LnRvdGFsSXRlbXMgOiB0aGlzLm1pbkl0ZW1zUGVyUGFnZSAtIDEgKyBpbnB1dC5pdGVtc1BlclBhZ2U7XHJcbiAgfVxyXG59Il19