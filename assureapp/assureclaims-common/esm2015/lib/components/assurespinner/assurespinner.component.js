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
                template: "<div [hidden]=\"!show\" class=\"spinner-wrapper\">\n  <dxc-spinner class=\"marginspinner\" [overlay]=\"overlay\" [theme]=\"theme\" [value]=\"value\" [margin]=\"margin\" [label]=\"label\"\n    [showValue]=\"showValue\" [mode]=\"mode\"></dxc-spinner>\n</div>\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYXNzdXJlc3Bpbm5lci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYXNzdXJlc3Bpbm5lci9hc3N1cmVzcGlubmVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFtRCxNQUFNLGVBQWUsQ0FBQztBQUUxRyxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFTdEUsTUFBTSxPQUFPLHNCQUFzQjs7OztJQVlqQyxZQUNVLGFBQTRCO1FBQTVCLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBWnRDLFNBQUksR0FBRyxLQUFLLENBQUM7UUFDYixTQUFJLEdBQUcsZUFBZSxDQUFDO1FBQ2QsVUFBSyxHQUFHLE9BQU8sQ0FBQztRQUdoQixjQUFTLEdBQUcsS0FBSyxDQUFDO1FBRWxCLFNBQUksR0FBRyxPQUFPLENBQUM7SUFNcEIsQ0FBQzs7OztJQUNMLFFBQVE7UUFDTixJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsV0FBVzthQUMvQyxTQUFTOzs7O1FBQUMsQ0FBQyxLQUFrQixFQUFFLEVBQUU7WUFDaEMsSUFBSSxDQUFDLElBQUksR0FBRyxLQUFLLENBQUMsSUFBSSxDQUFDO1lBQ3ZCLDhDQUE4QztRQUNoRCxDQUFDLEVBQUMsQ0FBQztJQUNQLENBQUM7OztZQTNCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLDZCQUE2QjtnQkFDdkMsOFFBQTZDOzthQUc5Qzs7OztZQVJRLGFBQWE7OztvQkFZbkIsS0FBSztvQkFDTCxLQUFLO29CQUNMLEtBQUs7d0JBQ0wsS0FBSztzQkFDTCxLQUFLO21CQUNMLEtBQUs7cUJBQ0wsS0FBSzs7OztJQVJOLHNDQUFhOztJQUNiLHNDQUF1Qjs7SUFDdkIsdUNBQXlCOztJQUN6Qix1Q0FBdUI7O0lBQ3ZCLHVDQUF1Qjs7SUFDdkIsMkNBQTJCOztJQUMzQix5Q0FBMEI7O0lBQzFCLHNDQUF3Qjs7SUFDeEIsd0NBQXFCOzs7OztJQUVyQiw4Q0FBbUM7Ozs7O0lBRWpDLCtDQUFvQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IFN1YnNjcmlwdGlvbiB9IGZyb20gJ3J4anMnO1xuaW1wb3J0IHsgTG9hZGVyU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UnO1xuaW1wb3J0IHsgTG9hZGVyU3RhdGUgfSBmcm9tICcuL3NwaW5uZXIuaW50ZXJmYWNlJztcblxuQENvbXBvbmVudCh7XG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1zcGlubmVyJyxcbiAgdGVtcGxhdGVVcmw6ICcuL2Fzc3VyZXNwaW5uZXIuY29tcG9uZW50Lmh0bWwnLFxuICBzdHlsZVVybHM6IFsnLi9hc3N1cmVzcGlubmVyLmNvbXBvbmVudC5zY3NzJ11cbiAgLy8gY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcbn0pXG5leHBvcnQgY2xhc3MgQXNzdXJlc3Bpbm5lckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XG4gIHNob3cgPSBmYWxzZTtcbiAgdHlwZSA9ICdpbmRldGVybWluYXRlJztcbiAgQElucHV0KCkgdGhlbWUgPSAnbGlnaHQnO1xuICBASW5wdXQoKSB2YWx1ZTogbnVtYmVyO1xuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xuICBASW5wdXQoKSBzaG93VmFsdWUgPSBmYWxzZTtcbiAgQElucHV0KCkgb3ZlcmxheTogYm9vbGVhbjtcbiAgQElucHV0KCkgbW9kZSA9ICdsYXJnZSc7XG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xuXG4gIHByaXZhdGUgc3Vic2NyaXB0aW9uOiBTdWJzY3JpcHRpb247XG4gIGNvbnN0cnVjdG9yKFxuICAgIHByaXZhdGUgbG9hZGVyU2VydmljZTogTG9hZGVyU2VydmljZVxuICApIHsgfVxuICBuZ09uSW5pdCgpIHtcbiAgICB0aGlzLnN1YnNjcmlwdGlvbiA9IHRoaXMubG9hZGVyU2VydmljZS5sb2FkZXJTdGF0ZVxuICAgICAgLnN1YnNjcmliZSgoc3RhdGU6IExvYWRlclN0YXRlKSA9PiB7XG4gICAgICAgIHRoaXMuc2hvdyA9IHN0YXRlLnNob3c7XG4gICAgICAgIC8vICAgICB0aGlzLmNoYW5nZURldGVjdGlvblJlZi5tYXJrRm9yQ2hlY2soKTtcbiAgICAgIH0pO1xuICB9XG4gIC8vIG5nT25EZXN0cm95KCkge1xuICAvLyAgIHRoaXMuY2hhbmdlRGV0ZWN0aW9uUmVmLmRldGFjaCgpO1xuICAvLyAgIHRoaXMuc3Vic2NyaXB0aW9uLnVuc3Vic2NyaWJlKCk7XG4gIC8vIH1cbn1cbiJdfQ==