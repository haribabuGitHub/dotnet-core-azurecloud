/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/paginator/paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
export class PaginatorComponent {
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
                template: "<div class=\"paginator-container\" style=\"display: flex;\">\r\n  <div class=\"labels-container\" >\r\n    <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"\r\n      style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n    <span style=\"font-size: 12px;\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\" [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\" style=\"margin-left: 2px; margin-right: 2px; width: 22px;\"></dxc-button>\r\n  </div>\r\n</div>\r\n",
                styles: ["dxc-button::ng-deep .mat-flat-button{box-shadow:none!important;background:0 0!important;padding:0!important}"]
            }] }
];
/** @nocollapse */
PaginatorComponent.ctorParameters = () => [];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdG9yLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9wYWdpbmF0b3IvcGFnaW5hdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQzlGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFPdkMsTUFBTSxPQUFPLGtCQUFrQjtJQW1DN0I7UUE1QlUsa0JBQWEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMzRCxpQkFBWSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFELGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDMUQsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUVwRSxpQkFBWSxHQUFHLEVBQUUsSUFBSSxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsU0FBUyxFQUFFLENBQUM7UUFDckQsZ0JBQVcsR0FBRywrQkFBK0IsQ0FBQztRQUM5QyxlQUFVLEdBQUcsMkJBQTJCLENBQUM7UUFDekMsZUFBVSxHQUFHLHVCQUF1QixDQUFDO1FBQ3JDLGVBQVUsR0FBRywyQkFBMkIsQ0FBQztRQU96QyxjQUFTLEdBQUcsS0FBSyxDQUFDO1FBQ2xCLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNqQixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBRWpCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsV0FBVyxFQUFFLENBQUM7WUFDZCxZQUFZLEVBQUUsQ0FBQztZQUNmLFVBQVUsRUFBRSxDQUFDO1lBQ2IsaUJBQWlCLEVBQUUsQ0FBQztTQUNyQixDQUFDLENBQUM7UUFHRCxJQUFJLENBQUMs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cEUsMENBQXFEOztJQUNyRCx5Q0FBOEM7O0lBQzlDLHdDQUF5Qzs7SUFDekMsd0NBQXFDOztJQUNyQyx3Q0FBeUM7O0lBRXpDLHdDQUFtQjs7SUFDbkIsaURBQTRCOztJQUM1Qiw2Q0FBd0I7O0lBQ3hCLDZDQUF3Qjs7SUFFeEIsdUNBQWtCOztJQUNsQixzQ0FBaUI7O0lBQ2pCLHNDQUFpQjs7SUFDakIsc0NBQWlCOztJQUVqQiwyQ0FLRyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xuXG5AQ29tcG9uZW50KHtcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXBhZ2luYXRvcicsXG4gIHRlbXBsYXRlVXJsOiAnLi9wYWdpbmF0b3IuY29tcG9uZW50Lmh0bWwnLFxuICBzdHlsZVVybHM6IFsnLi9wYWdpbmF0b3IuY29tcG9uZW50LnNjc3MnXVxufSlcbmV4cG9ydCBjbGFzcyBQYWdpbmF0b3JDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xuXG4gIEBJbnB1dCgpIGN1cnJlbnRQYWdlOiBudW1iZXI7XG4gIEBJbnB1dCgpIGl0ZW1zUGVyUGFnZTogbnVtYmVyO1xuICBASW5wdXQoKSB0b3RhbEl0ZW1zOiBudW1iZXI7XG4gIEBJbnB1dCgpIHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+O1xuXG4gIEBPdXRwdXQoKSBmaXJzdEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xuICBAT3V0cHV0KCkgbmV4dEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xuICBAT3V0cHV0KCkgcHJldkZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xuICBAT3V0cHV0KCkgbGFzdEZ1bmN0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xuXG4gIGJ1dHRvbk1hcmdpbiA9IHsgbGVmdDogJ3h4c21hbGwnLCByaWdodDogJ3h4c21hbGwnIH07XG4gIGZpcnN0SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvcHJldmlvdXNQYWdlLnN2Z1wiO1xuICBwcmV2SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvcHJldmlvdXMuc3ZnXCI7XG4gIG5leHRJbWdTcmMgPSBcIi4uLy4uL2Fzc2V0cy9uZXh0LnN2Z1wiO1xuICBsYXN0SW1nU3JjID0gXCIuLi8uLi9hc3NldHMvbmV4dFBhZ2Uuc3ZnXCI7XG5cbiAgdG90YWxQYWdlczogbnVtYmVyO1xuICBjdXJyZW50UGFnZUludGVybmFsOiBudW1iZXI7XG4gIG1pbkl0ZW1zUGVyUGFnZTogbnVtYmVyO1xuICBtYXhJdGVtc1BlclBhZ2U6IG51bWJlcjtcblxuICBzaG93Rmlyc3QgPSBmYWxzZTtcbiAgc2hvd0xhc3QgPSBmYWxzZTtcbiAgc2hvd05leHQgPSBmYWxzZTtcbiAgc2hvd1ByZXYgPSBmYWxzZTtcblxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcbiAgICBjdXJyZW50UGFnZTogMSxcbiAgICBpdGVtc1BlclBhZ2U6IDUsXG4gICAgdG90YWxJdGVtczogMSxcbiAgICBwYWdpbmF0aW9uQWN0aW9uczogMCxcbiAgfSk7XG5cbiAgY29uc3RydWN0b3IoKSB7XG4gICAgdGhpcy5jdXJyZW50UGFnZSA9IDE7XG4gICAgdGhpcy5pdGVtc1BlclBhZ2UgPSA1O1xuICAgIHRoaXMudG90YWxJdGVtcyA9IDE7XG4gIH1cblxuICBuZ09uSW5pdCgpIHtcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcbiAgICB0aGlzLnNldEJ1dHRvblZpc2liaWxpdHkodGhpcy5wYWdpbmF0aW9uQWN0aW9ucyk7XG4gIH1cblxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcbiAgICAgIHJldHVybiByZXN1bHQ7XG4gICAgfSwge30pO1xuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcbiAgICB0aGlzLmNhbGN1bGF0ZUludGVybmFsVmFsdWVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcbiAgfVxuXG4gIHB1YmxpYyBvbkZpcnN0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xuICAgIHRoaXMuY3VycmVudFBhZ2UgPSAxO1xuICAgIHRoaXMuZmlyc3RGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xuICB9XG5cbiAgcHVibGljIG9uTmV4dEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLmN1cnJlbnRQYWdlID0gK3RoaXMuY3VycmVudFBhZ2UgKyAxO1xuICAgIHRoaXMubmV4dEZ1bmN0aW9uLmVtaXQodGhpcy5jdXJyZW50UGFnZSk7XG4gIH1cblxuICBwdWJsaWMgb25QcmV2SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xuICAgIHRoaXMuY3VycmVudFBhZ2UgPSArdGhpcy5jdXJyZW50UGFnZSAtIDE7XG4gICAgdGhpcy5wcmV2RnVuY3Rpb24uZW1pdCh0aGlzLmN1cnJlbnRQYWdlKTtcbiAgfVxuXG4gIHB1YmxpYyBvbkxhc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XG4gICAgdGhpcy5jdXJyZW50UGFnZSA9IHRoaXMudG90YWxQYWdlcztcbiAgICB0aGlzLmxhc3RGdW5jdGlvbi5lbWl0KHRoaXMuY3VycmVudFBhZ2UpO1xuICB9XG5cbiAgcHJpdmF0ZSBzZXRCdXR0b25WaXNpYmlsaXR5KHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+KSB7XG4gICAgaWYgKHBhZ2luYXRpb25BY3Rpb25zKSB7XG4gICAgICBwYWdpbmF0aW9uQWN0aW9ucy5mb3JFYWNoKGl0ZW0gPT4ge1xuICAgICAgICBzd2l0Y2ggKGl0ZW0pIHtcbiAgICAgICAgICBjYXNlICdmaXJzdCc6IHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcbiAgICAgICAgICAgIGJyZWFrO1xuICAgICAgICAgIGNhc2UgJ25leHQnOiB0aGlzLnNob3dOZXh0ID0gdHJ1ZTtcbiAgICAgICAgICAgIGJyZWFrO1xuICAgICAgICAgIGNhc2UgJ3ByZXYnOiB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcbiAgICAgICAgICAgIGJyZWFrO1xuICAgICAgICAgIGNhc2UgJ2xhc3QnOiB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcbiAgICAgICAgICAgIGJyZWFrO1xuICAgICAgICB9O1xuICAgICAgfSk7XG4gICAgfSBlbHNlIHtcbiAgICAgIHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcbiAgICAgIHRoaXMuc2hvd05leHQgPSB0cnVlO1xuICAgICAgdGhpcy5zaG93UHJldiA9IHRydWU7XG4gICAgICB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcbiAgICB9XG4gIH1cblxuICBwcml2YXRlIGNhbGN1bGF0ZUludGVybmFsVmFsdWVzKGlucHV0OiBhbnkpIHtcbiAgICB0aGlzLnRvdGFsUGFnZXMgPSBNYXRoLmNlaWwoaW5wdXQudG90YWxJdGVtcyAvIGlucHV0Lml0ZW1zUGVyUGFnZSk7XG4gICAgdGhpcy5jdXJyZW50UGFnZUludGVybmFsID0gaW5wdXQuY3VycmVudFBhZ2UgPT09IC0xID8gaW5wdXQudG90YWxQYWdlcyA6IGlucHV0LmN1cnJlbnRQYWdlO1xuICAgIHRoaXMubWluSXRlbXNQZXJQYWdlID0gdGhpcy5jdXJyZW50UGFnZUludGVybmFsID09PSAxID8gdGhpcy5jdXJyZW50UGFnZUludGVybmFsIDogKHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCAtIDEpICogaW5wdXQuaXRlbXNQZXJQYWdlICsgMTtcbiAgICB0aGlzLm1heEl0ZW1zUGVyUGFnZSA9IHRoaXMubWluSXRlbXNQZXJQYWdlIC0gMSArIGlucHV0Lml0ZW1zUGVyUGFnZSA+IGlucHV0LnRvdGFsSXRlbXMgPyBpbnB1dC50b3RhbEl0ZW1zIDogdGhpcy5taW5JdGVtc1BlclBhZ2UgLSAxICsgaW5wdXQuaXRlbXNQZXJQYWdlO1xuICB9XG59XG4iXX0=