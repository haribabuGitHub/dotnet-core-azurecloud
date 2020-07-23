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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXBhZ2luYXRvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXBhZ2luYXRvci9keGMtcGFnaW5hdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQzlGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLG9CQUFvQixFQUFFLFdBQVcsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBTzFFLE1BQU0sT0FBTyxxQkFBcUI7SUEwRGhDO1FBNUJVLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMxRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFFcEUsaUJBQVksR0FBRyxFQUFDLElBQUksRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFNBQVMsRUFBQyxDQUFDO1FBQ25ELGdCQUFXLEdBQUcsK0JBQStCLENBQUM7UUFDOUMsZUFBVSxHQUFFLDJCQUEyQixDQUFDO1FBQ3hDLGVBQVUsR0FBRyx1QkFBdUIsQ0FBQztRQUNyQyxlQUFVLEdBQUcsMkJBQTJCLENBQUM7UUFPekMsY0FBUyxHQUFhLEtBQUssQ0FBQztRQUM1QixhQUFRLEdBQWEsS0FBSyxDQUFDO1FBQzNCLGFBQVEsR0FBYSxLQUFLLENBQUM7UUFDM0IsYUFBUSxHQUFhLEtBQUssQ0FBQztRQUUzQixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxDQUFDO1lBQ2QsWUFBWSxFQUFFLENBQUM7WUFDZixVQUFVLEVBQUUsQ0FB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QUFDLFlBQVksR0FBRyxDQUFDLENBQUM7UUFDM0ksSUFBSSxDQUFDLGVBQWUsR0FBRyxJQUFJLENBQUMsZUFBZSxHQUFHLENBQUMsR0FBRyxLQUFLLENBQUMsWUFBWSxHQUFHLEtBQUssQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxlQUFlLEdBQUcsQ0FBQyxHQUFHLEtBQUssQ0FBQyxZQUFZLENBQUM7SUFDN0osQ0FBQzs7O1lBOUhGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsZUFBZTtnQkFDekIseXdDQUE2Qzs7YUFFOUM7Ozs7OzBCQUdFLEtBQUs7MkJBT0wsS0FBSzt5QkFPTCxLQUFLO2dDQU9MLEtBQUs7NEJBT0wsTUFBTTsyQkFDTixNQUFNOzJCQUNOLE1BQU07MkJBQ04sTUFBTTs7Ozs7OztJQTFCUCw2Q0FBcUI7Ozs7O0lBT3JCLDhDQUFzQjs7Ozs7SUFPdEIsNENBQW9COzs7OztJQU9wQixtREFBMkI7O0lBRTNCLDhDQUFxRTs7SUFDckUsNkNBQW9FOztJQUNwRSw2Q0FBb0U7O0lBQ3BFLDZDQUFvRTs7SUFFcEUsNkNBQW1EOztJQUNuRCw0Q0FBOEM7O0lBQzlDLDJDQUF3Qzs7SUFDeEMsMkNBQXFDOztJQUNyQywyQ0FBeUM7O0lBRXpDLDJDQUFvQjs7SUFDcEIsb0RBQTZCOztJQUM3QixnREFBeUI7O0lBQ3pCLGdEQUF5Qjs7SUFFekIsMENBQTRCOztJQUM1Qix5Q0FBMkI7O0lBQzNCLHlDQUEyQjs7SUFDM0IseUNBQTJCOztJQUUzQiw4Q0FLRyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5LCBjb2VyY2VBcnJheSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1wYWdpbmF0b3InLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtcGFnaW5hdG9yLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtcGFnaW5hdG9yLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1BhZ2luYXRvckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGN1cnJlbnRQYWdlKCk6IG51bWJlciB7IHJldHVybiB0aGlzLl9jdXJyZW50UGFnZTsgfVxyXG4gIHNldCBjdXJyZW50UGFnZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl9jdXJyZW50UGFnZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfY3VycmVudFBhZ2U7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGl0ZW1zUGVyUGFnZSgpOiBudW1iZXIgeyByZXR1cm4gdGhpcy5faXRlbXNQZXJQYWdlOyB9XHJcbiAgc2V0IGl0ZW1zUGVyUGFnZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl9pdGVtc1BlclBhZ2UgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2l0ZW1zUGVyUGFnZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgdG90YWxJdGVtcygpOiBudW1iZXIgeyByZXR1cm4gdGhpcy5fdG90YWxJdGVtczsgfVxyXG4gIHNldCB0b3RhbEl0ZW1zKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3RvdGFsSXRlbXMgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3RvdGFsSXRlbXM7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHBhZ2luYXRpb25BY3Rpb25zKCk6IEFycmF5PHN0cmluZz4geyByZXR1cm4gdGhpcy5fcGFnaW5hdGlvbkFjdGlvbnM7IH1cclxuICBzZXQgcGFnaW5hdGlvbkFjdGlvbnModmFsdWU6IEFycmF5PHN0cmluZz4pIHtcclxuICAgIHRoaXMuX3BhZ2luYXRpb25BY3Rpb25zID0gY29lcmNlQXJyYXkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9wYWdpbmF0aW9uQWN0aW9ucztcclxuXHJcbiAgQE91dHB1dCgpIGZpcnN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIG5leHRGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHJldkZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBsYXN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIGJ1dHRvbk1hcmdpbiA9IHtsZWZ0OiAneHhzbWFsbCcsIHJpZ2h0OiAneHhzbWFsbCd9O1xyXG4gIGZpcnN0SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvcHJldmlvdXNQYWdlLnN2Z1wiO1xyXG4gIHByZXZJbWdTcmMgPVwiLi4vLi4vYXNzZXRzL3ByZXZpb3VzLnN2Z1wiO1xyXG4gIG5leHRJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0LnN2Z1wiO1xyXG4gIGxhc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0UGFnZS5zdmdcIjtcclxuXHJcbiAgdG90YWxQYWdlcyA6IG51bWJlcjtcclxuICBjdXJyZW50UGFnZUludGVybmFsIDogbnVtYmVyO1xyXG4gIG1pbkl0ZW1zUGVyUGFnZSA6IG51bWJlcjtcclxuICBtYXhJdGVtc1BlclBhZ2UgOiBudW1iZXI7XHJcbiAgXHJcbiAgc2hvd0ZpcnN0IDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHNob3dMYXN0IDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHNob3dOZXh0IDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHNob3dQcmV2IDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGN1cnJlbnRQYWdlOiAxLFxyXG4gICAgaXRlbXNQZXJQYWdlOiA1LFxyXG4gICAgdG90YWxJdGVtczogMSxcclxuICAgIHBhZ2luYXRpb25BY3Rpb25zOiAwLFxyXG4gIH0pO1xyXG4gIFxyXG4gIGNvbnN0cnVjdG9yKCkgeyBcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSAxO1xyXG4gICAgdGhpcy5pdGVtc1BlclBhZ2UgPSA1O1xyXG4gICAgdGhpcy50b3RhbEl0ZW1zID0gMTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jYWxjdWxhdGVJbnRlcm5hbFZhbHVlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgICB0aGlzLnNldEJ1dHRvblZpc2liaWxpdHkodGhpcy5wYWdpbmF0aW9uQWN0aW9ucyk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkZpcnN0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5maXJzdEZ1bmN0aW9uLmVtaXQoMSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25OZXh0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5uZXh0RnVuY3Rpb24uZW1pdCgrdGhpcy5jdXJyZW50UGFnZSArIDEpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uUHJldkhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucHJldkZ1bmN0aW9uLmVtaXQoK3RoaXMuY3VycmVudFBhZ2UgLSAxKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkxhc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmxhc3RGdW5jdGlvbi5lbWl0KHRoaXMudG90YWxQYWdlcyk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldEJ1dHRvblZpc2liaWxpdHkocGFnaW5hdGlvbkFjdGlvbnMgOiBBcnJheTxzdHJpbmc+KSB7XHJcbiAgICBpZiAocGFnaW5hdGlvbkFjdGlvbnMpIHtcclxuICAgICAgcGFnaW5hdGlvbkFjdGlvbnMuZm9yRWFjaChpdGVtID0+IHtcclxuICAgICAgICBzd2l0Y2ggKGl0ZW0pIHtcclxuICAgICAgICAgIGNhc2UgJ2ZpcnN0JyA6IHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICduZXh0JyA6IHRoaXMuc2hvd05leHQgPSB0cnVlO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ3ByZXYnIDogdGhpcy5zaG93UHJldiA9IHRydWU7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbGFzdCcgOiB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfTtcclxuICAgICAgfSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNob3dGaXJzdCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd05leHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TGFzdCA9IHRydWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGN1bGF0ZUludGVybmFsVmFsdWVzKGlucHV0IDogYW55KSB7XHJcbiAgICB0aGlzLnRvdGFsUGFnZXMgPSBNYXRoLmNlaWwoaW5wdXQudG90YWxJdGVtcyAvIGlucHV0Lml0ZW1zUGVyUGFnZSk7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgPSBpbnB1dC5jdXJyZW50UGFnZSA9PT0gLTEgPyBpbnB1dC50b3RhbFBhZ2VzIDogaW5wdXQuY3VycmVudFBhZ2U7XHJcbiAgICB0aGlzLm1pbkl0ZW1zUGVyUGFnZSA9IHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA9PT0gMSA/IHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA6ICh0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgLSAxKSAqIGlucHV0Lml0ZW1zUGVyUGFnZSArIDE7XHJcbiAgICB0aGlzLm1heEl0ZW1zUGVyUGFnZSA9IHRoaXMubWluSXRlbXNQZXJQYWdlIC0gMSArIGlucHV0Lml0ZW1zUGVyUGFnZSA+IGlucHV0LnRvdGFsSXRlbXMgPyBpbnB1dC50b3RhbEl0ZW1zIDogdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlO1xyXG4gIH1cclxufSJdfQ==