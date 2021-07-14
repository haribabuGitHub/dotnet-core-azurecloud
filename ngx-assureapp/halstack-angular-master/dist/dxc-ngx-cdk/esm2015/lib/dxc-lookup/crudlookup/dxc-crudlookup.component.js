import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { EAction } from './../../models/startup/configuration.model';
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../models/lookup/lookup';
import { DxcBaselookupComponent } from '../baselookup/dxc-baselookup.component';
//import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
//extends BaseComponent 
export class DxcCrudLookupComponent {
    constructor(config) {
        this.config = config;
        this.defaulttoolbar = true;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.resultChange = new EventEmitter();
        this.isPanelOpen = false;
        this.registerOnChangeFn = (val) => { this.result = val; };
        this.registerOnTouchFn = () => { };
        this.displayFn = (code) => {
            if (code && (code.shortCode || code.desc)) {
                return code.shortCode + ' ' + code.desc;
            }
            else {
                return '';
            }
        };
        this.lookupEvent = (action) => {
            switch (action) {
                case EAction.ADD:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.NOSELECTEDROW:
                    this.isPanelOpen = !this.isPanelOpen;
                    setTimeout(() => { this.isPanelOpen = false; });
                    break;
                default:
                    break;
            }
        };
        //super();
    }
    get result() {
        return this.resultValue;
    }
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
    }
    ngOnChange() {
    }
    ngOnInit() {
    }
    writeValue(val) {
        this.resultValue = val;
    }
    ngOnDestroy() {
    }
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
DxcCrudLookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-crud-lookup',
                template: "<dxc-baselookup  #coderef [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [addrequired]=\"addrequired\" [minimumColumns]=\"minimumColumns\" [maximumColumns]=\"maximumColumns\"\r\n  [removeiconarialabel]=\"removeiconarialabel\" [autosearchrequired]=\"autosearchrequired\"\r\n  [displayfn]=\"displayFn\" [disabled]=\"disabled\">\r\n</dxc-baselookup>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef(() => DxcCrudLookupComponent),
                        multi: true
                    }],
                styles: [""]
            },] }
];
DxcCrudLookupComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
DxcCrudLookupComponent.propDecorators = {
    appFoo: [{ type: ViewChild, args: ['appFoo', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    addrequired: [{ type: Input, args: ['addrequired',] }],
    autosearchrequired: [{ type: Input, args: ['autosearchrequired',] }],
    minimumColumns: [{ type: Input, args: ['minimumColumns',] }],
    maximumColumns: [{ type: Input, args: ['maximumColumns',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
    disabled: [{ type: Input, args: ['disabled',] }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNydWRsb29rdXAuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtbG9va3VwL2NydWRsb29rdXAvZHhjLWNydWRsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSw0Q0FBNEMsQ0FBQztBQUNyRSxPQUFPLEVBQUUsU0FBUyxFQUFjLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQWEsTUFBTSxlQUFlLENBQUM7QUFHN0gsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDekUsT0FBTyxFQUFFLHNCQUFzQixFQUFFLE1BQU0sd0NBQXdDLENBQUM7QUFDaEYsc0RBQXNEO0FBQ3RELE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQWN6RSx3QkFBd0I7QUFDeEIsTUFBTSxPQUFPLHNCQUFzQjtJQTJDakMsWUFBb0IsTUFBaUM7UUFBakMsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUF4Q3JELG1CQUFjLEdBQUcsSUFBSSxDQUFDO1FBSUQsZUFBVSxHQUFnQixXQUFXLENBQUMsTUFBTSxDQUFDO1FBQ25ELFNBQUksR0FBUyxJQUFJLENBQUMsTUFBTSxDQUFDO1FBQ3JCLGFBQVEsR0FBYSxRQUFRLENBQUMsS0FBSyxDQUFDO1FBYXZELGlCQUFZLEdBQW1DLElBQUksWUFBWSxFQUFvQixDQUFDO1FBZXBGLGdCQUFXLEdBQVksS0FBSyxDQUFDO1FBRzdCLHVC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LGdCQUFnQjs2QkFDdEIsS0FBSyxTQUFDLGdCQUFnQjtrQkFDdEIsS0FBSyxTQUFDLEtBQUs7dUJBQ1gsS0FBSyxTQUFDLFlBQVk7dUJBRWxCLEtBQUssU0FBQyxVQUFVOzJCQUVoQixNQUFNO3FCQUlOLEtBQUsiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiwgT25EZXN0cm95IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSB9IGZyb20gJy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgRHhjQmFzZWxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vsb29rdXAvZHhjLWJhc2Vsb29rdXAuY29tcG9uZW50JztcclxuLy9pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuXHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY3J1ZC1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtY3J1ZGxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLWNydWRsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IER4Y0NydWRMb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG4vL2V4dGVuZHMgQmFzZUNvbXBvbmVudCBcclxuZXhwb3J0IGNsYXNzIER4Y0NydWRMb29rdXBDb21wb25lbnQgaW1wbGVtZW50c1xyXG4gIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBPbkluaXQsIE9uRGVzdHJveSB7XHJcbiAgcmVzdWx0VmFsdWU6IGFueSB8IEFycmF5PGFueT47XHJcbiAgZGVmYXVsdHRvb2xiYXIgPSB0cnVlO1xyXG4gIEBWaWV3Q2hpbGQoJ2FwcEZvbycsIHsgc3RhdGljOiBmYWxzZSB9KSBhcHBGb286IER4Y0Jhc2Vsb29rdXBDb21wb25lbnQ8YW55IHwgQXJyYXk8YW55Pj47XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLlNFTEVDVDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdyZW1vdmVpY29uYXJpYWxhYmVsJykgcmVtb3ZlaWNvbmFyaWFsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnYWRkcmVxdWlyZWQnKSBhZGRyZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ2F1dG9zZWFyY2hyZXF1aXJlZCcpIGF1dG9zZWFyY2hyZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ21pbmltdW1Db2x1bW5zJykgbWluaW11bUNvbHVtbnM6IG51bWJlcjtcclxuICBASW5wdXQoJ21heGltdW1Db2x1bW5zJykgbWF4aW11bUNvbHVtbnM6IG51bWJlcjtcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG5cclxuICBASW5wdXQoJ2Rpc2FibGVkJykgZGlzYWJsZWQ6IGZhbHNlO1xyXG5cclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnkgfCBBcnJheTxhbnk+PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55IHwgQXJyYXk8YW55Pj4oKTtcclxuXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuXHJcbiAgfVxyXG5cclxuICBpc1BhbmVsT3BlbjogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbCkgPT4geyB0aGlzLnJlc3VsdCA9IHZhbDsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIC8vc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2UoKSB7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuXHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAoY29kZTogYW55KSA9PiB7XHJcbiAgaWYgKGNvZGUgJiYgKGNvZGUuc2hvcnRDb2RlIHx8IGNvZGUuZGVzYykpIHtcclxuICAgICAgcmV0dXJuIGNvZGUuc2hvcnRDb2RlICsgJyAnICsgY29kZS5kZXNjO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICB9XHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcblxyXG4gIH1cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9IChhY3Rpb246IEVBY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5BREQ6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUkVNT1ZFOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLk5PU0VMRUNURURST1c6XHJcbiAgICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9ICF0aGlzLmlzUGFuZWxPcGVuO1xyXG4gICAgICAgIHNldFRpbWVvdXQoKCkgPT4geyB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7IH0pXHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=