/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/assurespinner/assurespinner.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from '@angular/core';
import { LoaderService } from '../../services/spinner/loader.service';
var AssurespinnerComponent = /** @class */ (function () {
    function AssurespinnerComponent(loaderService) {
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
    AssurespinnerComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        this.subscription = this.loaderService.loaderState
            .subscribe((/**
         * @param {?} state
         * @return {?}
         */
        function (state) {
            _this.show = state.show;
            //     this.changeDetectionRef.markForCheck();
        }));
    };
    AssurespinnerComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-spinner',
                    template: "<div [hidden]=\"!show\" class=\"spinner-wrapper\">\r\n  <dxc-spinner class=\"marginspinner\" [overlay]=\"overlay\" [theme]=\"theme\" [value]=\"value\" [margin]=\"margin\" [label]=\"label\"\r\n    [showValue]=\"showValue\" [mode]=\"mode\"></dxc-spinner>\r\n</div>\r\n",
                    styles: [".spinner-wrapper{text-align:center;-webkit-box-pack:center;justify-content:center;position:absolute;z-index:99999;width:99.9%;height:99.9%;background:rgba(153,153,153,.6)}.spinner-wrapper-preview{position:absolute;z-index:999999;top:3%;left:40%}.spinner>div{width:11px;height:11px;background-color:#2462b9;border-radius:100%;display:inline-block;-webkit-animation:1.4s ease-in-out infinite both sk-bouncedelay;animation:1.4s ease-in-out infinite both sk-bouncedelay}.marginspinner{margin-top:40vh}"]
                }] }
    ];
    /** @nocollapse */
    AssurespinnerComponent.ctorParameters = function () { return [
        { type: LoaderService }
    ]; };
    AssurespinnerComponent.propDecorators = {
        theme: [{ type: Input }],
        value: [{ type: Input }],
        label: [{ type: Input }],
        showValue: [{ type: Input }],
        overlay: [{ type: Input }],
        mode: [{ type: Input }],
        margin: [{ type: Input }]
    };
    return AssurespinnerComponent;
}());
export { AssurespinnerComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYXNzdXJlc3Bpbm5lci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYXNzdXJlc3Bpbm5lci9hc3N1cmVzcGlubmVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFtRCxNQUFNLGVBQWUsQ0FBQztBQUUxRyxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFHdEU7SUFrQkUsZ0NBQ1UsYUFBNEI7UUFBNUIsa0JBQWEsR0FBYixhQUFhLENBQWU7UUFadEMsU0FBSSxHQUFHLEtBQUssQ0FBQztRQUNiLFNBQUksR0FBRyxlQUFlLENBQUM7UUFDZCxVQUFLLEdBQUcsT0FBTyxDQUFDO1FBR2hCLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFFbEIsU0FBSSxHQUFHLE9BQU8sQ0FBQztJQU1wQixDQUFDOzs7O0lBQ0wseUNBQVE7OztJQUFSO1FBQUEsaUJBTUM7UUFMQyxJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsV0FBVzthQUMvQyxTQUFTOzs7O1FBQUMsVUFBQyxLQUFrQjtZQUM1QixLQUFJLENBQUMsSUFBSSxHQUFHLEtBQUssQ0FBQyxJQUFJLENBQUM7WUFDdkIsOENBQThDO1FBQ2hELENBQUMsRUFBQyxDQUFDO0lBQ1AsQ0FBQzs7Z0JBM0JGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsNkJBQTZCO29CQUN2QyxzUkFBNkM7O2lCQUc5Qzs7OztnQkFSUSxhQUFhOzs7d0JBWW5CLEtBQUs7d0JBQ0wsS0FBSzt3QkFDTCxLQUFLOzRCQUNMLEtBQUs7MEJBQ0wsS0FBSzt1QkFDTCxLQUFLO3lCQUNMLEtBQUs7O0lBaUJSLDZCQUFDO0NBQUEsQUFoQ0QsSUFnQ0M7U0ExQlksc0JBQXNCOzs7SUFDakMsc0NBQWE7O0lBQ2Isc0NBQXVCOztJQUN2Qix1Q0FBeUI7O0lBQ3pCLHVDQUF1Qjs7SUFDdkIsdUNBQXVCOztJQUN2QiwyQ0FBMkI7O0lBQzNCLHlDQUEwQjs7SUFDMUIsc0NBQXdCOztJQUN4Qix3Q0FBcUI7Ozs7O0lBRXJCLDhDQUFtQzs7Ozs7SUFFakMsK0NBQW9DIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiwgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBTdWJzY3JpcHRpb24gfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgTG9hZGVyU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTdGF0ZSB9IGZyb20gJy4vc3Bpbm5lci5pbnRlcmZhY2UnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXNwaW5uZXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9hc3N1cmVzcGlubmVyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9hc3N1cmVzcGlubmVyLmNvbXBvbmVudC5zY3NzJ11cclxuICAvLyBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaFxyXG59KVxyXG5leHBvcnQgY2xhc3MgQXNzdXJlc3Bpbm5lckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgc2hvdyA9IGZhbHNlO1xyXG4gIHR5cGUgPSAnaW5kZXRlcm1pbmF0ZSc7XHJcbiAgQElucHV0KCkgdGhlbWUgPSAnbGlnaHQnO1xyXG4gIEBJbnB1dCgpIHZhbHVlOiBudW1iZXI7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBzaG93VmFsdWUgPSBmYWxzZTtcclxuICBASW5wdXQoKSBvdmVybGF5OiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1vZGUgPSAnbGFyZ2UnO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG5cclxuICBwcml2YXRlIHN1YnNjcmlwdGlvbjogU3Vic2NyaXB0aW9uO1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBsb2FkZXJTZXJ2aWNlOiBMb2FkZXJTZXJ2aWNlXHJcbiAgKSB7IH1cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuc3Vic2NyaXB0aW9uID0gdGhpcy5sb2FkZXJTZXJ2aWNlLmxvYWRlclN0YXRlXHJcbiAgICAgIC5zdWJzY3JpYmUoKHN0YXRlOiBMb2FkZXJTdGF0ZSkgPT4ge1xyXG4gICAgICAgIHRoaXMuc2hvdyA9IHN0YXRlLnNob3c7XHJcbiAgICAgICAgLy8gICAgIHRoaXMuY2hhbmdlRGV0ZWN0aW9uUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICB9KTtcclxuICB9XHJcbiAgLy8gbmdPbkRlc3Ryb3koKSB7XHJcbiAgLy8gICB0aGlzLmNoYW5nZURldGVjdGlvblJlZi5kZXRhY2goKTtcclxuICAvLyAgIHRoaXMuc3Vic2NyaXB0aW9uLnVuc3Vic2NyaWJlKCk7XHJcbiAgLy8gfVxyXG59XHJcbiJdfQ==