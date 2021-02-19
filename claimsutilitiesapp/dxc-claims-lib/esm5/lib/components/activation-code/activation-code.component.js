/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activation-code.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ActivationcodeService } from './activationcode.service';
import { FormBuilder, Validators } from '@angular/forms';
import { Component, Input, Output, EventEmitter, ElementRef, ViewChild } from '@angular/core';
/**
 * @record
 */
function IActivateCode() { }
if (false) {
    /** @type {?} */
    IActivateCode.prototype.value;
    /** @type {?} */
    IActivateCode.prototype.activationCode;
    /** @type {?} */
    IActivateCode.prototype.moduleName;
}
var ActivationcodeComponent = /** @class */ (function () {
    function ActivationcodeComponent(helper, fb) {
        var _this = this;
        this.helper = helper;
        this.fb = fb;
        this.noteText = '';
        this.isInvlaidCode = false;
        this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
        this.activationCode = { value: true, activationCode: '', moduleName: '' };
        this.loadSpinner = false;
        this.closeActivationDialog = (/**
         * @return {?}
         */
        function () {
            _this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
            _this.activationCode.activationCode = '';
            _this.activationCode.value = false;
            _this.onClose.emit(_this.activationCode);
        });
        this.activationCodeBlurEvent = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            /** @type {?} */
            var el = _this.field.nativeElement.querySelector('.suffixElement');
            if (_this.licenceActivationForm.invalid || !_this.licenceActivationForm.controls.activationCodeVal.valid) {
                return false;
            }
            if (_this.licenceActivationForm.controls['activationCodeVal'].value !== undefined &&
                _this.licenceActivationForm.controls['activationCodeVal'].value !== '') {
                _this.loadSpinner = true;
                _this.activationCode.activationCode = _this.licenceActivationForm.controls['activationCodeVal'].value;
                _this.helper.activateModuleLicence(_this.activationCode).subscribe((/**
                 * @param {?} response
                 * @return {?}
                 */
                function (response) {
                    _this.loadSpinner = false;
                    response.activationCode = _this.activationCode.activationCode;
                    if (response !== undefined && response.isValidCode) {
                        _this.onClose.emit(response);
                        _this.isInvlaidCode = false;
                    }
                    else {
                        _this.isInvlaidCode = true;
                    }
                }));
            }
            else {
                _this.closeActivationDialog();
            }
        });
        this.onClose = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ActivationcodeComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.licenceActivationForm = this.fb.group({
            activationCodeVal: ['', Validators.required]
        });
        this.activationCode.moduleName = this.name;
        this.activationCode.value = this.value;
    };
    Object.defineProperty(ActivationcodeComponent.prototype, "activationCodeCtrl", {
        get: /**
         * @return {?}
         */
        function () {
            return this.licenceActivationForm.get('activationCodeVal');
        },
        enumerable: true,
        configurable: true
    });
    ActivationcodeComponent.decorators = [
        { type: Component, args: [{
                    selector: 'app-activationcode',
                    template: "<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" [isCloseVisible]=\"isCloseVisible\" (onCloseClick)=\"closeActivationDialog()\">\r\n  <div>\r\n    \r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n        <dxc-claims-label id=\"lblActivationCode\" [text]=\"'Activation Code -'+ label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n    <form [formGroup]=\"licenceActivationForm\">\r\n      <div class=\"modal-body\">\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12\">\r\n            <dxc-claims-button iconname=\"check_circle_outline\" [title]=\"'Validate'\"\r\n              (click)=\"activationCodeBlurEvent($event)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12\">\r\n            <dxc-claims-label [text]=\"label\" required=\"true\" id=\"lbl_activationCodeVal\"></dxc-claims-label>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-11\">\r\n            <div>\r\n              <dxc-claims-textinput id=\"activationCodeVal\" arialabelledby=\"lbl_activationCodeVal\" type=\"password\" formControlName=\"activationCodeVal\"\r\n               class=\"displayrow\" size=\"fillParent\"\r\n                [className]=\"activationCodeCtrl.errors?.required ? 'displayrow classinavlid' : 'displayrow classvalid'\">\r\n              </dxc-claims-textinput>\r\n              <show-errors [attr.tabindex]=\"licenceActivationForm.get('activationCodeVal').value != '' ? -1 : 0\" [control]=\"licenceActivationForm.controls.activationCodeVal\"></show-errors>\r\n            </div>\r\n          </div>\r\n          <div class=\"col-md-1\" style=\"text-align: center;\r\n        top: 14px;\">\r\n            <span class=\"material-icons\" style=\"color: red\" *ngIf=\"isInvlaidCode\">\r\n              error_outline\r\n            </span>\r\n            <!-- <mat-spinner strokeWidth=\"2\" value=\"100\" ProgressSpinnerMode=\"indeterminate\" diameter=\"20\">\r\n            </mat-spinner> -->\r\n          </div>\r\n        </div>\r\n        <div class=\"row alert alert-info\" tabindex=\"0\" *ngIf=\"noteText !== ''\">\r\n          <p>{{noteText}}</p>\r\n        </div>\r\n      </div>\r\n    </form>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                    providers: [ActivationcodeService],
                    styles: [".btnValidate{font-size:32px;cursor:pointer}"]
                }] }
    ];
    /** @nocollapse */
    ActivationcodeComponent.ctorParameters = function () { return [
        { type: ActivationcodeService },
        { type: FormBuilder }
    ]; };
    ActivationcodeComponent.propDecorators = {
        label: [{ type: Input }],
        name: [{ type: Input }],
        isCloseVisible: [{ type: Input }],
        value: [{ type: Input }],
        noteText: [{ type: Input, args: ['notetext',] }],
        onClose: [{ type: Output }],
        field: [{ type: ViewChild, args: ['activationdialog', { read: ElementRef, static: false },] }]
    };
    return ActivationcodeComponent;
}());
export { ActivationcodeComponent };
if (false) {
    /** @type {?} */
    ActivationcodeComponent.prototype.label;
    /** @type {?} */
    ActivationcodeComponent.prototype.name;
    /** @type {?} */
    ActivationcodeComponent.prototype.isCloseVisible;
    /** @type {?} */
    ActivationcodeComponent.prototype.value;
    /** @type {?} */
    ActivationcodeComponent.prototype.noteText;
    /** @type {?} */
    ActivationcodeComponent.prototype.onClose;
    /** @type {?} */
    ActivationcodeComponent.prototype.licenceActivationForm;
    /** @type {?} */
    ActivationcodeComponent.prototype.isInvlaidCode;
    /** @type {?} */
    ActivationcodeComponent.prototype.suffixIcon;
    /** @type {?} */
    ActivationcodeComponent.prototype.activationCode;
    /** @type {?} */
    ActivationcodeComponent.prototype.loadSpinner;
    /** @type {?} */
    ActivationcodeComponent.prototype.field;
    /** @type {?} */
    ActivationcodeComponent.prototype.closeActivationDialog;
    /** @type {?} */
    ActivationcodeComponent.prototype.activationCodeBlurEvent;
    /**
     * @type {?}
     * @private
     */
    ActivationcodeComponent.prototype.helper;
    /**
     * @type {?}
     * @private
     */
    ActivationcodeComponent.prototype.fb;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbi1jb2RlLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUNqRSxPQUFPLEVBQWEsV0FBVyxFQUFFLFVBQVUsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3BFLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7OztBQUV0Ryw0QkFJQzs7O0lBSEMsOEJBQWU7O0lBQ2YsdUNBQXVCOztJQUN2QixtQ0FBbUI7O0FBR3JCO0lBdUJFLGlDQUFvQixNQUE2QixFQUFVLEVBQWU7UUFBMUUsaUJBRUM7UUFGbUIsV0FBTSxHQUFOLE1BQU0sQ0FBdUI7UUFBVSxPQUFFLEdBQUYsRUFBRSxDQUFhO1FBWnZELGFBQVEsR0FBRyxFQUFFLENBQUM7UUFJakMsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIsZUFBVSxHQUFHLDRDQUE0QyxDQUFDO1FBQzFELG1CQUFjLEdBQWtCLEVBQUUsS0FBSyxFQUFFLElBQUksRUFBRSxjQUFjLEVBQUUsRUFBRSxFQUFFLFVBQVUsRUFBRSxFQUFFLEVBQUUsQ0FBQztRQUNwRixnQkFBVyxHQUFHLEtBQUssQ0FBQztRQWlCcEIsMEJBQXFCOzs7UUFBRztZQUN0QixLQUFJLENBQUMsVUFBVSxHQUFHLDRDQUE0QyxDQUFDO1lBQy9ELEtBQUksQ0FBQyxjQUFjLENBQUMsY0FBYyxHQUFHLEVBQUUsQ0FBQztZQUN4QyxLQUFJLENBQUMsY0FBYyxDQUFDLEtBQUssR0FBRyxLQUFLLENBQUM7WUFDbEMsS0FBSSxDQUFDLE9BQU8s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dUI7O0lBQ3ZCLHVDQUFzQjs7SUFDdEIsaURBQThCOztJQUM5Qix3Q0FBc0I7O0lBQ3RCLDJDQUFpQzs7SUFDakMsMENBQStDOztJQUMvQyx3REFBd0M7O0lBRXhDLGdEQUFzQjs7SUFDdEIsNkNBQTBEOztJQUMxRCxpREFBb0Y7O0lBQ3BGLDhDQUFvQjs7SUFFcEIsd0NBQXNGOztJQWV0Rix3REFLQzs7SUFFRCwwREF3QkM7Ozs7O0lBM0NXLHlDQUFxQzs7Ozs7SUFBRSxxQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBBY3RpdmF0aW9uY29kZVNlcnZpY2UgfSBmcm9tICcuL2FjdGl2YXRpb25jb2RlLnNlcnZpY2UnO1xuaW1wb3J0IHsgRm9ybUdyb3VwLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycyB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuXG5pbnRlcmZhY2UgSUFjdGl2YXRlQ29kZSB7XG4gIHZhbHVlOiBib29sZWFuO1xuICBhY3RpdmF0aW9uQ29kZTogc3RyaW5nO1xuICBtb2R1bGVOYW1lOiBzdHJpbmc7XG59XG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2FwcC1hY3RpdmF0aW9uY29kZScsXG4gIHRlbXBsYXRlVXJsOiAnLi9hY3RpdmF0aW9uLWNvZGUuY29tcG9uZW50Lmh0bWwnLFxuICBzdHlsZVVybHM6IFsnLi9hY3RpdmF0aW9uLWNvZGUuY29tcG9uZW50LnNjc3MnXSxcbiAgcHJvdmlkZXJzOiBbQWN0aXZhdGlvbmNvZGVTZXJ2aWNlXVxufSlcbmV4cG9ydCBjbGFzcyBBY3RpdmF0aW9uY29kZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcbiAgQElucHV0KCkgaXNDbG9zZVZpc2libGU6IHRydWU7XG4gIEBJbnB1dCgpIHZhbHVlOiBmYWxzZTtcbiAgQElucHV0KCdub3RldGV4dCcpIG5vdGVUZXh0ID0gJyc7XG4gIEBPdXRwdXQoKSBvbkNsb3NlOiBFdmVudEVtaXR0ZXI8SUFjdGl2YXRlQ29kZT47XG4gIHB1YmxpYyBsaWNlbmNlQWN0aXZhdGlvbkZvcm06IEZvcm1Hcm91cDtcblxuICBpc0ludmxhaWRDb2RlID0gZmFsc2U7XG4gIHN1ZmZpeEljb24gPSAnLi4vYXNzZXRzL2ltYWdlcy92aXNpYmlsaXR5LWJsYWNrLTE4ZHAuc3ZnJztcbiAgYWN0aXZhdGlvbkNvZGU6IElBY3RpdmF0ZUNvZGUgPSB7IHZhbHVlOiB0cnVlLCBhY3RpdmF0aW9uQ29kZTogJycsIG1vZHVsZU5hbWU6ICcnIH07XG4gIGxvYWRTcGlubmVyID0gZmFsc2U7XG5cbiAgQFZpZXdDaGlsZCgnYWN0aXZhdGlvbmRpYWxvZycsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcblxuXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaGVscGVyOiBBY3RpdmF0aW9uY29kZVNlcnZpY2UsIHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyKSB7XG4gICAgdGhpcy5vbkNsb3NlID0gbmV3IEV2ZW50RW1pdHRlcjxJQWN0aXZhdGVDb2RlPigpO1xuICB9XG5cbiAgbmdPbkluaXQoKSB7XG4gICAgdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHtcbiAgICAgIGFjdGl2YXRpb25Db2RlVmFsOiBbJycsIFZhbGlkYXRvcnMucmVxdWlyZWRdXG4gICAgfSk7XG4gICAgdGhpcy5hY3RpdmF0aW9uQ29kZS5tb2R1bGVOYW1lID0gdGhpcy5uYW1lO1xuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUudmFsdWUgPSB0aGlzLnZhbHVlO1xuICB9XG5cbiAgY2xvc2VBY3RpdmF0aW9uRGlhbG9nID0gKCkgPT4ge1xuICAgIHRoaXMuc3VmZml4SWNvbiA9ICcuLi9hc3NldHMvaW1hZ2VzL3Zpc2liaWxpdHktYmxhY2stMThkcC5zdmcnO1xuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUuYWN0aXZhdGlvbkNvZGUgPSAnJztcbiAgICB0aGlzLmFjdGl2YXRpb25Db2RlLnZhbHVlID0gZmFsc2U7XG4gICAgdGhpcy5vbkNsb3NlLmVtaXQodGhpcy5hY3RpdmF0aW9uQ29kZSk7XG4gIH1cblxuICBhY3RpdmF0aW9uQ29kZUJsdXJFdmVudCA9ICh2YWx1ZSkgPT4ge1xuICAgIGxldCBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcuc3VmZml4RWxlbWVudCcpO1xuXG4gICAgaWYgKHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmludmFsaWQgfHwgIXRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzLmFjdGl2YXRpb25Db2RlVmFsLnZhbGlkKSB7XG4gICAgICByZXR1cm4gZmFsc2U7XG4gICAgfVxuXG4gICAgaWYgKHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzWydhY3RpdmF0aW9uQ29kZVZhbCddLnZhbHVlICE9PSB1bmRlZmluZWQgJiZcbiAgICAgIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzWydhY3RpdmF0aW9uQ29kZVZhbCddLnZhbHVlICE9PSAnJykge1xuICAgICAgdGhpcy5sb2FkU3Bpbm5lciA9IHRydWU7XG4gICAgICB0aGlzLmFjdGl2YXRpb25Db2RlLmFjdGl2YXRpb25Db2RlID0gdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHNbJ2FjdGl2YXRpb25Db2RlVmFsJ10udmFsdWU7XG4gICAgICB0aGlzLmhlbHBlci5hY3RpdmF0ZU1vZHVsZUxpY2VuY2UodGhpcy5hY3RpdmF0aW9uQ29kZSkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xuICAgICAgICB0aGlzLmxvYWRTcGlubmVyID0gZmFsc2U7XG4gICAgICAgIHJlc3BvbnNlLmFjdGl2YXRpb25Db2RlID0gdGhpcy5hY3RpdmF0aW9uQ29kZS5hY3RpdmF0aW9uQ29kZTtcbiAgICAgICAgaWYgKHJlc3BvbnNlICE9PSB1bmRlZmluZWQgJiYgcmVzcG9uc2UuaXNWYWxpZENvZGUpIHtcbiAgICAgICAgICB0aGlzLm9uQ2xvc2UuZW1pdChyZXNwb25zZSk7XG4gICAgICAgICAgdGhpcy5pc0ludmxhaWRDb2RlID0gZmFsc2U7XG4gICAgICAgIH0gZWxzZSB7XG4gICAgICAgICAgdGhpcy5pc0ludmxhaWRDb2RlID0gdHJ1ZTtcbiAgICAgICAgfVxuICAgICAgfSk7XG4gICAgfSBlbHNlIHtcbiAgICAgIHRoaXMuY2xvc2VBY3RpdmF0aW9uRGlhbG9nKCk7XG4gICAgfVxuICB9XG5cblxuXG4gIGdldCBhY3RpdmF0aW9uQ29kZUN0cmwoKSB7XG4gICAgcmV0dXJuIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmdldCgnYWN0aXZhdGlvbkNvZGVWYWwnKTtcbiAgfVxuXG59XG4iXX0=