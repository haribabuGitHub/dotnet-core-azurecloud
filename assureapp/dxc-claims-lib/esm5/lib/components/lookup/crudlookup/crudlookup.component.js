/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/crudlookup/crudlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { EAction } from './../../../models/startup/configuration.model';
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
var CrudLookupComponent = /** @class */ (function (_super) {
    tslib_1.__extends(CrudLookupComponent, _super);
    function CrudLookupComponent(config) {
        var _this = _super.call(this) || this;
        _this.config = config;
        _this.defaulttoolbar = true;
        _this.lookupType = ELookupType.SINGLE;
        _this.mode = Mode.SELECT;
        _this.gridMode = GridMode.MODAl;
        _this.resultChange = new EventEmitter();
        _this.isPanelOpen = false;
        _this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { _this.result = val; });
        _this.registerOnTouchFn = (/**
         * @return {?}
         */
        function () { });
        _this.displayFn = (/**
         * @param {?} code
         * @return {?}
         */
        function (code) {
            if (code) {
                return code;
            }
            else {
                return '';
            }
        });
        _this.lookupEvent = (/**
         * @param {?} action
         * @return {?}
         */
        function (action) {
            switch (action) {
                case EAction.ADD:
                    _this.registerOnChangeFn(_this.result);
                    break;
                case EAction.REMOVE:
                    _this.registerOnChangeFn(_this.result);
                    break;
                case EAction.NOSELECTEDROW:
                    _this.isPanelOpen = !_this.isPanelOpen;
                    setTimeout((/**
                     * @return {?}
                     */
                    function () { _this.isPanelOpen = false; }));
                    break;
                default:
                    break;
            }
        });
        return _this;
    }
    Object.defineProperty(CrudLookupComponent.prototype, "result", {
        get: /**
         * @return {?}
         */
        function () {
            return this.resultValue;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.resultValue = val;
            this.resultChange.emit(this.resultValue);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    CrudLookupComponent.prototype.ngOnChange = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @return {?}
     */
    CrudLookupComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} val
     * @return {?}
     */
    CrudLookupComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.resultValue = val;
    };
    /**
     * @return {?}
     */
    CrudLookupComponent.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    CrudLookupComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.registerOnChangeFn = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    CrudLookupComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.registerOnTouchFn = fn;
    };
    /**
     * @param {?} boolV
     * @return {?}
     */
    CrudLookupComponent.prototype.setDisabledState = /**
     * @param {?} boolV
     * @return {?}
     */
    function (boolV) {
        this.disabled = boolV;
    };
    CrudLookupComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-crud-lookup',
                    template: "<dxc-claims-baselookup [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [addrequired]=\"addrequired\" [removeiconarialabel]=\"removeiconarialabel\" [autosearchrequired]=\"autosearchrequired\"\r\n  [displayfn]=\"displayFn\" [disabled]=\"disabled\" #appFoo>\r\n</dxc-claims-baselookup>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return CrudLookupComponent; })),
                            multi: true
                        }],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    CrudLookupComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService }
    ]; };
    CrudLookupComponent.propDecorators = {
        appFoo: [{ type: ViewChild, args: ['appFoo', { static: false },] }],
        id: [{ type: Input, args: ['id',] }],
        lookupType: [{ type: Input, args: ['lookuptype',] }],
        mode: [{ type: Input, args: ['mode',] }],
        gridMode: [{ type: Input, args: ['gridmode',] }],
        label: [{ type: Input, args: ['label',] }],
        removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
        addrequired: [{ type: Input, args: ['addrequired',] }],
        autosearchrequired: [{ type: Input, args: ['autosearchrequired',] }],
        key: [{ type: Input, args: ['key',] }],
        required: [{ type: Input, args: ['isrequired',] }],
        disabled: [{ type: Input, args: ['disabled',] }],
        resultChange: [{ type: Output }],
        result: [{ type: Input }]
    };
    return CrudLookupComponent;
}(BaseComponent));
export { CrudLookupComponent };
if (false) {
    /** @type {?} */
    CrudLookupComponent.prototype.resultValue;
    /** @type {?} */
    CrudLookupComponent.prototype.defaulttoolbar;
    /** @type {?} */
    CrudLookupComponent.prototype.appFoo;
    /** @type {?} */
    CrudLookupComponent.prototype.id;
    /** @type {?} */
    CrudLookupComponent.prototype.lookupType;
    /** @type {?} */
    CrudLookupComponent.prototype.mode;
    /** @type {?} */
    CrudLookupComponent.prototype.gridMode;
    /** @type {?} */
    CrudLookupComponent.prototype.label;
    /** @type {?} */
    CrudLookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    CrudLookupComponent.prototype.addrequired;
    /** @type {?} */
    CrudLookupComponent.prototype.autosearchrequired;
    /** @type {?} */
    CrudLookupComponent.prototype.key;
    /** @type {?} */
    CrudLookupComponent.prototype.required;
    /** @type {?} */
    CrudLookupComponent.prototype.disabled;
    /** @type {?} */
    CrudLookupComponent.prototype.resultChange;
    /** @type {?} */
    CrudLookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    CrudLookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    CrudLookupComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    CrudLookupComponent.prototype.displayFn;
    /** @type {?} */
    CrudLookupComponent.prototype.lookupEvent;
    /**
     * @type {?}
     * @private
     */
    CrudLookupComponent.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9jcnVkbG9va3VwL2NydWRsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHdEQUF3RCxDQUFDO0FBQ25HLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSwrQ0FBK0MsQ0FBQztBQUN4RSxPQUFPLEVBQUUsU0FBUyxFQUFjLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQWEsTUFBTSxlQUFlLENBQUM7QUFHN0gsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDNUUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ3BELE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUl6RTtJQVV5QywrQ0FBYTtJQXlDcEQsNkJBQW9CLE1BQWlDO1FBQXJELFlBQ0UsaUJBQU8sU0FDUjtRQUZtQixZQUFNLEdBQU4sTUFBTSxDQUEyQjtRQXRDckQsb0JBQWMsR0FBRyxJQUFJLENBQUM7UUFJRCxnQkFBVSxHQUFnQixXQUFXLENBQUMsTUFBTSxDQUFDO1FBQ25ELFVBQUksR0FBUyxJQUFJLENBQUMsTUFBTSxDQUFDO1FBQ3JCLGNBQVEsR0FBYSxRQUFRLENBQUMsS0FBSyxDQUFDO1FBV3ZELGtCQUFZLEdBQW1DLElBQUksWUFBWSxFQUFvQixDQUFDO1FBZXBGLGlCQUFXLEdBQVksS0FBSyxDQUFDO1FBRzdCLHdCQUFrQjs7OztRQUFHLFVBQUMsR0FBRyxJQUFPLEtBQUksQ0FBQyxNQUFNLEdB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Szs7SUF5RVIsMEJBQUM7Q0FBQSxBQTFHRCxDQVV5QyxhQUFhLEdBZ0dyRDtTQWhHWSxtQkFBbUI7OztJQUU5QiwwQ0FBOEI7O0lBQzlCLDZDQUFzQjs7SUFDdEIscUNBQXNGOztJQUV0RixpQ0FBd0I7O0lBQ3hCLHlDQUFrRTs7SUFDbEUsbUNBQXdDOztJQUN4Qyx1Q0FBdUQ7O0lBQ3ZELG9DQUE4Qjs7SUFDOUIsa0RBQTBEOztJQUMxRCwwQ0FBMkM7O0lBQzNDLGlEQUF5RDs7SUFDekQsa0NBQTBCOztJQUMxQix1Q0FBdUM7O0lBRXZDLHVDQUFtQzs7SUFFbkMsMkNBQ29GOztJQWVwRiwwQ0FBNkI7O0lBRzdCLGlEQUFxRDs7SUFDckQsZ0RBQThCOztJQWE5Qix3Q0FPQzs7SUFvQkQsMENBZUM7Ozs7O0lBckRXLHFDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmLCBPbkRlc3Ryb3kgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBCYXNlbG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWxvb2t1cC9iYXNlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtY3J1ZC1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jcnVkbG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jcnVkbG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBDcnVkTG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIENydWRMb29rdXBDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHNcclxuICBDb250cm9sVmFsdWVBY2Nlc3NvciwgT25Jbml0LCBPbkRlc3Ryb3kge1xyXG4gIHJlc3VsdFZhbHVlOiBhbnkgfCBBcnJheTxhbnk+O1xyXG4gIGRlZmF1bHR0b29sYmFyID0gdHJ1ZTtcclxuICBAVmlld0NoaWxkKCdhcHBGb28nLCB7IHN0YXRpYzogZmFsc2UgfSkgYXBwRm9vOiBCYXNlbG9va3VwQ29tcG9uZW50PGFueSB8IEFycmF5PGFueT4+O1xyXG5cclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5TRUxFQ1Q7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVtb3ZlaWNvbmFyaWFsYWJlbCcpIHJlbW92ZWljb25hcmlhbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2FkZHJlcXVpcmVkJykgYWRkcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCdhdXRvc2VhcmNocmVxdWlyZWQnKSBhdXRvc2VhcmNocmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuXHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55IHwgQXJyYXk8YW55Pj4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueSB8IEFycmF5PGFueT4+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcblxyXG4gIH1cclxuXHJcbiAgaXNQYW5lbE9wZW46IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWwpID0+IHsgdGhpcy5yZXN1bHQgPSB2YWw7IH07XHJcbiAgcmVnaXN0ZXJPblRvdWNoRm4gPSAoKSA9PiB7IH07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZSgpIHtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG5cclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9IChjb2RlOiBhbnkpID0+IHtcclxuXHJcbiAgICBpZiAoY29kZSkge1xyXG4gICAgICByZXR1cm4gY29kZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgfVxyXG4gIG5nT25EZXN0cm95KCkge1xyXG5cclxuICB9XHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uVG91Y2hGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZShib29sVik6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2xWO1xyXG4gIH1cclxuXHJcbiAgbG9va3VwRXZlbnQgPSAoYWN0aW9uOiBFQWN0aW9uKSA9PiB7XHJcbiAgICBzd2l0Y2ggKGFjdGlvbikge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uQUREOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlJFTU9WRTpcclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5OT1NFTEVDVEVEUk9XOlxyXG4gICAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSAhdGhpcy5pc1BhbmVsT3BlbjtcclxuICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHsgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlOyB9KVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuIl19