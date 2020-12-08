/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/codelookup/codelookup.component.ts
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
var CodeLookupComponent = /** @class */ (function (_super) {
    tslib_1.__extends(CodeLookupComponent, _super);
    function CodeLookupComponent(config) {
        var _this = _super.call(this) || this;
        _this.config = config;
        _this.defaulttoolbar = true;
        _this.lookupType = ELookupType.SINGLE;
        _this.mode = Mode.SELECT;
        _this.gridMode = GridMode.MODAl;
        _this.typeAheadLength = 0;
        _this.lookupEventAction = new EventEmitter();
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
            if (code && (code.shortCode || code.desc)) {
                return code.shortCode + ' ' + code.desc;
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
            _this.lookupEventAction.emit(action);
        });
        _this.clearLookup = (/**
         * @return {?}
         */
        function () {
            switch (_this.lookupType) {
                case ELookupType.SINGLE:
                    _this.result = (/** @type {?} */ ({}));
                    break;
                case ELookupType.MULTI:
                    _this.result = [];
                    break;
            }
            _this.codeLookRef.clearLookup();
            _this.lookupEventAction.emit(EAction.CLEAR);
        });
        return _this;
    }
    Object.defineProperty(CodeLookupComponent.prototype, "result", {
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
            // this.registerOnChangeFn(this.resultValue);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    CodeLookupComponent.prototype.ngOnChange = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @return {?}
     */
    CodeLookupComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        if (this.config.configservice.Settings && this.config.configservice.Settings.typeaheadOthers) {
            this.typeAheadLength = parseInt(this.config.configservice.Settings.typeaheadOthers);
        }
        if (this.lookupType === ELookupType.SINGLE) {
            this.defaulttoolbar = false;
        }
    };
    /**
     * @param {?} val
     * @return {?}
     */
    CodeLookupComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        // this.resultValue = val;
        this.result = val;
    };
    /**
     * @return {?}
     */
    CodeLookupComponent.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
        this.codeRequest = null;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    CodeLookupComponent.prototype.registerOnChange = /**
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
    CodeLookupComponent.prototype.registerOnTouched = /**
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
    CodeLookupComponent.prototype.setDisabledState = /**
     * @param {?} boolV
     * @return {?}
     */
    function (boolV) {
        this.disabled = boolV;
    };
    CodeLookupComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-code-lookup',
                    template: "<dxc-claims-baselookup #coderef [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"codeRequest\"\r\n  [(isPanelOpen)]=\"isPanelOpen\" [resourcerequest]=\"resourceRequest\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [typeaheadlength]=\"typeAheadLength\" [gridstaterequest]=\"gridStateRequest\" [removeiconarialabel]=\"removeiconarialabel\"\r\n  [displayfn]=\"displayFn\" node=\"codes\" [disabled]=\"disabled\" [defaulttoolbar]=\"defaulttoolbar\">\r\n</dxc-claims-baselookup>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return CodeLookupComponent; })),
                            multi: true
                        }],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    CodeLookupComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService }
    ]; };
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
        codeRequest: [{ type: Input, args: ['sourcerequest',] }],
        gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
        resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
        disabled: [{ type: Input, args: ['disabled',] }],
        typeAheadLength: [{ type: Input, args: ['typeaheadlength',] }],
        lookupEventAction: [{ type: Output, args: ['lookupeventaction',] }],
        resultChange: [{ type: Output }],
        result: [{ type: Input }]
    };
    return CodeLookupComponent;
}(BaseComponent));
export { CodeLookupComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9jb2RlbG9va3VwL2NvZGVsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHdEQUF3RCxDQUFDO0FBQ25HLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSwrQ0FBK0MsQ0FBQztBQUN4RSxPQUFPLEVBQUUsU0FBUyxFQUFjLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQWEsTUFBTSxlQUFlLENBQUM7QUFHN0gsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFFNUUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ3BELE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUl6RTtJQVV5QywrQ0FBYTtJQTBDcEQsNkJBQW9CLE1BQWlDO1FBQXJELFlBQ0UsaUJBQU8sU0FDUjtRQUZtQixZQUFNLEdBQU4sTUFBTSxDQUEyQjtRQXZDckQsb0JBQWMsR0FBRyxJQUFJLENBQUM7UUFJRCxnQkFBVSxHQUFnQixXQUFXLENBQUMsTUFBTSxDQUFDO1FBQ25ELFVBQUksR0FBUyxJQUFJLENBQUMsTUFBTSxDQUFDO1FBQ3JCLGNBQVEsR0FBYSxRQUFRLENBQUMsS0FBSyxDQUFDO1FBUzdCLHFCQUFlLEdBQUcsQ0FBQyxDQUFDO1FBRTlDLHVCQUFpQixHQUEwQixJQUFJLFlBQVksRUFBVyxDQUFDO1FBRXZFLGtCQUFZLEdBQXlDLElBQUksWUFBWSxFQUEwQixDQUFDO1FBY2hHLGlCQUFXLEdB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O2tDQUNoQixLQUFLLFNBQUMsaUJBQWlCO29DQUN2QixNQUFNLFNBQUMsbUJBQW1COytCQUUxQixNQUFNO3lCQUdOLEtBQUs7O0lBOEZSLDBCQUFDO0NBQUEsQUFoSUQsQ0FVeUMsYUFBYSxHQXNIckQ7U0F0SFksbUJBQW1COzs7SUFFOUIsMENBQW9DOztJQUNwQyw2Q0FBc0I7O0lBQ3RCLDBDQUFrRzs7SUFFbEcsaUNBQXdCOztJQUN4Qix5Q0FBa0U7O0lBQ2xFLG1DQUF3Qzs7SUFDeEMsdUNBQXVEOztJQUN2RCxvQ0FBOEI7O0lBQzlCLGtEQUEwRDs7SUFDMUQsa0NBQTBCOztJQUMxQix1Q0FBdUM7O0lBQ3ZDLDBDQUE4Qzs7SUFDOUMsK0NBQXNEOztJQUN0RCw4Q0FBb0Q7O0lBQ3BELHVDQUFtQzs7SUFDbkMsOENBQThDOztJQUM5QyxnREFDdUU7O0lBQ3ZFLDJDQUNnRzs7SUFjaEcsMENBQTZCOztJQUc3QixpREFBcUQ7O0lBQ3JELGdEQUE4Qjs7SUFtQjlCLHdDQU1DOztJQXFCRCwwQ0FnQkM7O0lBR0QsMENBV0M7Ozs7O0lBMUVXLHFDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmLCBPbkRlc3Ryb3kgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBJQ29kZXMgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IEJhc2Vsb29rdXBDb21wb25lbnQgfSBmcm9tICcuLi9iYXNlbG9va3VwL2Jhc2Vsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4uLy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcblxyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1jb2RlLWxvb2t1cCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2NvZGVsb29rdXAuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2NvZGVsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IENvZGVMb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQ29kZUxvb2t1cENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50c1xyXG4gIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBPbkluaXQsIE9uRGVzdHJveSB7XHJcbiAgcmVzdWx0VmFsdWU6IElDb2RlcyB8IEFycmF5PElDb2Rlcz47XHJcbiAgZGVmYXVsdHRvb2xiYXIgPSB0cnVlO1xyXG4gIEBWaWV3Q2hpbGQoJ2NvZGVyZWYnLCB7IHN0YXRpYzogZmFsc2UgfSkgY29kZUxvb2tSZWY6IEJhc2Vsb29rdXBDb21wb25lbnQ8SUNvZGVzIHwgQXJyYXk8SUNvZGVzPj47XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLlNFTEVDVDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdyZW1vdmVpY29uYXJpYWxhYmVsJykgcmVtb3ZlaWNvbmFyaWFsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdpc3JlcXVpcmVkJykgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCdzb3VyY2VyZXF1ZXN0JykgY29kZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JpZHN0YXRlcmVxdWVzdCcpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2Rpc2FibGVkJykgZGlzYWJsZWQ6IGZhbHNlO1xyXG4gIEBJbnB1dCgndHlwZWFoZWFkbGVuZ3RoJykgdHlwZUFoZWFkTGVuZ3RoID0gMDtcclxuICBAT3V0cHV0KCdsb29rdXBldmVudGFjdGlvbicpXHJcbiAgbG9va3VwRXZlbnRBY3Rpb246IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxJQ29kZXMgfCBBcnJheTxJQ29kZXM+PiA9IG5ldyBFdmVudEVtaXR0ZXI8SUNvZGVzIHwgQXJyYXk8SUNvZGVzPj4oKTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMucmVzdWx0VmFsdWU7XHJcbiAgfVxyXG5cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICB0aGlzLnJlc3VsdENoYW5nZS5lbWl0KHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gICAgLy8gdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBpc1BhbmVsT3BlbjogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbCkgPT4geyB0aGlzLnJlc3VsdCA9IHZhbDsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlKCkge1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICBpZiAodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncyAmJiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzLnR5cGVhaGVhZE90aGVycykge1xyXG4gICAgICB0aGlzLnR5cGVBaGVhZExlbmd0aCA9IHBhcnNlSW50KHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudHlwZWFoZWFkT3RoZXJzKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5kZWZhdWx0dG9vbGJhciA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZGlzcGxheUZuID0gKGNvZGU6IElDb2RlcykgPT4ge1xyXG4gICAgaWYgKGNvZGUgJiYgKGNvZGUuc2hvcnRDb2RlIHx8IGNvZGUuZGVzYykpIHtcclxuICAgICAgcmV0dXJuIGNvZGUuc2hvcnRDb2RlICsgJyAnICsgY29kZS5kZXNjO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgLy8gdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0ID0gdmFsO1xyXG4gIH1cclxuICBuZ09uRGVzdHJveSgpIHtcclxuICAgIHRoaXMuY29kZVJlcXVlc3QgPSBudWxsO1xyXG4gIH1cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9IChhY3Rpb246IEVBY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5BREQ6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUkVNT1ZFOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLk5PU0VMRUNURURST1c6XHJcbiAgICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9ICF0aGlzLmlzUGFuZWxPcGVuO1xyXG4gICAgICAgIHNldFRpbWVvdXQoKCkgPT4geyB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7IH0pXHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50QWN0aW9uLmVtaXQoYWN0aW9uKTtcclxuICB9XHJcblxyXG5cclxuICBjbGVhckxvb2t1cCA9ICgpID0+IHtcclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgRUxvb2t1cFR5cGUuU0lOR0xFOlxyXG4gICAgICAgIHRoaXMucmVzdWx0ID0ge30gYXMgSUNvZGVzO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG4gICAgICAgIHRoaXMucmVzdWx0ID0gW107XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNvZGVMb29rUmVmLmNsZWFyTG9va3VwKCk7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50QWN0aW9uLmVtaXQoRUFjdGlvbi5DTEVBUik7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=