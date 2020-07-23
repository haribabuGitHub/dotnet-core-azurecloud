/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/codelookup/codelookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { EAction } from './../../../models/startup/configuration.model';
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
export class CodeLookupComponent extends BaseComponent {
    constructor() {
        super();
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.resultChange = new EventEmitter();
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
                default:
                    break;
            }
        });
        console.log('this.type', this.lookupType);
        // setTimeout(() => {
        //   this.result = {
        //     id: 22,
        //     shortCode: 'new',
        //     desc: 'New Code'
        //   };
        // }, 20000);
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
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.resultValue = val;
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
                selector: 'assureclaims-common-code-lookup',
                template: "<assureclaims-common-baselookup [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\"\r\n  [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"codeRequest\"\r\n  [resourcerequest]=\"resourceRequest\" (lookupEvent)=\"lookupEvent($event)\" [gridstaterequest]=\"gridStateRequest\"\r\n   [displayfn]=\"displayFn\" node=\"codes\" [disabled]=\"disabled\" #appFoo>\r\n</assureclaims-common-baselookup>\r\n",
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
CodeLookupComponent.ctorParameters = () => [];
CodeLookupComponent.propDecorators = {
    appFoo: [{ type: ViewChild, args: ['appFoo', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
    codeRequest: [{ type: Input, args: ['sourcerequest',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
    disabled: [{ type: Input, args: ['disabled',] }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    CodeLookupComponent.prototype.resultValue;
    /** @type {?} */
    CodeLookupComponent.prototype.appFoo;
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
    CodeLookupComponent.prototype.key;
    /** @type {?} */
    CodeLookupComponent.prototype.required;
    /** @type {?} */
    CodeLookupComponent.prototype.codeRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.resourceRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.disabled;
    /** @type {?} */
    CodeLookupComponent.prototype.resultChange;
    /** @type {?} */
    CodeLookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    CodeLookupComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    CodeLookupComponent.prototype.displayFn;
    /** @type {?} */
    CodeLookupComponent.prototype.lookupEvent;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL2NvZGVsb29rdXAvY29kZWxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFDeEUsT0FBTyxFQUFFLFNBQVMsRUFBYyxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBR2xILE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBRTVFLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG9DQUFvQyxDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxxQkFBcUIsQ0FBQztBQUNwRCxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFjekUsTUFBTSxPQUFPLG1CQUFvQixTQUFRLGFBQWE7SUFtQ3BEO1FBQ0UsS0FBSyxFQUFFLENBQUM7UUEvQlcsZUFBVSxHQUFnQixXQUFXLENBQUMsTUFBTSxDQUFDO1FBQ25ELFNBQUksR0FBUyxJQUFJLENBQUMsTUFBTSxDQUFDO1FBQ3JCLGFBQVEsR0FBYSxRQUFRLENBQUMsS0FBSyxDQUFDO1FBVXZELGlCQUFZLEdBQXlDLElBQUksWUFBWSxFQUEwQixDQUFDO1FBZWhHLHVCQUFrQjs7OztRQUFHLENBQUMsR0FBRyxFQUFFLEVBQUUsR0FBRyxJQUFJLENBQUMsTUFBTSxHQUFHLEdBQUcsQ0FBQyxDQUFDLENBQUMsRUFBQztRQUNyRCxzQkFBaUI7OztRQUFHLEdBQUcsRUFBRSxHQUFHLENBQUMsRUFBQztRQWtCOUIsY0FBUzs7OztRQUFHLENBQUMsSUFBWSxFQUFFLEVBQUU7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Q0FBOEM7O0lBQzlDLCtDQUFzRDs7SUFDdEQsOENBQW9EOztJQUNwRCx1Q0FBbUM7O0lBRW5DLDJDQUNnRzs7SUFlaEcsaURBQXFEOztJQUNyRCxnREFBOEI7O0lBa0I5Qix3Q0FNQzs7SUFrQkQsMENBV0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBCYXNlbG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWxvb2t1cC9iYXNlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tY29kZS1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jb2RlbG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jb2RlbG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBDb2RlTG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIENvZGVMb29rdXBDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIHJlc3VsdFZhbHVlOiBJQ29kZXMgfCBBcnJheTxJQ29kZXM+O1xyXG4gIEBWaWV3Q2hpbGQoJ2FwcEZvbycsIHsgc3RhdGljOiBmYWxzZSB9KSBhcHBGb286IEJhc2Vsb29rdXBDb21wb25lbnQ8SUNvZGVzIHwgQXJyYXk8SUNvZGVzPj47XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLlNFTEVDVDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ3NvdXJjZXJlcXVlc3QnKSBjb2RlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncmlkc3RhdGVyZXF1ZXN0JykgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGlzYWJsZWQnKSBkaXNhYmxlZDogZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPElDb2RlcyB8IEFycmF5PElDb2Rlcz4+ID0gbmV3IEV2ZW50RW1pdHRlcjxJQ29kZXMgfCBBcnJheTxJQ29kZXM+PigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAvLyB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlRm4gPSAodmFsKSA9PiB7IHRoaXMucmVzdWx0ID0gdmFsOyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgICBjb25zb2xlLmxvZygndGhpcy50eXBlJywgdGhpcy5sb29rdXBUeXBlKTtcclxuICAgIC8vIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgLy8gICB0aGlzLnJlc3VsdCA9IHtcclxuICAgIC8vICAgICBpZDogMjIsXHJcbiAgICAvLyAgICAgc2hvcnRDb2RlOiAnbmV3JyxcclxuICAgIC8vICAgICBkZXNjOiAnTmV3IENvZGUnXHJcbiAgICAvLyAgIH07XHJcbiAgICAvLyB9LCAyMDAwMCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlKCkge1xyXG5cclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9IChjb2RlOiBJQ29kZXMpID0+IHtcclxuICAgIGlmIChjb2RlICYmIChjb2RlLnNob3J0Q29kZSB8fCBjb2RlLmRlc2MpKSB7XHJcbiAgICAgIHJldHVybiBjb2RlLnNob3J0Q29kZSArICcgJyArIGNvZGUuZGVzYztcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9IChhY3Rpb246IEVBY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5BREQ6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUkVNT1ZFOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbiJdfQ==