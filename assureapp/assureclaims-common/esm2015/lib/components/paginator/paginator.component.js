/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/paginator/paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
export class PaginatorComponent {
    /**
     * @param {?} config
     */
    constructor(config) {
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
    ngOnInit() {
        this.globalResource = this.config.configservice.Resource;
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
        this.currentPage = 1;
        this.firstFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onNextHandler($event) {
        this.currentPage = +this.currentPage + 1;
        this.nextFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onPrevHandler($event) {
        this.currentPage = +this.currentPage - 1;
        this.prevFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onLastHandler($event) {
        this.currentPage = this.totalPages;
        this.lastFunction.emit(this.currentPage);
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
PaginatorComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-paginator',
                template: "<div class=\"paginator-container\" style=\"display: flex;\">\r\n  <div class=\"labels-container\">\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"\r\n      style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n    <assureclaims-common-button class=\"pagesize\" (onclick)=\"onFirstHandler($event)\" [disabled]=\"currentPageInternal === 1\"\r\n      iconname=\"first_page\"></assureclaims-common-button>\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n    <assureclaims-common-button class=\"pagesize\" (onclick)=\"onPrevHandler($event)\" [disabled]=\"currentPageInternal === 1\"\r\n      iconname=\"arrow_back_ios\"></assureclaims-common-button>\r\n    <span style=\"font-size: 12px;\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <assureclaims-common-button class=\"pagesize\" (onclick)=\"onNextHandler($event)\" [disabled]=\"currentPageInternal === totalPages\"\r\n      iconname=\"navigate_next\"></assureclaims-common-button>\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n    <assureclaims-common-button class=\"pagesize\" (onclick)=\"onLastHandler($event)\" [disabled]=\"currentPageInternal === totalPages\"\r\n      iconname=\"last_page\"></assureclaims-common-button>\r\n    <!-- <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\"\r\n      style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button> -->\r\n  </div>\r\n</div>\r\n",
                styles: ["dxc-button::ng-deep .mat-flat-button{box-shadow:none!important;background:0 0!important;padding:0!important}.pagesize{margin-left:2px;margin-right:2px;width:22px}"]
            }] }
];
/** @nocollapse */
PaginatorComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdG9yLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9wYWdpbmF0b3IvcGFnaW5hdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQzlGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFPdkMsTUFBTSxPQUFPLGtCQUFrQjs7OztJQW9DN0IsWUFBb0IsTUFBaUM7UUFBakMsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUE3QjNDLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMxRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFHcEUsaUJBQVksR0FBRyxFQUFFLElBQUksRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFNBQVMsRUFBRSxDQUFDO1FBQ3JELGdCQUFXLEdBQUcsK0JBQStCLENBQUM7UUFDOUMsZUFBVSxHQUFHLDJCQUEyQixDQUFDO1FBQ3pDLGVBQVUsR0FBRyx1QkFBdUIsQ0FBQztRQUNyQyxlQUFVLEdBQUcsMkJBQTJCLENBQUM7UUFPekMsY0FBUyxHQUFHLEtBQUssQ0FBQztRQUNsQixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUVqQixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxDQUFDO1lBQ2Qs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TCxLQUFLOzRCQUVMLE1BQU07MkJBQ04sTUFBTTsyQkFDTixNQUFNOzJCQUNOLE1BQU07Ozs7SUFSUCx5Q0FBNkI7O0lBQzdCLDBDQUE4Qjs7SUFDOUIsd0NBQTRCOztJQUM1QiwrQ0FBMEM7O0lBRTFDLDJDQUFxRTs7SUFDckUsMENBQW9FOztJQUNwRSwwQ0FBb0U7O0lBQ3BFLDBDQUFvRTs7SUFFcEUsNENBQTBDOztJQUMxQywwQ0FBcUQ7O0lBQ3JELHlDQUE4Qzs7SUFDOUMsd0NBQXlDOztJQUN6Qyx3Q0FBcUM7O0lBQ3JDLHdDQUF5Qzs7SUFFekMsd0NBQW1COztJQUNuQixpREFBNEI7O0lBQzVCLDZDQUF3Qjs7SUFDeEIsNkNBQXdCOztJQUV4Qix1Q0FBa0I7O0lBQ2xCLHNDQUFpQjs7SUFDakIsc0NBQWlCOztJQUNqQixzQ0FBaUI7O0lBRWpCLDJDQUtHOzs7OztJQUVTLG9DQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXBhZ2luYXRvcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3BhZ2luYXRvci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vcGFnaW5hdG9yLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFBhZ2luYXRvckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpIGN1cnJlbnRQYWdlOiBudW1iZXI7XHJcbiAgQElucHV0KCkgaXRlbXNQZXJQYWdlOiBudW1iZXI7XHJcbiAgQElucHV0KCkgdG90YWxJdGVtczogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+O1xyXG5cclxuICBAT3V0cHV0KCkgZmlyc3RGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgbmV4dEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwcmV2RnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGxhc3RGdW5jdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgYnV0dG9uTWFyZ2luID0geyBsZWZ0OiAneHhzbWFsbCcsIHJpZ2h0OiAneHhzbWFsbCcgfTtcclxuICBmaXJzdEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL3ByZXZpb3VzUGFnZS5zdmdcIjtcclxuICBwcmV2SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvcHJldmlvdXMuc3ZnXCI7XHJcbiAgbmV4dEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL25leHQuc3ZnXCI7XHJcbiAgbGFzdEltZ1NyYyA9IFwiLi4vLi4vYXNzZXRzL25leHRQYWdlLnN2Z1wiO1xyXG5cclxuICB0b3RhbFBhZ2VzOiBudW1iZXI7XHJcbiAgY3VycmVudFBhZ2VJbnRlcm5hbDogbnVtYmVyO1xyXG4gIG1pbkl0ZW1zUGVyUGFnZTogbnVtYmVyO1xyXG4gIG1heEl0ZW1zUGVyUGFnZTogbnVtYmVyO1xyXG5cclxuICBzaG93Rmlyc3QgPSBmYWxzZTtcclxuICBzaG93TGFzdCA9IGZhbHNlO1xyXG4gIHNob3dOZXh0ID0gZmFsc2U7XHJcbiAgc2hvd1ByZXYgPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBjdXJyZW50UGFnZTogMSxcclxuICAgIGl0ZW1zUGVyUGFnZTogNSxcclxuICAgIHRvdGFsSXRlbXM6IDEsXHJcbiAgICBwYWdpbmF0aW9uQWN0aW9uczogMCxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSAxO1xyXG4gICAgdGhpcy5pdGVtc1BlclBhZ2UgPSA1O1xyXG4gICAgdGhpcy50b3RhbEl0ZW1zID0gMTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5nbG9iYWxSZXNvdXJjZSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2U7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICAgIHRoaXMuc2V0QnV0dG9uVmlzaWJpbGl0eSh0aGlzLnBhZ2luYXRpb25BY3Rpb25zKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uRmlyc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gMTtcclxuICAgIHRoaXMuZmlyc3RGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uTmV4dEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSArdGhpcy5jdXJyZW50UGFnZSArIDE7XHJcbiAgICB0aGlzLm5leHRGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uUHJldkhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSArdGhpcy5jdXJyZW50UGFnZSAtIDE7XHJcbiAgICB0aGlzLnByZXZGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uTGFzdEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSB0aGlzLnRvdGFsUGFnZXM7XHJcbiAgICB0aGlzLmxhc3RGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRCdXR0b25WaXNpYmlsaXR5KHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+KSB7XHJcbiAgICBpZiAocGFnaW5hdGlvbkFjdGlvbnMpIHtcclxuICAgICAgcGFnaW5hdGlvbkFjdGlvbnMuZm9yRWFjaChpdGVtID0+IHtcclxuICAgICAgICBzd2l0Y2ggKGl0ZW0pIHtcclxuICAgICAgICAgIGNhc2UgJ2ZpcnN0JzogdGhpcy5zaG93Rmlyc3QgPSB0cnVlO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ25leHQnOiB0aGlzLnNob3dOZXh0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICdwcmV2JzogdGhpcy5zaG93UHJldiA9IHRydWU7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbGFzdCc6IHRoaXMuc2hvd0xhc3QgPSB0cnVlO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9O1xyXG4gICAgICB9KTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TmV4dCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd1ByZXYgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXMoaW5wdXQ6IGFueSkge1xyXG4gICAgdGhpcy50b3RhbFBhZ2VzID0gTWF0aC5jZWlsKGlucHV0LnRvdGFsSXRlbXMgLyBpbnB1dC5pdGVtc1BlclBhZ2UpO1xyXG4gICAgdGhpcy5jdXJyZW50UGFnZUludGVybmFsID0gaW5wdXQuY3VycmVudFBhZ2UgPT09IC0xID8gaW5wdXQudG90YWxQYWdlcyA6IGlucHV0LmN1cnJlbnRQYWdlO1xyXG4gICAgdGhpcy5taW5JdGVtc1BlclBhZ2UgPSB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgPT09IDEgPyB0aGlzLmN1cnJlbnRQYWdlSW50ZXJuYWwgOiAodGhpcy5jdXJyZW50UGFnZUludGVybmFsIC0gMSkgKiBpbnB1dC5pdGVtc1BlclBhZ2UgKyAxO1xyXG4gICAgdGhpcy5tYXhJdGVtc1BlclBhZ2UgPSB0aGlzLm1pbkl0ZW1zUGVyUGFnZSAtIDEgKyBpbnB1dC5pdGVtc1BlclBhZ2UgPiBpbnB1dC50b3RhbEl0ZW1zID8gaW5wdXQudG90YWxJdGVtcyA6IHRoaXMubWluSXRlbXNQZXJQYWdlIC0gMSArIGlucHV0Lml0ZW1zUGVyUGFnZTtcclxuICB9XHJcbn1cclxuIl19