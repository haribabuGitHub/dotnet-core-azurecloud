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
                selector: 'dxc-claims-spinner',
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYXNzdXJlc3Bpbm5lci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2Fzc3VyZXNwaW5uZXIvYXNzdXJlc3Bpbm5lci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBbUQsTUFBTSxlQUFlLENBQUM7QUFFMUcsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBU3RFLE1BQU0sT0FBTyxzQkFBc0I7Ozs7SUFZakMsWUFDVSxhQUE0QjtRQUE1QixrQkFBYSxHQUFiLGFBQWEsQ0FBZTtRQVp0QyxTQUFJLEdBQUcsS0FBSyxDQUFDO1FBQ2IsU0FBSSxHQUFHLGVBQWUsQ0FBQztRQUNkLFVBQUssR0FBRyxPQUFPLENBQUM7UUFHaEIsY0FBUyxHQUFHLEtBQUssQ0FBQztRQUVsQixTQUFJLEdBQUcsT0FBTyxDQUFDO0lBTXBCLENBQUM7Ozs7SUFDTCxRQUFRO1FBQ04sSUFBSSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUMsYUFBYSxDQUFDLFdBQVc7YUFDL0MsU0FBUzs7OztRQUFDLENBQUMsS0FBa0IsRUFBRSxFQUFFO1lBQ2hDLElBQUksQ0FBQyxJQUFJLEdBQUcsS0FBSyxDQUFDLElBQUksQ0FBQztZQUN2Qiw4Q0FBOEM7UUFDaEQsQ0FBQyxFQUFDLENBQUM7SUFDUCxDQUFDOzs7WUEzQkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxvQkFBb0I7Z0JBQzlCLHNSQUE2Qzs7YUFHOUM7Ozs7WUFSUSxhQUFhOzs7b0JBWW5CLEtBQUs7b0JBQ0wsS0FBSztvQkFDTCxLQUFLO3dCQUNMLEtBQUs7c0JBQ0wsS0FBSzttQkFDTCxLQUFLO3FCQUNMLEtBQUs7Ozs7SUFSTixzQ0FBYTs7SUFDYixzQ0FBdUI7O0lBQ3ZCLHVDQUF5Qjs7SUFDekIsdUNBQXVCOztJQUN2Qix1Q0FBdUI7O0lBQ3ZCLDJDQUEyQjs7SUFDM0IseUNBQTBCOztJQUMxQixzQ0FBd0I7O0lBQ3hCLHdDQUFxQjs7Ozs7SUFFckIsOENBQW1DOzs7OztJQUVqQywrQ0FBb0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFN1YnNjcmlwdGlvbiB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvc3Bpbm5lci9sb2FkZXIuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclN0YXRlIH0gZnJvbSAnLi9zcGlubmVyLmludGVyZmFjZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtc3Bpbm5lcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2Fzc3VyZXNwaW5uZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2Fzc3VyZXNwaW5uZXIuY29tcG9uZW50LnNjc3MnXVxyXG4gIC8vIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVzcGlubmVyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBzaG93ID0gZmFsc2U7XHJcbiAgdHlwZSA9ICdpbmRldGVybWluYXRlJztcclxuICBASW5wdXQoKSB0aGVtZSA9ICdsaWdodCc7XHJcbiAgQElucHV0KCkgdmFsdWU6IG51bWJlcjtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHNob3dWYWx1ZSA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIG92ZXJsYXk6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbW9kZSA9ICdsYXJnZSc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcblxyXG4gIHByaXZhdGUgc3Vic2NyaXB0aW9uOiBTdWJzY3JpcHRpb247XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGxvYWRlclNlcnZpY2U6IExvYWRlclNlcnZpY2VcclxuICApIHsgfVxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5zdWJzY3JpcHRpb24gPSB0aGlzLmxvYWRlclNlcnZpY2UubG9hZGVyU3RhdGVcclxuICAgICAgLnN1YnNjcmliZSgoc3RhdGU6IExvYWRlclN0YXRlKSA9PiB7XHJcbiAgICAgICAgdGhpcy5zaG93ID0gc3RhdGUuc2hvdztcclxuICAgICAgICAvLyAgICAgdGhpcy5jaGFuZ2VEZXRlY3Rpb25SZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuICAvLyBuZ09uRGVzdHJveSgpIHtcclxuICAvLyAgIHRoaXMuY2hhbmdlRGV0ZWN0aW9uUmVmLmRldGFjaCgpO1xyXG4gIC8vICAgdGhpcy5zdWJzY3JpcHRpb24udW5zdWJzY3JpYmUoKTtcclxuICAvLyB9XHJcbn1cclxuIl19