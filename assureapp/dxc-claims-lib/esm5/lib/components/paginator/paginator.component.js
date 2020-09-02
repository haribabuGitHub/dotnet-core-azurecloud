/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/paginator/paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
var PaginatorComponent = /** @class */ (function () {
    function PaginatorComponent(config) {
        this.config = config;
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
        this.globalResource = this.config.configservice.Resource;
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
        if (input.itemsPerPage == 0 && input.totalItems == 0) {
            this.totalPages = 1;
            this.currentPageInternal = 1;
            this.minItemsPerPage = 0;
            this.maxItemsPerPage = 0;
        }
        else {
            this.totalPages = Math.ceil(input.totalItems / input.itemsPerPage);
            this.currentPageInternal = input.currentPage === -1 ? input.totalPages : input.currentPage;
            this.minItemsPerPage = this.currentPageInternal === 1 ?
                this.currentPageInternal : (this.currentPageInternal - 1) * input.itemsPerPage + 1;
            this.maxItemsPerPage = this.minItemsPerPage - 1 + input.itemsPerPage > input.totalItems
                ? input.totalItems : this.minItemsPerPage - 1 + input.itemsPerPage;
        }
    };
    PaginatorComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-paginator',
                    template: "<div class=\"paginator-container\" style=\"display: flex;\">\r\n  <div class=\"labels-container\">\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"\r\n      style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n    <dxc-claims-button class=\"pagesize\" [matTooltip]=\"globalResource.tltfirstPage\" (onclick)=\"onFirstHandler($event)\" [disabled]=\"currentPageInternal === 1\"\r\n      iconname=\"first_page\"></dxc-claims-button>\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n    <dxc-claims-button class=\"pagesize\" [matTooltip]=\"globalResource.tltPreviousPage\" (onclick)=\"onPrevHandler($event)\" [disabled]=\"currentPageInternal === 1\"\r\n      iconname=\"arrow_back_ios\"></dxc-claims-button>\r\n    <span style=\"font-size: 12px;\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-claims-button class=\"pagesize\" [matTooltip]=\"globalResource.tltnextPage\" (onclick)=\"onNextHandler($event)\" [disabled]=\"currentPageInternal === totalPages\"\r\n      iconname=\"navigate_next\"></dxc-claims-button>\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n    <dxc-claims-button class=\"pagesize\" [matTooltip]=\"globalResource.tltLastPage\" (onclick)=\"onLastHandler($event)\" [disabled]=\"currentPageInternal === totalPages\"\r\n      iconname=\"last_page\"></dxc-claims-button>\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\"\r\n      style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n  </div>\r\n</div>\r\n",
                    styles: ["dxc-button::ng-deep .mat-flat-button{box-shadow:none!important;background:0 0!important;padding:0!important}.pagesize{margin-left:2px;margin-right:2px;width:22px}"]
                }] }
    ];
    /** @nocollapse */
    PaginatorComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService }
    ]; };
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
    PaginatorComponent.prototype.globalResource;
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
    /**
     * @type {?}
     * @private
     */
    PaginatorComponent.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdG9yLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvcGFnaW5hdG9yL3BhZ2luYXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDOUYsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUV2QztJQXlDRSw0QkFBb0IsTUFBaUM7UUFBakMsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUE3QjNDLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMxRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFHcEUsaUJBQVksR0FBRyxFQUFFLElBQUksRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFNBQVMsRUFBRSxDQUFDO1FBQ3JELGdCQUFXLEdBQUcsK0JBQStCLENBQUM7UUFDOUMsZUFBVSxHQUFHLDJCQUEyQixDQUFDO1FBQ3pDLGVBQVUsR0FBRyx1QkFBdUIsQ0FBQztRQUNyQyxlQUFVLEdBQUcsMkJBQTJCLENBQUM7UUFPekMsY0FBUyxHQUFHLEtBQUssQ0FBQztRQUNsQixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUVqQixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxDQUFDO1lBQ2QsWUFBWSxFQUFFLENBQUM7WUFDZixVQUFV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QUFJLENBQUMsZUFBZSxHQUFHLENBQUMsR0FBRyxLQUFLLENBQUMsWUFBWSxHQUFHLEtBQUssQ0FBQyxVQUFVO2dCQUNyRixDQUFDLENBQUMsS0FBSyxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLGVBQWUsR0FBRyxDQUFDLEdBQUcsS0FBSyxDQUFDLFlBQVksQ0FBQztTQUN0RTtJQUNILENBQUM7O2dCQXRIRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHNCQUFzQjtvQkFDaEMsdTNFQUF5Qzs7aUJBRTFDOzs7O2dCQVJRLHlCQUF5Qjs7OzhCQVcvQixLQUFLOytCQUNMLEtBQUs7NkJBQ0wsS0FBSztvQ0FDTCxLQUFLO2dDQUVMLE1BQU07K0JBQ04sTUFBTTsrQkFDTixNQUFNOytCQUNOLE1BQU07O0lBd0dULHlCQUFDO0NBQUEsQUF2SEQsSUF1SEM7U0FsSFksa0JBQWtCOzs7SUFFN0IseUNBQTZCOztJQUM3QiwwQ0FBOEI7O0lBQzlCLHdDQUE0Qjs7SUFDNUIsK0NBQTBDOztJQUUxQywyQ0FBcUU7O0lBQ3JFLDBDQUFvRTs7SUFDcEUsMENBQW9FOztJQUNwRSwwQ0FBb0U7O0lBRXBFLDRDQUEwQzs7SUFDMUMsMENBQXFEOztJQUNyRCx5Q0FBOEM7O0lBQzlDLHdDQUF5Qzs7SUFDekMsd0NBQXFDOztJQUNyQyx3Q0FBeUM7O0lBRXpDLHdDQUFtQjs7SUFDbkIsaURBQTRCOztJQUM1Qiw2Q0FBd0I7O0lBQ3hCLDZDQUF3Qjs7SUFFeEIsdUNBQWtCOztJQUNsQixzQ0FBaUI7O0lBQ2pCLHNDQUFpQjs7SUFDakIsc0NBQWlCOztJQUVqQiwyQ0FLRzs7Ozs7SUFFUyxvQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1wYWdpbmF0b3InLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9wYWdpbmF0b3IuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3BhZ2luYXRvci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBQYWdpbmF0b3JDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG5cclxuICBASW5wdXQoKSBjdXJyZW50UGFnZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIGl0ZW1zUGVyUGFnZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHRvdGFsSXRlbXM6IG51bWJlcjtcclxuICBASW5wdXQoKSBwYWdpbmF0aW9uQWN0aW9uczogQXJyYXk8c3RyaW5nPjtcclxuXHJcbiAgQE91dHB1dCgpIGZpcnN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIG5leHRGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHJldkZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBsYXN0RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIGJ1dHRvbk1hcmdpbiA9IHsgbGVmdDogJ3h4c21hbGwnLCByaWdodDogJ3h4c21hbGwnIH07XHJcbiAgZmlyc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9wcmV2aW91c1BhZ2Uuc3ZnXCI7XHJcbiAgcHJldkltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL3ByZXZpb3VzLnN2Z1wiO1xyXG4gIG5leHRJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0LnN2Z1wiO1xyXG4gIGxhc3RJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0UGFnZS5zdmdcIjtcclxuXHJcbiAgdG90YWxQYWdlczogbnVtYmVyO1xyXG4gIGN1cnJlbnRQYWdlSW50ZXJuYWw6IG51bWJlcjtcclxuICBtaW5JdGVtc1BlclBhZ2U6IG51bWJlcjtcclxuICBtYXhJdGVtc1BlclBhZ2U6IG51bWJlcjtcclxuXHJcbiAgc2hvd0ZpcnN0ID0gZmFsc2U7XHJcbiAgc2hvd0xhc3QgPSBmYWxzZTtcclxuICBzaG93TmV4dCA9IGZhbHNlO1xyXG4gIHNob3dQcmV2ID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgY3VycmVudFBhZ2U6IDEsXHJcbiAgICBpdGVtc1BlclBhZ2U6IDUsXHJcbiAgICB0b3RhbEl0ZW1zOiAxLFxyXG4gICAgcGFnaW5hdGlvbkFjdGlvbnM6IDAsXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gMTtcclxuICAgIHRoaXMuaXRlbXNQZXJQYWdlID0gNTtcclxuICAgIHRoaXMudG90YWxJdGVtcyA9IDE7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5jYWxjdWxhdGVJbnRlcm5hbFZhbHVlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgICB0aGlzLnNldEJ1dHRvblZpc2liaWxpdHkodGhpcy5wYWdpbmF0aW9uQWN0aW9ucyk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkZpcnN0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jdXJyZW50UGFnZSA9IDE7XHJcbiAgICB0aGlzLmZpcnN0RnVuY3Rpb24uZW1pdCh0aGlzLmN1cnJlbnRQYWdlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbk5leHRIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gK3RoaXMuY3VycmVudFBhZ2UgKyAxO1xyXG4gICAgdGhpcy5uZXh0RnVuY3Rpb24uZW1pdCh0aGlzLmN1cnJlbnRQYWdlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblByZXZIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gK3RoaXMuY3VycmVudFBhZ2UgLSAxO1xyXG4gICAgdGhpcy5wcmV2RnVuY3Rpb24uZW1pdCh0aGlzLmN1cnJlbnRQYWdlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkxhc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gdGhpcy50b3RhbFBhZ2VzO1xyXG4gICAgdGhpcy5sYXN0RnVuY3Rpb24uZW1pdCh0aGlzLmN1cnJlbnRQYWdlKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0QnV0dG9uVmlzaWJpbGl0eShwYWdpbmF0aW9uQWN0aW9uczogQXJyYXk8c3RyaW5nPikge1xyXG4gICAgaWYgKHBhZ2luYXRpb25BY3Rpb25zKSB7XHJcbiAgICAgIHBhZ2luYXRpb25BY3Rpb25zLmZvckVhY2goaXRlbSA9PiB7XHJcbiAgICAgICAgc3dpdGNoIChpdGVtKSB7XHJcbiAgICAgICAgICBjYXNlICdmaXJzdCc6IHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICduZXh0JzogdGhpcy5zaG93TmV4dCA9IHRydWU7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAncHJldic6IHRoaXMuc2hvd1ByZXYgPSB0cnVlO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ2xhc3QnOiB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfTtcclxuICAgICAgfSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNob3dGaXJzdCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd05leHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TGFzdCA9IHRydWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGN1bGF0ZUludGVybmFsVmFsdWVzKGlucHV0OiBhbnkpIHtcclxuICAgIGlmIChpbnB1dC5pdGVtc1BlclBhZ2UgPT0gMCAmJiBpbnB1dC50b3RhbEl0ZW1zID09IDApIHtcclxuICAgICAgdGhpcy50b3RhbFBhZ2VzID0gMTtcclxuICAgICAgdGhpcy5jdXJyZW50UGFnZUludGVybmFsID0gMTtcclxuICAgICAgdGhpcy5taW5JdGVtc1BlclBhZ2UgPSAwO1xyXG4gICAgICB0aGlzLm1heEl0ZW1zUGVyUGFnZSA9IDA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnRvdGFsUGFnZXMgPSBNYXRoLmNlaWwoaW5wdXQudG90YWxJdGVtcyAvIGlucHV0Lml0ZW1zUGVyUGFnZSk7XHJcbiAgICAgIHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA9IGlucHV0LmN1cnJlbnRQYWdlID09PSAtMSA/IGlucHV0LnRvdGFsUGFnZXMgOiBpbnB1dC5jdXJyZW50UGFnZTtcclxuICAgICAgdGhpcy5taW5JdGVtc1BlclBhZ2UgPSB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgPT09IDEgP1xyXG4gICAgICAgIHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA6ICh0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgLSAxKSAqIGlucHV0Lml0ZW1zUGVyUGFnZSArIDE7XHJcbiAgICAgIHRoaXMubWF4SXRlbXNQZXJQYWdlID0gdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlID4gaW5wdXQudG90YWxJdGVtc1xyXG4gICAgICAgID8gaW5wdXQudG90YWxJdGVtcyA6IHRoaXMubWluSXRlbXNQZXJQYWdlIC0gMSArIGlucHV0Lml0ZW1zUGVyUGFnZTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19