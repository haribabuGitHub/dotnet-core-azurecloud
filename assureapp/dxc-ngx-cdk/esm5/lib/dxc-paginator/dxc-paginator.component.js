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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXBhZ2luYXRvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXBhZ2luYXRvci9keGMtcGFnaW5hdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUM5RixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxXQUFXLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUUxRTtJQStERTtRQTVCVSxrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDMUQsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMxRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBRXBFLGlCQUFZLEdBQUcsRUFBQyxJQUFJLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxTQUFTLEVBQUMsQ0FBQztRQUNuRCxnQkFBVyxHQUFHLCtCQUErQixDQUFDO1FBQzlDLGVBQVUsR0FBRSwyQkFBMkIsQ0FBQztRQUN4QyxlQUFVLEdBQUcsdUJBQXVCLENBQUM7UUFDckMsZUFBVSxHQUFHLDJCQUEyQixDQUFDO1FBT3pDLGNBQVMsR0FBYSxLQUFLLENBQUM7UUFDNUIsYUFBUSxHQUFhLEtBQUssQ0FBQztRQUMzQixhQUFRLEdBQWEsS0FBSyxDQUFDO1FBQzNCLGFBQVEsR0FBYSxLQUFLLENBQUM7UUFFM0Isa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxXQUFXLEVBQUUsQ0FBQztZQUNkLFlBQVksRUFBRSxDQUFDO1lBQ2YsVUFBVSxFQUFFLENBQUM7WUFDYixpQkFBaUIsRUFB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dEVtaXR0ZXIsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5LCBjb2VyY2VBcnJheSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1wYWdpbmF0b3InLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtcGFnaW5hdG9yLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtcGFnaW5hdG9yLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1BhZ2luYXRvckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGN1cnJlbnRQYWdlKCk6IG51bWJlciB7IHJldHVybiB0aGlzLl9jdXJyZW50UGFnZTsgfVxyXG4gIHNldCBjdXJyZW50UGFnZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl9jdXJyZW50UGFnZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfY3VycmVudFBhZ2U7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGl0ZW1zUGVyUGFnZSgpOiBudW1iZXIgeyByZXR1cm4gdGhpcy5faXRlbXNQZXJQYWdlOyB9XHJcbiAgc2V0IGl0ZW1zUGVyUGFnZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl9pdGVtc1BlclBhZ2UgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2l0ZW1zUGVyUGFnZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgdG90YWxJdGVtcygpOiBudW1iZXIgeyByZXR1cm4gdGhpcy5fdG90YWxJdGVtczsgfVxyXG4gIHNldCB0b3RhbEl0ZW1zKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3RvdGFsSXRlbXMgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3RvdGFsSXRlbXM7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHBhZ2luYXRpb25BY3Rpb25zKCk6IEFycmF5PHN0cmluZz4geyByZXR1cm4gdGhpcy5fcGFnaW5hdGlvbkFjdGlvbnM7IH1cclxuICBzZXQgcGFnaW5hdGlvbkFjdGlvbnModmFsdWU6IEFycmF5PHN0cmluZz4pIHtcclxuICAgIHRoaXMuX3BhZ2luYXRpb25BY3Rpb25zID0gY29lcmNlQXJyYXkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9wYWdpbmF0aW9uQWN0aW9ucztcclxuXHJcbiAgQE91dHB1dCgpIGZpcnN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIG5leHRGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHJldkZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBsYXN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIGJ1dHRvbk1hcmdpbiA9IHtsZWZ0OiAneHhzbWFsbCcsIHJpZ2h0OiAneHhzbWFsbCd9O1xyXG4gIGZpcnN0SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvcHJldmlvdXNQYWdlLnN2Z1wiO1xyXG4gIHByZXZJbWdTcmMgPVwiLi4vLi4vYXNzZXRzL3ByZXZpb3VzLnN2Z1wiO1xyXG4gIG5leHRJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0LnN2Z1wiO1xyXG4gIGxhc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0UGFnZS5zdmdcIjtcclxuXHJcbiAgdG90YWxQYWdlcyA6IG51bWJlcjtcclxuICBjdXJyZW50UGFnZUludGVybmFsIDogbnVtYmVyO1xyXG4gIG1pbkl0ZW1zUGVyUGFnZSA6IG51bWJlcjtcclxuICBtYXhJdGVtc1BlclBhZ2UgOiBudW1iZXI7XHJcbiAgXHJcbiAgc2hvd0ZpcnN0IDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHNob3dMYXN0IDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHNob3dOZXh0IDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHNob3dQcmV2IDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGN1cnJlbnRQYWdlOiAxLFxyXG4gICAgaXRlbXNQZXJQYWdlOiA1LFxyXG4gICAgdG90YWxJdGVtczogMSxcclxuICAgIHBhZ2luYXRpb25BY3Rpb25zOiAwLFxyXG4gIH0pO1xyXG4gIFxyXG4gIGNvbnN0cnVjdG9yKCkgeyBcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSAxO1xyXG4gICAgdGhpcy5pdGVtc1BlclBhZ2UgPSA1O1xyXG4gICAgdGhpcy50b3RhbEl0ZW1zID0gMTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jYWxjdWxhdGVJbnRlcm5hbFZhbHVlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgICB0aGlzLnNldEJ1dHRvblZpc2liaWxpdHkodGhpcy5wYWdpbmF0aW9uQWN0aW9ucyk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkZpcnN0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5maXJzdEZ1bmN0aW9uLmVtaXQoMSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25OZXh0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5uZXh0RnVuY3Rpb24uZW1pdCgrdGhpcy5jdXJyZW50UGFnZSArIDEpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uUHJldkhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucHJldkZ1bmN0aW9uLmVtaXQoK3RoaXMuY3VycmVudFBhZ2UgLSAxKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkxhc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmxhc3RGdW5jdGlvbi5lbWl0KHRoaXMudG90YWxQYWdlcyk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldEJ1dHRvblZpc2liaWxpdHkocGFnaW5hdGlvbkFjdGlvbnMgOiBBcnJheTxzdHJpbmc+KSB7XHJcbiAgICBpZiAocGFnaW5hdGlvbkFjdGlvbnMpIHtcclxuICAgICAgcGFnaW5hdGlvbkFjdGlvbnMuZm9yRWFjaChpdGVtID0+IHtcclxuICAgICAgICBzd2l0Y2ggKGl0ZW0pIHtcclxuICAgICAgICAgIGNhc2UgJ2ZpcnN0JyA6IHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICduZXh0JyA6IHRoaXMuc2hvd05leHQgPSB0cnVlO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ3ByZXYnIDogdGhpcy5zaG93UHJldiA9IHRydWU7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbGFzdCcgOiB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfTtcclxuICAgICAgfSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNob3dGaXJzdCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd05leHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TGFzdCA9IHRydWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGN1bGF0ZUludGVybmFsVmFsdWVzKGlucHV0IDogYW55KSB7XHJcbiAgICB0aGlzLnRvdGFsUGFnZXMgPSBNYXRoLmNlaWwoaW5wdXQudG90YWxJdGVtcyAvIGlucHV0Lml0ZW1zUGVyUGFnZSk7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgPSBpbnB1dC5jdXJyZW50UGFnZSA9PT0gLTEgPyBpbnB1dC50b3RhbFBhZ2VzIDogaW5wdXQuY3VycmVudFBhZ2U7XHJcbiAgICB0aGlzLm1pbkl0ZW1zUGVyUGFnZSA9IHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA9PT0gMSA/IHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA6ICh0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgLSAxKSAqIGlucHV0Lml0ZW1zUGVyUGFnZSArIDE7XHJcbiAgICB0aGlzLm1heEl0ZW1zUGVyUGFnZSA9IHRoaXMubWluSXRlbXNQZXJQYWdlIC0gMSArIGlucHV0Lml0ZW1zUGVyUGFnZSA+IGlucHV0LnRvdGFsSXRlbXMgPyBpbnB1dC50b3RhbEl0ZW1zIDogdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlO1xyXG4gIH1cclxufSJdfQ==