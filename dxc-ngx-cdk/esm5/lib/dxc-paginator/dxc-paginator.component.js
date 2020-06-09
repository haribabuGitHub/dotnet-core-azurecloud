/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-paginator/dxc-paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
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
        this.currentPage = 1;
        this.firstFunction.emit(this.currentPage);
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
        this.currentPage = +this.currentPage + 1;
        this.nextFunction.emit(this.currentPage);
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
        this.currentPage = +this.currentPage - 1;
        this.prevFunction.emit(this.currentPage);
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
        this.currentPage = this.totalPages;
        this.lastFunction.emit(this.currentPage);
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
                    template: "<div class=\"paginator-container\">\r\n    <div class=\"labels-container\">\r\n        <span class=\"total-items-container\">\r\n            {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n        </span>\r\n        <dxc-button *ngIf=\"showFirst\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onFirstHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"firstImgSrc\"\r\n                [disabled]=\"currentPageInternal === 1\"\r\n        ></dxc-button>\r\n        <dxc-button *ngIf=\"showPrev\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onPrevHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"prevImgSrc\"\r\n                [disabled]=\"currentPageInternal === 1\"\r\n        ></dxc-button>\r\n        <span>\r\n                 Page: {{ currentPageInternal }} of {{ totalPages }}\r\n        </span>\r\n        <dxc-button *ngIf=\"showNext\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onNextHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"nextImgSrc\"\r\n                [disabled]=\"currentPageInternal === totalPages\"\r\n        ></dxc-button>\r\n        <dxc-button *ngIf=\"showLast\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onLastHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"lastImgSrc\"\r\n                [disabled]=\"currentPageInternal === totalPages\"\r\n        ></dxc-button>\r\n    </div>\r\n</div>",
                    styles: [".pagination{margin-top:20px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center}.paginator-container{display:-webkit-box;display:flex;height:64px;background-color:#d1d9e0!important}.paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}.total-items-container{margin-right:30px}.labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:14px}"]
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
    /** @type {?} */
    DxcPaginatorComponent.prototype.currentPage;
    /** @type {?} */
    DxcPaginatorComponent.prototype.itemsPerPage;
    /** @type {?} */
    DxcPaginatorComponent.prototype.totalItems;
    /** @type {?} */
    DxcPaginatorComponent.prototype.paginationActions;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXBhZ2luYXRvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXBhZ2luYXRvci9keGMtcGFnaW5hdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUM5RixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBRXZDO0lBd0NFO1FBNUJVLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMxRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFFcEUsaUJBQVksR0FBRyxFQUFDLElBQUksRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFNBQVMsRUFBQyxDQUFDO1FBQ25ELGdCQUFXLEdBQUcsK0JBQStCLENBQUM7UUFDOUMsZUFBVSxHQUFFLDJCQUEyQixDQUFDO1FBQ3hDLGVBQVUsR0FBRyx1QkFBdUIsQ0FBQztRQUNyQyxlQUFVLEdBQUcsMkJBQTJCLENBQUM7UUFPekMsY0FBUyxHQUFhLEtBQUssQ0FBQztRQUM1QixhQUFRLEdBQWEsS0FBSyxDQUFDO1FBQzNCLGFBQVEsR0FBYSxLQUFLLENBQUM7UUFDM0IsYUFBUSxHQUFhLEtBQUssQ0FBQztRQUUzQixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxDQUFDO1lBQ2QsWUFBWSxFQUFFLENBQUM7WUFDZixVQUFVLEVBQUUsQ0FBQztZQUNiLGlCQUFpQixFQUFFLENBQUM7U0FDckIsQ0FBQyxDQUFDO1FBR0QsSUFBSSxDQUFDLFdBQVcsR0FBRyxDQUFDLENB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aEMsNENBQTZCOztJQUM3Qiw2Q0FBOEI7O0lBQzlCLDJDQUE0Qjs7SUFDNUIsa0RBQTJDOztJQUUzQyw4Q0FBcUU7O0lBQ3JFLDZDQUFvRTs7SUFDcEUsNkNBQW9FOztJQUNwRSw2Q0FBb0U7O0lBRXBFLDZDQUFtRDs7SUFDbkQsNENBQThDOztJQUM5QywyQ0FBd0M7O0lBQ3hDLDJDQUFxQzs7SUFDckMsMkNBQXlDOztJQUV6QywyQ0FBb0I7O0lBQ3BCLG9EQUE2Qjs7SUFDN0IsZ0RBQXlCOztJQUN6QixnREFBeUI7O0lBRXpCLDBDQUE0Qjs7SUFDNUIseUNBQTJCOztJQUMzQix5Q0FBMkI7O0lBQzNCLHlDQUEyQjs7SUFFM0IsOENBS0ciLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtcGFnaW5hdG9yJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLXBhZ2luYXRvci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLXBhZ2luYXRvci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNQYWdpbmF0b3JDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG5cclxuICBASW5wdXQoKSBjdXJyZW50UGFnZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIGl0ZW1zUGVyUGFnZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHRvdGFsSXRlbXM6IG51bWJlcjtcclxuICBASW5wdXQoKSBwYWdpbmF0aW9uQWN0aW9ucyA6IEFycmF5PHN0cmluZz47XHJcblxyXG4gIEBPdXRwdXQoKSBmaXJzdEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBuZXh0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHByZXZGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgbGFzdEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBidXR0b25NYXJnaW4gPSB7bGVmdDogJ3h4c21hbGwnLCByaWdodDogJ3h4c21hbGwnfTtcclxuICBmaXJzdEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL3ByZXZpb3VzUGFnZS5zdmdcIjtcclxuICBwcmV2SW1nU3JjID1cIi4uLy4uL2Fzc2V0cy9wcmV2aW91cy5zdmdcIjtcclxuICBuZXh0SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvbmV4dC5zdmdcIjtcclxuICBsYXN0SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvbmV4dFBhZ2Uuc3ZnXCI7XHJcblxyXG4gIHRvdGFsUGFnZXMgOiBudW1iZXI7XHJcbiAgY3VycmVudFBhZ2VJbnRlcm5hbCA6IG51bWJlcjtcclxuICBtaW5JdGVtc1BlclBhZ2UgOiBudW1iZXI7XHJcbiAgbWF4SXRlbXNQZXJQYWdlIDogbnVtYmVyO1xyXG4gIFxyXG4gIHNob3dGaXJzdCA6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBzaG93TGFzdCA6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBzaG93TmV4dCA6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBzaG93UHJldiA6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBjdXJyZW50UGFnZTogMSxcclxuICAgIGl0ZW1zUGVyUGFnZTogNSxcclxuICAgIHRvdGFsSXRlbXM6IDEsXHJcbiAgICBwYWdpbmF0aW9uQWN0aW9uczogMCxcclxuICB9KTtcclxuICBcclxuICBjb25zdHJ1Y3RvcigpIHsgXHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gMTtcclxuICAgIHRoaXMuaXRlbXNQZXJQYWdlID0gNTtcclxuICAgIHRoaXMudG90YWxJdGVtcyA9IDE7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xyXG4gICAgdGhpcy5zZXRCdXR0b25WaXNpYmlsaXR5KHRoaXMucGFnaW5hdGlvbkFjdGlvbnMpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jYWxjdWxhdGVJbnRlcm5hbFZhbHVlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25GaXJzdEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSAxO1xyXG4gICAgdGhpcy5maXJzdEZ1bmN0aW9uLmVtaXQodGhpcy5jdXJyZW50UGFnZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25OZXh0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jdXJyZW50UGFnZT0rdGhpcy5jdXJyZW50UGFnZSArIDE7XHJcbiAgICB0aGlzLm5leHRGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uUHJldkhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY3VycmVudFBhZ2U9K3RoaXMuY3VycmVudFBhZ2UgLSAxO1xyXG4gICAgdGhpcy5wcmV2RnVuY3Rpb24uZW1pdCh0aGlzLmN1cnJlbnRQYWdlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkxhc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlPXRoaXMudG90YWxQYWdlcztcclxuICAgIHRoaXMubGFzdEZ1bmN0aW9uLmVtaXQodGhpcy5jdXJyZW50UGFnZSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldEJ1dHRvblZpc2liaWxpdHkocGFnaW5hdGlvbkFjdGlvbnMgOiBBcnJheTxzdHJpbmc+KSB7XHJcbiAgICBpZiAocGFnaW5hdGlvbkFjdGlvbnMpIHtcclxuICAgICAgcGFnaW5hdGlvbkFjdGlvbnMuZm9yRWFjaChpdGVtID0+IHtcclxuICAgICAgICBzd2l0Y2ggKGl0ZW0pIHtcclxuICAgICAgICAgIGNhc2UgJ2ZpcnN0JyA6IHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICduZXh0JyA6IHRoaXMuc2hvd05leHQgPSB0cnVlO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ3ByZXYnIDogdGhpcy5zaG93UHJldiA9IHRydWU7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbGFzdCcgOiB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfTtcclxuICAgICAgfSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNob3dGaXJzdCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd05leHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TGFzdCA9IHRydWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGN1bGF0ZUludGVybmFsVmFsdWVzKGlucHV0IDogYW55KSB7XHJcbiAgICB0aGlzLnRvdGFsUGFnZXMgPSBNYXRoLmNlaWwoaW5wdXQudG90YWxJdGVtcyAvIGlucHV0Lml0ZW1zUGVyUGFnZSk7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgPSBpbnB1dC5jdXJyZW50UGFnZSA9PT0gLTEgPyBpbnB1dC50b3RhbFBhZ2VzIDogaW5wdXQuY3VycmVudFBhZ2U7XHJcbiAgICB0aGlzLm1pbkl0ZW1zUGVyUGFnZSA9IHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA9PT0gMSA/IHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA6ICh0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgLSAxKSAqIGlucHV0Lml0ZW1zUGVyUGFnZSArIDE7XHJcbiAgICB0aGlzLm1heEl0ZW1zUGVyUGFnZSA9IHRoaXMubWluSXRlbXNQZXJQYWdlIC0gMSArIGlucHV0Lml0ZW1zUGVyUGFnZSA+IGlucHV0LnRvdGFsSXRlbXMgPyBpbnB1dC50b3RhbEl0ZW1zIDogdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlO1xyXG4gIH1cclxufSJdfQ==