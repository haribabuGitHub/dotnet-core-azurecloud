/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-paginator/dxc-paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { coerceNumberProperty, coerceArray } from '@angular/cdk/coercion';
var DxcPaginatorComponent = /** @class */ (function () {
    function DxcPaginatorComponent() {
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
    Object.defineProperty(DxcPaginatorComponent.prototype, "currentPage", {
        get: /**
         * @return {?}
         */
        function () { return this._currentPage; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._currentPage = coerceNumberProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcPaginatorComponent.prototype, "itemsPerPage", {
        get: /**
         * @return {?}
         */
        function () { return this._itemsPerPage; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._itemsPerPage = coerceNumberProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcPaginatorComponent.prototype, "totalItems", {
        get: /**
         * @return {?}
         */
        function () { return this._totalItems; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._totalItems = coerceNumberProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcPaginatorComponent.prototype, "paginationActions", {
        get: /**
         * @return {?}
         */
        function () { return this._paginationActions; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._paginationActions = coerceArray(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    DxcPaginatorComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.calculateInternalValues(this.defaultInputs.getValue());
        this.setButtonVisibility(this.paginationActions);
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcPaginatorComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        /** @type {?} */
        var inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        function (result, item) {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(tslib_1.__assign({}, this.defaultInputs.getValue(), inputs));
        this.calculateInternalValues(this.defaultInputs.getValue());
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcPaginatorComponent.prototype.onFirstHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.firstFunction.emit(1);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcPaginatorComponent.prototype.onNextHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.nextFunction.emit(+this.currentPage + 1);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcPaginatorComponent.prototype.onPrevHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.prevFunction.emit(+this.currentPage - 1);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcPaginatorComponent.prototype.onLastHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.lastFunction.emit(this.totalPages);
    };
    /**
     * @private
     * @param {?} paginationActions
     * @return {?}
     */
    DxcPaginatorComponent.prototype.setButtonVisibility = /**
     * @private
     * @param {?} paginationActions
     * @return {?}
     */
    function (paginationActions) {
        var _this = this;
        if (paginationActions) {
            paginationActions.forEach((/**
             * @param {?} item
             * @return {?}
             */
            function (item) {
                switch (item) {
                    case 'first':
                        _this.showFirst = true;
                        break;
                    case 'next':
                        _this.showNext = true;
                        break;
                    case 'prev':
                        _this.showPrev = true;
                        break;
                    case 'last':
                        _this.showLast = true;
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
    };
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    DxcPaginatorComponent.prototype.calculateInternalValues = /**
     * @private
     * @param {?} input
     * @return {?}
     */
    function (input) {
        this.totalPages = Math.ceil(input.totalItems / input.itemsPerPage);
        this.currentPageInternal = input.currentPage === -1 ? input.totalPages : input.currentPage;
        this.minItemsPerPage = this.currentPageInternal === 1 ? this.currentPageInternal : (this.currentPageInternal - 1) * input.itemsPerPage + 1;
        this.maxItemsPerPage = this.minItemsPerPage - 1 + input.itemsPerPage > input.totalItems ? input.totalItems : this.minItemsPerPage - 1 + input.itemsPerPage;
    };
    DxcPaginatorComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-paginator',
                    template: "<div class=\"paginator-container\">\r\n  <div class=\"labels-container\">\r\n    <span class=\"total-items-container\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <span>\r\n      Page: {{ currentPageInternal }} of {{ totalPages }}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n  </div>\r\n</div>\r\n",
                    styles: [".pagination{margin-top:20px;display:flex;flex-direction:row;justify-content:center;align-items:center}.paginator-container{display:flex;height:64px;background-color:#eee}.paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}.total-items-container{margin-right:30px}.labels-container{display:flex;width:100%;justify-content:flex-end;align-items:center;margin:0 40px 0 20px;font-size:14px}"]
                }] }
    ];
    /** @nocollapse */
    DxcPaginatorComponent.ctorParameters = function () { return []; };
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
    return DxcPaginatorComponent;
}());
export { DxcPaginatorComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXBhZ2luYXRvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtcGFnaW5hdG9yL2R4Yy1wYWdpbmF0b3IuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQzlGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLG9CQUFvQixFQUFFLFdBQVcsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBRTFFO0lBK0RFO1FBNUJVLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMxRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFFcEUsaUJBQVksR0FBRyxFQUFDLElBQUksRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFNBQVMsRUFBQyxDQUFDO1FBQ25ELGdCQUFXLEdBQUcsK0JBQStCLENBQUM7UUFDOUMsZUFBVSxHQUFFLDJCQUEyQixDQUFDO1FBQ3hDLGVBQVUsR0FBRyx1QkFBdUIsQ0FBQztRQUNyQyxlQUFVLEdBQUcsMkJBQTJCLENBQUM7UUFPekMsY0FBUyxHQUFhLEtBQUssQ0FBQztRQUM1QixhQUFRLEdBQWEsS0FBSyxDQUFDO1FBQzNCLGFBQVEsR0FBYSxLQUFLLENBQUM7UUFDM0IsYUFBUSxHQUFhLEtBQUssQ0FBQztRQUUzQixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxDQUFDO1lBQ2QsWUFBWSxFQUFFLENBQUM7WUFDZixVQUFVLEVBQUUsQ0FBQztZQUNiLGlCQUFpQixFQUFFLENBQUM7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QUMsQ0FBQyxJQUFJLENBQUMsbUJBQW1CLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLG1CQUFtQixHQUFHLENBQUMsQ0FBQyxHQUFHLEtBQUssQ0FBQyxZQUFZLEdBQUcsQ0FBQyxDQUFDO1FBQzNJLElBQUksQ0FBQyxlQUFlLEdBQUcsSUFBSSxDQUFDLGVBQWUsR0FBRyxDQUFDLEdBQUcsS0FBSyxDQUFDLFlBQVksR0FBRyxLQUFLLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsZUFBZSxHQUFHLENBQUMsR0FBRyxLQUFLLENBQUMsWUFBWSxDQUFDO0lBQzdKLENBQUM7O2dCQTlIRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGVBQWU7b0JBQ3pCLHl3Q0FBNkM7O2lCQUU5Qzs7Ozs7OEJBR0UsS0FBSzsrQkFPTCxLQUFLOzZCQU9MLEtBQUs7b0NBT0wsS0FBSztnQ0FPTCxNQUFNOytCQUNOLE1BQU07K0JBQ04sTUFBTTsrQkFDTixNQUFNOztJQXlGVCw0QkFBQztDQUFBLEFBL0hELElBK0hDO1NBMUhZLHFCQUFxQjs7Ozs7O0lBT2hDLDZDQUFxQjs7Ozs7SUFPckIsOENBQXNCOzs7OztJQU90Qiw0Q0FBb0I7Ozs7O0lBT3BCLG1EQUEyQjs7SUFFM0IsOENBQXFFOztJQUNyRSw2Q0FBb0U7O0lBQ3BFLDZDQUFvRTs7SUFDcEUsNkNBQW9FOztJQUVwRSw2Q0FBbUQ7O0lBQ25ELDRDQUE4Qzs7SUFDOUMsMkNBQXdDOztJQUN4QywyQ0FBcUM7O0lBQ3JDLDJDQUF5Qzs7SUFFekMsMkNBQW9COztJQUNwQixvREFBNkI7O0lBQzdCLGdEQUF5Qjs7SUFDekIsZ0RBQXlCOztJQUV6QiwwQ0FBNEI7O0lBQzVCLHlDQUEyQjs7SUFDM0IseUNBQTJCOztJQUMzQix5Q0FBMkI7O0lBRTNCLDhDQUtHIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHksIGNvZXJjZUFycmF5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLXBhZ2luYXRvcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy1wYWdpbmF0b3IuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy1wYWdpbmF0b3IuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjUGFnaW5hdG9yQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgY3VycmVudFBhZ2UoKTogbnVtYmVyIHsgcmV0dXJuIHRoaXMuX2N1cnJlbnRQYWdlOyB9XHJcbiAgc2V0IGN1cnJlbnRQYWdlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2N1cnJlbnRQYWdlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9jdXJyZW50UGFnZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgaXRlbXNQZXJQYWdlKCk6IG51bWJlciB7IHJldHVybiB0aGlzLl9pdGVtc1BlclBhZ2U7IH1cclxuICBzZXQgaXRlbXNQZXJQYWdlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2l0ZW1zUGVyUGFnZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfaXRlbXNQZXJQYWdlO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0b3RhbEl0ZW1zKCk6IG51bWJlciB7IHJldHVybiB0aGlzLl90b3RhbEl0ZW1zOyB9XHJcbiAgc2V0IHRvdGFsSXRlbXModmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdG90YWxJdGVtcyA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdG90YWxJdGVtcztcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcGFnaW5hdGlvbkFjdGlvbnMoKTogQXJyYXk8c3RyaW5nPiB7IHJldHVybiB0aGlzLl9wYWdpbmF0aW9uQWN0aW9uczsgfVxyXG4gIHNldCBwYWdpbmF0aW9uQWN0aW9ucyh2YWx1ZTogQXJyYXk8c3RyaW5nPikge1xyXG4gICAgdGhpcy5fcGFnaW5hdGlvbkFjdGlvbnMgPSBjb2VyY2VBcnJheSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3BhZ2luYXRpb25BY3Rpb25zO1xyXG5cclxuICBAT3V0cHV0KCkgZmlyc3RGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgbmV4dEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwcmV2RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGxhc3RGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgYnV0dG9uTWFyZ2luID0ge2xlZnQ6ICd4eHNtYWxsJywgcmlnaHQ6ICd4eHNtYWxsJ307XHJcbiAgZmlyc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9wcmV2aW91c1BhZ2Uuc3ZnXCI7XHJcbiAgcHJldkltZ1NyYyA9XCIuLi8uLi9hc3NldHMvcHJldmlvdXMuc3ZnXCI7XHJcbiAgbmV4dEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL25leHQuc3ZnXCI7XHJcbiAgbGFzdEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL25leHRQYWdlLnN2Z1wiO1xyXG5cclxuICB0b3RhbFBhZ2VzIDogbnVtYmVyO1xyXG4gIGN1cnJlbnRQYWdlSW50ZXJuYWwgOiBudW1iZXI7XHJcbiAgbWluSXRlbXNQZXJQYWdlIDogbnVtYmVyO1xyXG4gIG1heEl0ZW1zUGVyUGFnZSA6IG51bWJlcjtcclxuICBcclxuICBzaG93Rmlyc3QgOiBib29sZWFuID0gZmFsc2U7XHJcbiAgc2hvd0xhc3QgOiBib29sZWFuID0gZmFsc2U7XHJcbiAgc2hvd05leHQgOiBib29sZWFuID0gZmFsc2U7XHJcbiAgc2hvd1ByZXYgOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgY3VycmVudFBhZ2U6IDEsXHJcbiAgICBpdGVtc1BlclBhZ2U6IDUsXHJcbiAgICB0b3RhbEl0ZW1zOiAxLFxyXG4gICAgcGFnaW5hdGlvbkFjdGlvbnM6IDAsXHJcbiAgfSk7XHJcbiAgXHJcbiAgY29uc3RydWN0b3IoKSB7IFxyXG4gICAgdGhpcy5jdXJyZW50UGFnZSA9IDE7XHJcbiAgICB0aGlzLml0ZW1zUGVyUGFnZSA9IDU7XHJcbiAgICB0aGlzLnRvdGFsSXRlbXMgPSAxO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICAgIHRoaXMuc2V0QnV0dG9uVmlzaWJpbGl0eSh0aGlzLnBhZ2luYXRpb25BY3Rpb25zKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uRmlyc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmZpcnN0RnVuY3Rpb24uZW1pdCgxKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbk5leHRIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm5leHRGdW5jdGlvbi5lbWl0KCt0aGlzLmN1cnJlbnRQYWdlICsgMSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25QcmV2SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5wcmV2RnVuY3Rpb24uZW1pdCgrdGhpcy5jdXJyZW50UGFnZSAtIDEpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uTGFzdEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMubGFzdEZ1bmN0aW9uLmVtaXQodGhpcy50b3RhbFBhZ2VzKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0QnV0dG9uVmlzaWJpbGl0eShwYWdpbmF0aW9uQWN0aW9ucyA6IEFycmF5PHN0cmluZz4pIHtcclxuICAgIGlmIChwYWdpbmF0aW9uQWN0aW9ucykge1xyXG4gICAgICBwYWdpbmF0aW9uQWN0aW9ucy5mb3JFYWNoKGl0ZW0gPT4ge1xyXG4gICAgICAgIHN3aXRjaCAoaXRlbSkge1xyXG4gICAgICAgICAgY2FzZSAnZmlyc3QnIDogdGhpcy5zaG93Rmlyc3QgPSB0cnVlO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ25leHQnIDogdGhpcy5zaG93TmV4dCA9IHRydWU7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAncHJldicgOiB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICdsYXN0JyA6IHRoaXMuc2hvd0xhc3QgPSB0cnVlO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9O1xyXG4gICAgICB9KTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TmV4dCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd1ByZXYgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXMoaW5wdXQgOiBhbnkpIHtcclxuICAgIHRoaXMudG90YWxQYWdlcyA9IE1hdGguY2VpbChpbnB1dC50b3RhbEl0ZW1zIC8gaW5wdXQuaXRlbXNQZXJQYWdlKTtcclxuICAgIHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA9IGlucHV0LmN1cnJlbnRQYWdlID09PSAtMSA/IGlucHV0LnRvdGFsUGFnZXMgOiBpbnB1dC5jdXJyZW50UGFnZTtcclxuICAgIHRoaXMubWluSXRlbXNQZXJQYWdlID0gdGhpcy5jdXJyZW50UGFnZUludGVybmFsID09PSAxID8gdGhpcy5jdXJyZW50UGFnZUludGVybmFsIDogKHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCAtIDEpICogaW5wdXQuaXRlbXNQZXJQYWdlICsgMTtcclxuICAgIHRoaXMubWF4SXRlbXNQZXJQYWdlID0gdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlID4gaW5wdXQudG90YWxJdGVtcyA/IGlucHV0LnRvdGFsSXRlbXMgOiB0aGlzLm1pbkl0ZW1zUGVyUGFnZSAtIDEgKyBpbnB1dC5pdGVtc1BlclBhZ2U7XHJcbiAgfVxyXG59Il19