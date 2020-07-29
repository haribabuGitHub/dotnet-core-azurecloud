/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/assurespinner/assurespinner.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from '@angular/core';
import { LoaderService } from '../../services/spinner/loader.service';
export class AssurespinnerComponent {
    /**
     * @param {?} loaderService
     */
    constructor(loaderService) {
        this.loaderService = loaderService;
        this.show = false;
        this.type = 'indeterminate';
        this.theme = 'light';
        this.showValue = false;
        this.mode = 'large';
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.subscription = this.loaderService.loaderState
            .subscribe((/**
         * @param {?} state
         * @return {?}
         */
        (state) => {
            this.show = state.show;
            //     this.changeDetectionRef.markForCheck();
        }));
    }
}
AssurespinnerComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-spinner',
                template: "<div [hidden]=\"!show\" class=\"spinner-wrapper\">\r\n  <dxc-spinner class=\"marginspinner\" [overlay]=\"overlay\" [theme]=\"theme\" [value]=\"value\" [margin]=\"margin\" [label]=\"label\"\r\n    [showValue]=\"showValue\" [mode]=\"mode\"></dxc-spinner>\r\n</div>\r\n",
                styles: [".spinner-wrapper{text-align:center;-webkit-box-pack:center;justify-content:center;position:absolute;z-index:99999;width:99.9%;height:99.9%;background:rgba(153,153,153,.6)}.spinner-wrapper-preview{position:absolute;z-index:999999;top:3%;left:40%}.spinner>div{width:11px;height:11px;background-color:#2462b9;border-radius:100%;display:inline-block;-webkit-animation:1.4s ease-in-out infinite both sk-bouncedelay;animation:1.4s ease-in-out infinite both sk-bouncedelay}.marginspinner{margin-top:40vh}"]
            }] }
];
/** @nocollapse */
AssurespinnerComponent.ctorParameters = () => [
    { type: LoaderService }
];
AssurespinnerComponent.propDecorators = {
    theme: [{ type: Input }],
    value: [{ type: Input }],
    label: [{ type: Input }],
    showValue: [{ type: Input }],
    overlay: [{ type: Input }],
    mode: [{ type: Input }],
    margin: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    AssurespinnerComponent.prototype.show;
    /** @type {?} */
    AssurespinnerComponent.prototype.type;
    /** @type {?} */
    AssurespinnerComponent.prototype.theme;
    /** @type {?} */
    AssurespinnerComponent.prototype.value;
    /** @type {?} */
    AssurespinnerComponent.prototype.label;
    /** @type {?} */
    AssurespinnerComponent.prototype.showValue;
    /** @type {?} */
    AssurespinnerComponent.prototype.overlay;
    /** @type {?} */
    AssurespinnerComponent.prototype.mode;
    /** @type {?} */
    AssurespinnerComponent.prototype.margin;
    /**
     * @type {?}
     * @private
     */
    AssurespinnerComponent.prototype.subscription;
    /**
     * @type {?}
     * @private
     */
    AssurespinnerComponent.prototype.loaderService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYXNzdXJlc3Bpbm5lci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYXNzdXJlc3Bpbm5lci9hc3N1cmVzcGlubmVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFtRCxNQUFNLGVBQWUsQ0FBQztBQUUxRyxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFTdEUsTUFBTSxPQUFPLHNCQUFzQjs7OztJQVlqQyxZQUNVLGFBQTRCO1FBQTVCLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBWnRDLFNBQUksR0FBRyxLQUFLLENBQUM7UUFDYixTQUFJLEdBQUcsZUFBZSxDQUFDO1FBQ2QsVUFBSyxHQUFHLE9BQU8sQ0FBQztRQUdoQixjQUFTLEdBQUcsS0FBSyxDQUFDO1FBRWxCLFNBQUksR0FBRyxPQUFPLENBQUM7SUFNcEIsQ0FBQzs7OztJQUNMLFFBQVE7UUFDTixJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsV0FBVzthQUMvQyxTQUFTOzs7O1FBQUMsQ0FBQyxLQUFrQixFQUFFLEVBQUU7WUFDaEMsSUFBSSxDQUFDLElBQUksR0FBRyxLQUFLLENBQUMsSUFBSSxDQUFDO1lBQ3ZCLDhDQUE4QztRQUNoRCxDQUFDLEVBQUMsQ0FBQztJQUNQLENBQUM7OztZQTNCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLDZCQUE2QjtnQkFDdkMsc1JBQTZDOzthQUc5Qzs7OztZQVJRLGFBQWE7OztvQkFZbkIsS0FBSztvQkFDTCxLQUFLO29CQUNMLEtBQUs7d0JBQ0wsS0FBSztzQkFDTCxLQUFLO21CQUNMLEtBQUs7cUJBQ0wsS0FBSzs7OztJQVJOLHNDQUFhOztJQUNiLHNDQUF1Qjs7SUFDdkIsdUNBQXlCOztJQUN6Qix1Q0FBdUI7O0lBQ3ZCLHVDQUF1Qjs7SUFDdkIsMkNBQTJCOztJQUMzQix5Q0FBMEI7O0lBQzFCLHNDQUF3Qjs7SUFDeEIsd0NBQXFCOzs7OztJQUVyQiw4Q0FBbUM7Ozs7O0lBRWpDLCtDQUFvQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgU3Vic2NyaXB0aW9uIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTG9hZGVyU3RhdGUgfSBmcm9tICcuL3NwaW5uZXIuaW50ZXJmYWNlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1zcGlubmVyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vYXNzdXJlc3Bpbm5lci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vYXNzdXJlc3Bpbm5lci5jb21wb25lbnQuc2NzcyddXHJcbiAgLy8gY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcclxufSlcclxuZXhwb3J0IGNsYXNzIEFzc3VyZXNwaW5uZXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIHNob3cgPSBmYWxzZTtcclxuICB0eXBlID0gJ2luZGV0ZXJtaW5hdGUnO1xyXG4gIEBJbnB1dCgpIHRoZW1lID0gJ2xpZ2h0JztcclxuICBASW5wdXQoKSB2YWx1ZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgc2hvd1ZhbHVlID0gZmFsc2U7XHJcbiAgQElucHV0KCkgb3ZlcmxheTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtb2RlID0gJ2xhcmdlJztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgcHJpdmF0ZSBzdWJzY3JpcHRpb246IFN1YnNjcmlwdGlvbjtcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgbG9hZGVyU2VydmljZTogTG9hZGVyU2VydmljZVxyXG4gICkgeyB9XHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnN1YnNjcmlwdGlvbiA9IHRoaXMubG9hZGVyU2VydmljZS5sb2FkZXJTdGF0ZVxyXG4gICAgICAuc3Vic2NyaWJlKChzdGF0ZTogTG9hZGVyU3RhdGUpID0+IHtcclxuICAgICAgICB0aGlzLnNob3cgPSBzdGF0ZS5zaG93O1xyXG4gICAgICAgIC8vICAgICB0aGlzLmNoYW5nZURldGVjdGlvblJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgfSk7XHJcbiAgfVxyXG4gIC8vIG5nT25EZXN0cm95KCkge1xyXG4gIC8vICAgdGhpcy5jaGFuZ2VEZXRlY3Rpb25SZWYuZGV0YWNoKCk7XHJcbiAgLy8gICB0aGlzLnN1YnNjcmlwdGlvbi51bnN1YnNjcmliZSgpO1xyXG4gIC8vIH1cclxufVxyXG4iXX0=