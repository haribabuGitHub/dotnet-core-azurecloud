/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/paginator/paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
var PaginatorComponent = /** @class */ (function () {
    function PaginatorComponent() {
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
    PaginatorComponent.prototype.ngOnInit = /**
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
    PaginatorComponent.prototype.ngOnChanges = /**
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
    PaginatorComponent.prototype.onFirstHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.currentPage = 1;
        this.firstFunction.emit(this.currentPage);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    PaginatorComponent.prototype.onNextHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.currentPage = +this.currentPage + 1;
        this.nextFunction.emit(this.currentPage);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    PaginatorComponent.prototype.onPrevHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.currentPage = +this.currentPage - 1;
        this.prevFunction.emit(this.currentPage);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    PaginatorComponent.prototype.onLastHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.currentPage = this.totalPages;
        this.lastFunction.emit(this.currentPage);
    };
    /**
     * @private
     * @param {?} paginationActions
     * @return {?}
     */
    PaginatorComponent.prototype.setButtonVisibility = /**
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
    PaginatorComponent.prototype.calculateInternalValues = /**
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
    PaginatorComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-paginator',
                    template: "<div class=\"paginator-container\" style=\"display: flex;\">\r\n  <div class=\"labels-container\" >\r\n    <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"\r\n      style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n    <span style=\"font-size: 12px;\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n  </div>\r\n</div>\r\n",
                    styles: ["dxc-button::ng-deep .mat-flat-button{box-shadow:none!important;background:0 0!important;padding:0!important}"]
                }] }
    ];
    /** @nocollapse */
    PaginatorComponent.ctorParameters = function () { return []; };
    PaginatorComponent.propDecorators = {
        currentPage: [{ type: Input }],
        itemsPerPage: [{ type: Input }],
        totalItems: [{ type: Input }],
        paginationActions: [{ type: Input }],
        firstFunction: [{ type: Output }],
        nextFunction: [{ type: Output }],
        prevFunction: [{ type: Output }],
        lastFunction: [{ type: Output }]
    };
    return PaginatorComponent;
}());
export { PaginatorComponent };
if (false) {
    /** @type {?} */
    PaginatorComponent.prototype.currentPage;
    /** @type {?} */
    PaginatorComponent.prototype.itemsPerPage;
    /** @type {?} */
    PaginatorComponent.prototype.totalItems;
    /** @type {?} */
    PaginatorComponent.prototype.paginationActions;
    /** @type {?} */
    PaginatorComponent.prototype.firstFunction;
    /** @type {?} */
    PaginatorComponent.prototype.nextFunction;
    /** @type {?} */
    PaginatorComponent.prototype.prevFunction;
    /** @type {?} */
    PaginatorComponent.prototype.lastFunction;
    /** @type {?} */
    PaginatorComponent.prototype.buttonMargin;
    /** @type {?} */
    PaginatorComponent.prototype.firstImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.prevImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.nextImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.lastImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.totalPages;
    /** @type {?} */
    PaginatorComponent.prototype.currentPageInternal;
    /** @type {?} */
    PaginatorComponent.prototype.minItemsPerPage;
    /** @type {?} */
    PaginatorComponent.prototype.maxItemsPerPage;
    /** @type {?} */
    PaginatorComponent.prototype.showFirst;
    /** @type {?} */
    PaginatorComponent.prototype.showLast;
    /** @type {?} */
    PaginatorComponent.prototype.showNext;
    /** @type {?} */
    PaginatorComponent.prototype.showPrev;
    /** @type {?} */
    PaginatorComponent.prototype.defaultInputs;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdG9yLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9wYWdpbmF0b3IvcGFnaW5hdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUM5RixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBRXZDO0lBd0NFO1FBNUJVLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMxRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFFcEUsaUJBQVksR0FBRyxFQUFFLElBQUksRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFNBQVMsRUFBRSxDQUFDO1FBQ3JELGdCQUFXLEdBQUcsK0JBQStCLENBQUM7UUFDOUMsZUFBVSxHQUFHLDJCQUEyQixDQUFDO1FBQ3pDLGVBQVUsR0FBRyx1QkFBdUIsQ0FBQztRQUNyQyxlQUFVLEdBQUcsMkJBQTJCLENBQUM7UUFPekMsY0FBUyxHQUFHLEtBQUssQ0FBQztRQUNsQixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUVqQixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxDQUFDO1lBQ2QsWUFBWSxFQUFFLENBQUM7WUFDZixVQUFVLEVBQUUsQ0FBQztZQUNiLGlCQUFpQixFQUFFLENBQUM7U0FDckIsQ0FBQyxDQUFDO1FBR0QsSUFBSSxDQUFDLFdBQVcsR0FBRyxDQUFDLENBQUM7UUFDckIsSUFBSSxDQUFDLFlBQVksR0FBRyxDQUFDLENBQUM7UUFDdEIsSUFBSSxDQUFDLFVBQVUsR0FBRyxDQUFDLENBQUM7SUFDdEIsQ0FBQzs7OztJQUVELHFDQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyx1QkFBdUIsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUM7UUFDNUQsSUFBSSxDQUFDLG1CQUFtQixDQUFDLElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxDQUFDO0lBQ25ELENBQUM7Ozs7O0lBRU0sd0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7O1lBQ2pDLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsVUFBQyxNQUFNLEVBQUUsSUFBSTtZQUN0RCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEdBQUUsRUFBRSxDQUFDO1FBQ04sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLHNCQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEVBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLHVCQUF1QixDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsQ0FBQztJQUM5RCxDQUFDOzs7OztJQUVNLDJDQUFjOzs7O0lBQXJCLFVBQXNCLE1BQVc7UUFDL0IsSUFBSSxDQUFDLFdBQVcsR0FBRyxDQUFDLENBQUM7UUFDckIsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxDQUFDO0lBQzVDLENBQUM7Ozs7O0lBRU0sMENBQWE7Ozs7SUFBcEIsVUFBcUIsTUFBVztRQUM5QixJQUFJLENBQUMsV0FBVyxHQUFHLENBQUMsSUFBSSxDQUFDLFdBQVcsR0FBRyxDQUFDLENBQUM7UUFDekMsSUFBSSxDQUFDLFlBQVksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxDQUFDO0lBQzNDLENBQUM7Ozs7O0lBRU0sMENBQWE7Ozs7SUFBcEIsVUFBcUIsTUFBVztRQUM5QixJQUFJLENBQUMsV0FBVyxHQUFHLENBQUMsSUFBSSxDQUFDLFdBQVcsR0FBRyxDQUFDLENBQUM7UUFDekMsSUFBSSxDQUFDLFlBQVksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxDQUFDO0lBQzNDLENBQUM7Ozs7O0lBRU0sMENBQWE7Ozs7SUFBcEIsVUFBcUIsTUFBVztRQUM5QixJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksQ0FBQyxVQUFVLENBQUM7UUFDbkMsSUFBSSxDQUFDLFlBQVksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxDQUFDO0lBQzNDLENBQUM7Ozs7OztJQUVPLGdEQUFtQjs7Ozs7SUFBM0IsVUFBNEIsaUJBQWdDO1FBQTVELGlCQW9CQztRQW5CQyxJQUFJLGlCQUFpQixFQUFFO1lBQ3JCLGlCQUFpQixDQUFDLE9BQU87Ozs7WUFBQyxVQUFBLElBQUk7Z0JBQzVCLFFBQVEsSUFBSSxFQUFFO29CQUNaLEtBQUssT0FBTzt3QkFBRSxLQUFJLENBQUMsU0FBUyxHQUFHLElBQUksQ0FBQzt3QkFDbEMsTUFBTTtvQkFDUixLQUFLLE1BQU07d0JBQUUsS0FBSSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUM7d0JBQ2hDLE1BQU07b0JBQ1IsS0FBSyxNQUFNO3dCQUFFLEtBQUksQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDO3dCQUNoQyxNQUFNO29CQUNSLEtBQUssTUFBTTt3QkFBRSxLQUFJLENBQUMsUUFBUSxHQUFHLElBQUksQ0FBQzt3QkFDaEMsTUFBTTtpQkFDVDtnQkFBQSxDQUFDO1lBQ0osQ0FBQyxFQUFDLENBQUM7U0FDSjthQUFNO1lBQ0wsSUFBSSxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUM7WUFDdEIsSUFBSSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUM7WUFDckIsSUFBSSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUM7WUFDckIsSUFBSSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUM7U0FDdEI7SUFDSCxDQUFDOzs7Ozs7SUFFTyxvREFBdUI7Ozs7O0lBQS9CLFVBQWdDLEtBQVU7UUFDeEMsSUFBSSxDQUFDLFVBQVUsR0FBRyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLEdBQUcsS0FBSyxDQUFDLFlBQVksQ0FBQyxDQUFDO1FBQ25FLElBQUksQ0FBQyxtQkFBbUIsR0FBRyxLQUFLLENBQUMsV0FBVyxLQUFLLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDO1FBQzNGLElBQUksQ0FBQyxlQUFlLEdBQUcsSUFBSSxDQUFDLG1CQUFtQixLQUFLLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLG1CQUFtQixDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxtQkFBbUIsR0FBRyxDQUFDLENBQUMsR0FBRyxLQUFLLENBQUMsWUFBWSxHQUFHLENBQUMsQ0FBQztRQUMzSSxJQUFJLENBQUMsZUFBZSxHQUFHLElBQUksQ0FBQyxlQUFlLEdBQUcsQ0FBQyxHQUFHLEtBQUssQ0FBQyxZQUFZLEdBQUcsS0FBSyxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLGVBQWUsR0FBRyxDQUFDLEdBQUcsS0FBSyxDQUFDLFlBQVksQ0FBQztJQUM3SixDQUFDOztnQkEzR0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSwrQkFBK0I7b0JBQ3pDLDY3Q0FBeUM7O2lCQUUxQzs7Ozs7OEJBR0UsS0FBSzsrQkFDTCxLQUFLOzZCQUNMLEtBQUs7b0NBQ0wsS0FBSztnQ0FFTCxNQUFNOytCQUNOLE1BQU07K0JBQ04sTUFBTTsrQkFDTixNQUFNOztJQTZGVCx5QkFBQztDQUFBLEFBNUdELElBNEdDO1NBdkdZLGtCQUFrQjs7O0lBRTdCLHlDQUE2Qjs7SUFDN0IsMENBQThCOztJQUM5Qix3Q0FBNEI7O0lBQzVCLCtDQUEwQzs7SUFFMUMsMkNBQXFFOztJQUNyRSwwQ0FBb0U7O0lBQ3BFLDBDQUFvRTs7SUFDcEUsMENBQW9FOztJQUVwRSwwQ0FBcUQ7O0lBQ3JELHlDQUE4Qzs7SUFDOUMsd0NBQXlDOztJQUN6Qyx3Q0FBcUM7O0lBQ3JDLHdDQUF5Qzs7SUFFekMsd0NBQW1COztJQUNuQixpREFBNEI7O0lBQzVCLDZDQUF3Qjs7SUFDeEIsNkNBQXdCOztJQUV4Qix1Q0FBa0I7O0lBQ2xCLHNDQUFpQjs7SUFDakIsc0NBQWlCOztJQUNqQixzQ0FBaUI7O0lBRWpCLDJDQUtHIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tcGFnaW5hdG9yJyxcbiAgdGVtcGxhdGVVcmw6ICcuL3BhZ2luYXRvci5jb21wb25lbnQuaHRtbCcsXG4gIHN0eWxlVXJsczogWycuL3BhZ2luYXRvci5jb21wb25lbnQuc2NzcyddXG59KVxuZXhwb3J0IGNsYXNzIFBhZ2luYXRvckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XG5cbiAgQElucHV0KCkgY3VycmVudFBhZ2U6IG51bWJlcjtcbiAgQElucHV0KCkgaXRlbXNQZXJQYWdlOiBudW1iZXI7XG4gIEBJbnB1dCgpIHRvdGFsSXRlbXM6IG51bWJlcjtcbiAgQElucHV0KCkgcGFnaW5hdGlvbkFjdGlvbnM6IEFycmF5PHN0cmluZz47XG5cbiAgQE91dHB1dCgpIGZpcnN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XG4gIEBPdXRwdXQoKSBuZXh0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XG4gIEBPdXRwdXQoKSBwcmV2RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XG4gIEBPdXRwdXQoKSBsYXN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XG5cbiAgYnV0dG9uTWFyZ2luID0geyBsZWZ0OiAneHhzbWFsbCcsIHJpZ2h0OiAneHhzbWFsbCcgfTtcbiAgZmlyc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9wcmV2aW91c1BhZ2Uuc3ZnXCI7XG4gIHByZXZJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9wcmV2aW91cy5zdmdcIjtcbiAgbmV4dEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL25leHQuc3ZnXCI7XG4gIGxhc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0UGFnZS5zdmdcIjtcblxuICB0b3RhbFBhZ2VzOiBudW1iZXI7XG4gIGN1cnJlbnRQYWdlSW50ZXJuYWw6IG51bWJlcjtcbiAgbWluSXRlbXNQZXJQYWdlOiBudW1iZXI7XG4gIG1heEl0ZW1zUGVyUGFnZTogbnVtYmVyO1xuXG4gIHNob3dGaXJzdCA9IGZhbHNlO1xuICBzaG93TGFzdCA9IGZhbHNlO1xuICBzaG93TmV4dCA9IGZhbHNlO1xuICBzaG93UHJldiA9IGZhbHNlO1xuXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xuICAgIGN1cnJlbnRQYWdlOiAxLFxuICAgIGl0ZW1zUGVyUGFnZTogNSxcbiAgICB0b3RhbEl0ZW1zOiAxLFxuICAgIHBhZ2luYXRpb25BY3Rpb25zOiAwLFxuICB9KTtcblxuICBjb25zdHJ1Y3RvcigpIHtcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gMTtcbiAgICB0aGlzLml0ZW1zUGVyUGFnZSA9IDU7XG4gICAgdGhpcy50b3RhbEl0ZW1zID0gMTtcbiAgfVxuXG4gIG5nT25Jbml0KCkge1xuICAgIHRoaXMuY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xuICAgIHRoaXMuc2V0QnV0dG9uVmlzaWJpbGl0eSh0aGlzLnBhZ2luYXRpb25BY3Rpb25zKTtcbiAgfVxuXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xuICAgICAgcmV0dXJuIHJlc3VsdDtcbiAgICB9LCB7fSk7XG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xuICAgIHRoaXMuY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xuICB9XG5cbiAgcHVibGljIG9uRmlyc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XG4gICAgdGhpcy5jdXJyZW50UGFnZSA9IDE7XG4gICAgdGhpcy5maXJzdEZ1bmN0aW9uLmVtaXQodGhpcy5jdXJyZW50UGFnZSk7XG4gIH1cblxuICBwdWJsaWMgb25OZXh0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xuICAgIHRoaXMuY3VycmVudFBhZ2UgPSArdGhpcy5jdXJyZW50UGFnZSArIDE7XG4gICAgdGhpcy5uZXh0RnVuY3Rpb24uZW1pdCh0aGlzLmN1cnJlbnRQYWdlKTtcbiAgfVxuXG4gIHB1YmxpYyBvblByZXZIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XG4gICAgdGhpcy5jdXJyZW50UGFnZSA9ICt0aGlzLmN1cnJlbnRQYWdlIC0gMTtcbiAgICB0aGlzLnByZXZGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xuICB9XG5cbiAgcHVibGljIG9uTGFzdEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gdGhpcy50b3RhbFBhZ2VzO1xuICAgIHRoaXMubGFzdEZ1bmN0aW9uLmVtaXQodGhpcy5jdXJyZW50UGFnZSk7XG4gIH1cblxuICBwcml2YXRlIHNldEJ1dHRvblZpc2liaWxpdHkocGFnaW5hdGlvbkFjdGlvbnM6IEFycmF5PHN0cmluZz4pIHtcbiAgICBpZiAocGFnaW5hdGlvbkFjdGlvbnMpIHtcbiAgICAgIHBhZ2luYXRpb25BY3Rpb25zLmZvckVhY2goaXRlbSA9PiB7XG4gICAgICAgIHN3aXRjaCAoaXRlbSkge1xuICAgICAgICAgIGNhc2UgJ2ZpcnN0JzogdGhpcy5zaG93Rmlyc3QgPSB0cnVlO1xuICAgICAgICAgICAgYnJlYWs7XG4gICAgICAgICAgY2FzZSAnbmV4dCc6IHRoaXMuc2hvd05leHQgPSB0cnVlO1xuICAgICAgICAgICAgYnJlYWs7XG4gICAgICAgICAgY2FzZSAncHJldic6IHRoaXMuc2hvd1ByZXYgPSB0cnVlO1xuICAgICAgICAgICAgYnJlYWs7XG4gICAgICAgICAgY2FzZSAnbGFzdCc6IHRoaXMuc2hvd0xhc3QgPSB0cnVlO1xuICAgICAgICAgICAgYnJlYWs7XG4gICAgICAgIH07XG4gICAgICB9KTtcbiAgICB9IGVsc2Uge1xuICAgICAgdGhpcy5zaG93Rmlyc3QgPSB0cnVlO1xuICAgICAgdGhpcy5zaG93TmV4dCA9IHRydWU7XG4gICAgICB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcbiAgICAgIHRoaXMuc2hvd0xhc3QgPSB0cnVlO1xuICAgIH1cbiAgfVxuXG4gIHByaXZhdGUgY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXMoaW5wdXQ6IGFueSkge1xuICAgIHRoaXMudG90YWxQYWdlcyA9IE1hdGguY2VpbChpbnB1dC50b3RhbEl0ZW1zIC8gaW5wdXQuaXRlbXNQZXJQYWdlKTtcbiAgICB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgPSBpbnB1dC5jdXJyZW50UGFnZSA9PT0gLTEgPyBpbnB1dC50b3RhbFBhZ2VzIDogaW5wdXQuY3VycmVudFBhZ2U7XG4gICAgdGhpcy5taW5JdGVtc1BlclBhZ2UgPSB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgPT09IDEgPyB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgOiAodGhpcy5jdXJyZW50UGFnZUludGVybmFsIC0gMSkgKiBpbnB1dC5pdGVtc1BlclBhZ2UgKyAxO1xuICAgIHRoaXMubWF4SXRlbXNQZXJQYWdlID0gdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlID4gaW5wdXQudG90YWxJdGVtcyA/IGlucHV0LnRvdGFsSXRlbXMgOiB0aGlzLm1pbkl0ZW1zUGVyUGFnZSAtIDEgKyBpbnB1dC5pdGVtc1BlclBhZ2U7XG4gIH1cbn1cbiJdfQ==