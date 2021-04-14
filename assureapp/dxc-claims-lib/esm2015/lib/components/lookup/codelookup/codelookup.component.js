/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/codelookup/codelookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { EAction } from './../../../models/startup/configuration.model';
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
export class CodeLookupComponent extends BaseComponent {
    /**
     * @param {?} config
     */
    constructor(config) {
        super();
        this.config = config;
        this.defaulttoolbar = true;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.typeAheadLength = 0;
        this.lookupEventAction = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.isPanelOpen = false;
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { this.result = val; });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
        this.displayFn = (/**
         * @param {?} code
         * @return {?}
         */
        (code) => {
            if (code && (code.shortCode || code.desc)) {
                return code.shortCode + ' ' + code.desc;
            }
            else {
                return '';
            }
        });
        this.lookupEvent = (/**
         * @param {?} action
         * @return {?}
         */
        (action) => {
            switch (action) {
                case EAction.ADD:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.NOSELECTEDROW:
                    this.isPanelOpen = !this.isPanelOpen;
                    setTimeout((/**
                     * @return {?}
                     */
                    () => { this.isPanelOpen = false; }));
                    break;
                default:
                    break;
            }
            this.lookupEventAction.emit(action);
        });
        this.clearLookup = (/**
         * @return {?}
         */
        () => {
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    this.result = (/** @type {?} */ ({}));
                    break;
                case ELookupType.MULTI:
                    this.result = [];
                    break;
            }
            this.codeLookRef.clearLookup();
            this.lookupEventAction.emit(EAction.CLEAR);
        });
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        // this.registerOnChangeFn(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnChange() {
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        if (this.config.configservice.Settings && this.config.configservice.Settings.typeaheadOthers) {
            this.typeAheadLength = parseInt(this.config.configservice.Settings.typeaheadOthers);
        }
        if (this.lookupType === ELookupType.SINGLE) {
            this.defaulttoolbar = false;
        }
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        // this.resultValue = val;
        this.result = val;
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.codeRequest = null;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
CodeLookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-code-lookup',
                template: "<dxc-claims-baselookup #coderef [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"codeRequest\"\r\n  [(isPanelOpen)]=\"isPanelOpen\" [resourcerequest]=\"resourceRequest\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [typeaheadlength]=\"typeAheadLength\" [gridstaterequest]=\"gridStateRequest\" [removeiconarialabel]=\"removeiconarialabel\"\r\n   [allowServerFilter]=\"allowServerFilter\"\r\n  [displayfn]=\"displayFn\" node=\"codes\" [disabled]=\"disabled\" [defaulttoolbar]=\"defaulttoolbar\">\r\n</dxc-claims-baselookup>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => CodeLookupComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
CodeLookupComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
CodeLookupComponent.propDecorators = {
    codeLookRef: [{ type: ViewChild, args: ['coderef', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
    allowServerFilter: [{ type: Input, args: ['allowServerFilter',] }],
    codeRequest: [{ type: Input, args: ['sourcerequest',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
    disabled: [{ type: Input, args: ['disabled',] }],
    typeAheadLength: [{ type: Input, args: ['typeaheadlength',] }],
    lookupEventAction: [{ type: Output, args: ['lookupeventaction',] }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    CodeLookupComponent.prototype.resultValue;
    /** @type {?} */
    CodeLookupComponent.prototype.defaulttoolbar;
    /** @type {?} */
    CodeLookupComponent.prototype.codeLookRef;
    /** @type {?} */
    CodeLookupComponent.prototype.id;
    /** @type {?} */
    CodeLookupComponent.prototype.lookupType;
    /** @type {?} */
    CodeLookupComponent.prototype.mode;
    /** @type {?} */
    CodeLookupComponent.prototype.gridMode;
    /** @type {?} */
    CodeLookupComponent.prototype.label;
    /** @type {?} */
    CodeLookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    CodeLookupComponent.prototype.key;
    /** @type {?} */
    CodeLookupComponent.prototype.required;
    /** @type {?} */
    CodeLookupComponent.prototype.allowServerFilter;
    /** @type {?} */
    CodeLookupComponent.prototype.codeRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.resourceRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.disabled;
    /** @type {?} */
    CodeLookupComponent.prototype.typeAheadLength;
    /** @type {?} */
    CodeLookupComponent.prototype.lookupEventAction;
    /** @type {?} */
    CodeLookupComponent.prototype.resultChange;
    /** @type {?} */
    CodeLookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    CodeLookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    CodeLookupComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    CodeLookupComponent.prototype.displayFn;
    /** @type {?} */
    CodeLookupComponent.prototype.lookupEvent;
    /** @type {?} */
    CodeLookupComponent.prototype.clearLookup;
    /**
     * @type {?}
     * @private
     */
    CodeLookupComponent.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9jb2RlbG9va3VwL2NvZGVsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDbkcsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxTQUFTLEVBQWMsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBYSxNQUFNLGVBQWUsQ0FBQztBQUc3SCxPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUU1RSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUN6RSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDcEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBY3pFLE1BQU0sT0FBTyxtQkFBb0IsU0FBUSxhQUFhOzs7O0lBMkNwRCxZQUFvQixNQUFpQztRQUNuRCxLQUFLLEVBQUUsQ0FBQztRQURVLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBeENyRCxtQkFBYyxHQUFHLElBQUksQ0FBQztRQUlELGVBQVUsR0FBZ0IsV0FBVyxDQUFDLE1BQU0sQ0FBQztRQUNuRCxTQUFJLEdBQVMsSUFBSSxDQUFDLE1BQU0sQ0FBQztRQUNyQixhQUFRLEdBQWEsUUFBUSxDQUFDLEtBQUssQ0FBQztRQVU3QixvQkFBZSxHQUFHLENBQUMsQ0FBQztRQUU5QyxzQkFBaUIsR0FBMEIsSUFBSSxZQUFZLEVBQVcsQ0FBQztRQUV2RSxpQkFBWSxHQUF5QyxJQUFJLFlBQVksRUFBMEIsQ0FBQztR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QkFDdkIsS0FBSyxTQUFDLFVBQVU7OEJBQ2hCLEtBQUssU0FBQyxpQkFBaUI7Z0NBQ3ZCLE1BQU0sU0FBQyxtQkFBbUI7MkJBRTFCLE1BQU07cUJBR04sS0FBSzs7OztJQXZCTiwwQ0FBb0M7O0lBQ3BDLDZDQUFzQjs7SUFDdEIsMENBQWtHOztJQUVsRyxpQ0FBd0I7O0lBQ3hCLHlDQUFrRTs7SUFDbEUsbUNBQXdDOztJQUN4Qyx1Q0FBdUQ7O0lBQ3ZELG9DQUE4Qjs7SUFDOUIsa0RBQTBEOztJQUMxRCxrQ0FBMEI7O0lBQzFCLHVDQUF1Qzs7SUFDdkMsZ0RBQW9EOztJQUNwRCwwQ0FBOEM7O0lBQzlDLCtDQUFzRDs7SUFDdEQsOENBQW9EOztJQUNwRCx1Q0FBbUM7O0lBQ25DLDhDQUE4Qzs7SUFDOUMsZ0RBQ3VFOztJQUN2RSwyQ0FDZ0c7O0lBY2hHLDBDQUE2Qjs7SUFHN0IsaURBQXFEOztJQUNyRCxnREFBOEI7O0lBbUI5Qix3Q0FNQzs7SUFxQkQsMENBZ0JDOztJQUdELDBDQVdDOzs7OztJQTFFVyxxQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiwgT25EZXN0cm95IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBCYXNlbG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWxvb2t1cC9iYXNlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtY29kZS1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jb2RlbG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jb2RlbG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBDb2RlTG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIENvZGVMb29rdXBDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHNcclxuICBDb250cm9sVmFsdWVBY2Nlc3NvciwgT25Jbml0LCBPbkRlc3Ryb3kge1xyXG4gIHJlc3VsdFZhbHVlOiBJQ29kZXMgfCBBcnJheTxJQ29kZXM+O1xyXG4gIGRlZmF1bHR0b29sYmFyID0gdHJ1ZTtcclxuICBAVmlld0NoaWxkKCdjb2RlcmVmJywgeyBzdGF0aWM6IGZhbHNlIH0pIGNvZGVMb29rUmVmOiBCYXNlbG9va3VwQ29tcG9uZW50PElDb2RlcyB8IEFycmF5PElDb2Rlcz4+O1xyXG5cclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5TRUxFQ1Q7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVtb3ZlaWNvbmFyaWFsYWJlbCcpIHJlbW92ZWljb25hcmlhbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgnYWxsb3dTZXJ2ZXJGaWx0ZXInKSBhbGxvd1NlcnZlckZpbHRlcjogdHJ1ZTtcclxuICBASW5wdXQoJ3NvdXJjZXJlcXVlc3QnKSBjb2RlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncmlkc3RhdGVyZXF1ZXN0JykgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGlzYWJsZWQnKSBkaXNhYmxlZDogZmFsc2U7XHJcbiAgQElucHV0KCd0eXBlYWhlYWRsZW5ndGgnKSB0eXBlQWhlYWRMZW5ndGggPSAwO1xyXG4gIEBPdXRwdXQoJ2xvb2t1cGV2ZW50YWN0aW9uJylcclxuICBsb29rdXBFdmVudEFjdGlvbjogRXZlbnRFbWl0dGVyPEVBY3Rpb24+ID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPElDb2RlcyB8IEFycmF5PElDb2Rlcz4+ID0gbmV3IEV2ZW50RW1pdHRlcjxJQ29kZXMgfCBBcnJheTxJQ29kZXM+PigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAvLyB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIGlzUGFuZWxPcGVuOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlRm4gPSAodmFsKSA9PiB7IHRoaXMucmVzdWx0ID0gdmFsOyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2UoKSB7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIGlmICh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzICYmIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudHlwZWFoZWFkT3RoZXJzKSB7XHJcbiAgICAgIHRoaXMudHlwZUFoZWFkTGVuZ3RoID0gcGFyc2VJbnQodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncy50eXBlYWhlYWRPdGhlcnMpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLlNJTkdMRSkge1xyXG4gICAgICB0aGlzLmRlZmF1bHR0b29sYmFyID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAoY29kZTogSUNvZGVzKSA9PiB7XHJcbiAgICBpZiAoY29kZSAmJiAoY29kZS5zaG9ydENvZGUgfHwgY29kZS5kZXNjKSkge1xyXG4gICAgICByZXR1cm4gY29kZS5zaG9ydENvZGUgKyAnICcgKyBjb2RlLmRlc2M7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICAvLyB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHQgPSB2YWw7XHJcbiAgfVxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5jb2RlUmVxdWVzdCA9IG51bGw7XHJcbiAgfVxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUoYm9vbFYpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSBib29sVjtcclxuICB9XHJcblxyXG4gIGxvb2t1cEV2ZW50ID0gKGFjdGlvbjogRUFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkFERDpcclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uTk9TRUxFQ1RFRFJPVzpcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuID0gIXRoaXMuaXNQYW5lbE9wZW47XHJcbiAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7IHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTsgfSlcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHRoaXMubG9va3VwRXZlbnRBY3Rpb24uZW1pdChhY3Rpb24pO1xyXG4gIH1cclxuXHJcblxyXG4gIGNsZWFyTG9va3VwID0gKCkgPT4ge1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSB7fSBhcyBJQ29kZXM7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSBbXTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHRoaXMuY29kZUxvb2tSZWYuY2xlYXJMb29rdXAoKTtcclxuICAgIHRoaXMubG9va3VwRXZlbnRBY3Rpb24uZW1pdChFQWN0aW9uLkNMRUFSKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==