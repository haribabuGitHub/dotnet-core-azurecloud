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
export class ActivationcodeComponent {
    /**
     * @param {?} helper
     * @param {?} fb
     */
    constructor(helper, fb) {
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
        () => {
            this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
            this.activationCode.activationCode = '';
            this.activationCode.value = false;
            this.onClose.emit(this.activationCode);
        });
        this.activationCodeBlurEvent = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            /** @type {?} */
            let el = this.field.nativeElement.querySelector('.suffixElement');
            if (this.licenceActivationForm.invalid || !this.licenceActivationForm.controls.activationCodeVal.valid) {
                return false;
            }
            if (this.licenceActivationForm.controls['activationCodeVal'].value !== undefined &&
                this.licenceActivationForm.controls['activationCodeVal'].value !== '') {
                this.loadSpinner = true;
                this.activationCode.activationCode = this.licenceActivationForm.controls['activationCodeVal'].value;
                this.helper.activateModuleLicence(this.activationCode).subscribe((/**
                 * @param {?} response
                 * @return {?}
                 */
                (response) => {
                    this.loadSpinner = false;
                    response.activationCode = this.activationCode.activationCode;
                    if (response !== undefined && response.isValidCode) {
                        this.onClose.emit(response);
                        this.isInvlaidCode = false;
                    }
                    else {
                        this.isInvlaidCode = true;
                    }
                }));
            }
            else {
                this.closeActivationDialog();
            }
        });
        this.onClose = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.licenceActivationForm = this.fb.group({
            activationCodeVal: ['', Validators.required]
        });
        this.activationCode.moduleName = this.name;
        this.activationCode.value = this.value;
    }
    /**
     * @return {?}
     */
    get activationCodeCtrl() {
        return this.licenceActivationForm.get('activationCodeVal');
    }
}
ActivationcodeComponent.decorators = [
    { type: Component, args: [{
                selector: 'app-activationcode',
                template: "<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" [isCloseVisible]=\"isCloseVisible\" (onCloseClick)=\"closeActivationDialog()\">\r\n  <div>\r\n    \r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n        <dxc-claims-label id=\"lblActivationCode\" [text]=\"'Activation Code -'+ label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n    <form [formGroup]=\"licenceActivationForm\">\r\n      <div class=\"modal-body\">\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12\">\r\n            <dxc-claims-button iconname=\"check_circle_outline\" [title]=\"'Validate'\"\r\n              (click)=\"activationCodeBlurEvent($event)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12\">\r\n            <dxc-claims-label [text]=\"label\" required=\"true\" id=\"lbl_activationCodeVal\"></dxc-claims-label>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-11\">\r\n            <div>\r\n              <dxc-claims-textinput id=\"activationCodeVal\" arialabelledby=\"lbl_activationCodeVal\" type=\"password\" formControlName=\"activationCodeVal\"\r\n               class=\"displayrow\" size=\"fillParent\"\r\n                [className]=\"activationCodeCtrl.errors?.required ? 'displayrow classinavlid' : 'displayrow classvalid'\">\r\n              </dxc-claims-textinput>\r\n              <show-errors [attr.tabindex]=\"licenceActivationForm.get('activationCodeVal').value != '' ? -1 : 0\" [control]=\"licenceActivationForm.controls.activationCodeVal\"></show-errors>\r\n            </div>\r\n          </div>\r\n          <div class=\"col-md-1\" style=\"text-align: center;\r\n        top: 14px;\">\r\n            <span class=\"material-icons\" style=\"color: red\" *ngIf=\"isInvlaidCode\">\r\n              error_outline\r\n            </span>\r\n            <!-- <mat-spinner strokeWidth=\"2\" value=\"100\" ProgressSpinnerMode=\"indeterminate\" diameter=\"20\">\r\n            </mat-spinner> -->\r\n          </div>\r\n        </div>\r\n        <div class=\"row alert alert-info\" tabindex=\"0\" *ngIf=\"noteText !== ''\">\r\n          <p>{{noteText}}</p>\r\n        </div>\r\n      </div>\r\n    </form>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                providers: [ActivationcodeService],
                styles: [".btnValidate{font-size:32px;cursor:pointer}"]
            }] }
];
/** @nocollapse */
ActivationcodeComponent.ctorParameters = () => [
    { type: ActivationcodeService },
    { type: FormBuilder }
];
ActivationcodeComponent.propDecorators = {
    label: [{ type: Input }],
    name: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    value: [{ type: Input }],
    noteText: [{ type: Input, args: ['notetext',] }],
    onClose: [{ type: Output }],
    field: [{ type: ViewChild, args: ['activationdialog', { read: ElementRef, static: false },] }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbi1jb2RlLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUNqRSxPQUFPLEVBQWEsV0FBVyxFQUFFLFVBQVUsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3BFLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7OztBQUV0Ryw0QkFJQzs7O0lBSEMsOEJBQWU7O0lBQ2YsdUNBQXVCOztJQUN2QixtQ0FBbUI7O0FBU3JCLE1BQU0sT0FBTyx1QkFBdUI7Ozs7O0lBaUJsQyxZQUFvQixNQUE2QixFQUFVLEVBQWU7UUFBdEQsV0FBTSxHQUFOLE1BQU0sQ0FBdUI7UUFBVSxPQUFFLEdBQUYsRUFBRSxDQUFhO1FBWnZELGFBQVEsR0FBRyxFQUFFLENBQUM7UUFJakMsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIsZUFBVSxHQUFHLDRDQUE0QyxDQUFDO1FBQzFELG1CQUFjLEdBQWtCLEVBQUUsS0FBSyxFQUFFLElBQUksRUFBRSxjQUFjLEVBQUUsRUFBRSxFQUFFLFVBQVUsRUFBRSxFQUFFLEVBQUUsQ0FBQztRQUNwRixnQkFBVyxHQUFHLEtBQUssQ0FBQztRQWlCcEIsMEJBQXFCOzs7UUFBRyxHQUFHLEVBQUU7WUFDM0IsSUFBSSxDQUFDLFVBQVUsR0FBRyw0Q0FBNEMsQ0FBQztZQUMvRCxJQUFJLENBQUMsY0FBYyxDQUFDLGNBQWMsR0FBRyxFQUFFLENBQUM7WUFDeEMsSUFBSSxDQUFDLGNBQWMsQ0FBQyxLQUFLLEdBQUcsS0FBSyxDQUFDO1lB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OEI7O0lBQzlCLHdDQUFzQjs7SUFDdEIsMkNBQWlDOztJQUNqQywwQ0FBK0M7O0lBQy9DLHdEQUF3Qzs7SUFFeEMsZ0RBQXNCOztJQUN0Qiw2Q0FBMEQ7O0lBQzFELGlEQUFvRjs7SUFDcEYsOENBQW9COztJQUVwQix3Q0FBc0Y7O0lBZXRGLHdEQUtDOztJQUVELDBEQXdCQzs7Ozs7SUEzQ1cseUNBQXFDOzs7OztJQUFFLHFDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEFjdGl2YXRpb25jb2RlU2VydmljZSB9IGZyb20gJy4vYWN0aXZhdGlvbmNvZGUuc2VydmljZSc7XG5pbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1CdWlsZGVyLCBWYWxpZGF0b3JzIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgRWxlbWVudFJlZiwgVmlld0NoaWxkIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5cbmludGVyZmFjZSBJQWN0aXZhdGVDb2RlIHtcbiAgdmFsdWU6IGJvb2xlYW47XG4gIGFjdGl2YXRpb25Db2RlOiBzdHJpbmc7XG4gIG1vZHVsZU5hbWU6IHN0cmluZztcbn1cblxuQENvbXBvbmVudCh7XG4gIHNlbGVjdG9yOiAnYXBwLWFjdGl2YXRpb25jb2RlJyxcbiAgdGVtcGxhdGVVcmw6ICcuL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQuaHRtbCcsXG4gIHN0eWxlVXJsczogWycuL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQuc2NzcyddLFxuICBwcm92aWRlcnM6IFtBY3RpdmF0aW9uY29kZVNlcnZpY2VdXG59KVxuZXhwb3J0IGNsYXNzIEFjdGl2YXRpb25jb2RlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xuICBASW5wdXQoKSBpc0Nsb3NlVmlzaWJsZTogdHJ1ZTtcbiAgQElucHV0KCkgdmFsdWU6IGZhbHNlO1xuICBASW5wdXQoJ25vdGV0ZXh0Jykgbm90ZVRleHQgPSAnJztcbiAgQE91dHB1dCgpIG9uQ2xvc2U6IEV2ZW50RW1pdHRlcjxJQWN0aXZhdGVDb2RlPjtcbiAgcHVibGljIGxpY2VuY2VBY3RpdmF0aW9uRm9ybTogRm9ybUdyb3VwO1xuXG4gIGlzSW52bGFpZENvZGUgPSBmYWxzZTtcbiAgc3VmZml4SWNvbiA9ICcuLi9hc3NldHMvaW1hZ2VzL3Zpc2liaWxpdHktYmxhY2stMThkcC5zdmcnO1xuICBhY3RpdmF0aW9uQ29kZTogSUFjdGl2YXRlQ29kZSA9IHsgdmFsdWU6IHRydWUsIGFjdGl2YXRpb25Db2RlOiAnJywgbW9kdWxlTmFtZTogJycgfTtcbiAgbG9hZFNwaW5uZXIgPSBmYWxzZTtcblxuICBAVmlld0NoaWxkKCdhY3RpdmF0aW9uZGlhbG9nJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGZpZWxkOiBFbGVtZW50UmVmO1xuXG5cbiAgY29uc3RydWN0b3IocHJpdmF0ZSBoZWxwZXI6IEFjdGl2YXRpb25jb2RlU2VydmljZSwgcHJpdmF0ZSBmYjogRm9ybUJ1aWxkZXIpIHtcbiAgICB0aGlzLm9uQ2xvc2UgPSBuZXcgRXZlbnRFbWl0dGVyPElBY3RpdmF0ZUNvZGU+KCk7XG4gIH1cblxuICBuZ09uSW5pdCgpIHtcbiAgICB0aGlzLmxpY2VuY2VBY3RpdmF0aW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe1xuICAgICAgYWN0aXZhdGlvbkNvZGVWYWw6IFsnJywgVmFsaWRhdG9ycy5yZXF1aXJlZF1cbiAgICB9KTtcbiAgICB0aGlzLmFjdGl2YXRpb25Db2RlLm1vZHVsZU5hbWUgPSB0aGlzLm5hbWU7XG4gICAgdGhpcy5hY3RpdmF0aW9uQ29kZS52YWx1ZSA9IHRoaXMudmFsdWU7XG4gIH1cblxuICBjbG9zZUFjdGl2YXRpb25EaWFsb2cgPSAoKSA9PiB7XG4gICAgdGhpcy5zdWZmaXhJY29uID0gJy4uL2Fzc2V0cy9pbWFnZXMvdmlzaWJpbGl0eS1ibGFjay0xOGRwLnN2Zyc7XG4gICAgdGhpcy5hY3RpdmF0aW9uQ29kZS5hY3RpdmF0aW9uQ29kZSA9ICcnO1xuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUudmFsdWUgPSBmYWxzZTtcbiAgICB0aGlzLm9uQ2xvc2UuZW1pdCh0aGlzLmFjdGl2YXRpb25Db2RlKTtcbiAgfVxuXG4gIGFjdGl2YXRpb25Db2RlQmx1ckV2ZW50ID0gKHZhbHVlKSA9PiB7XG4gICAgbGV0IGVsID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJy5zdWZmaXhFbGVtZW50Jyk7XG5cbiAgICBpZiAodGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uaW52YWxpZCB8fCAhdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHMuYWN0aXZhdGlvbkNvZGVWYWwudmFsaWQpIHtcbiAgICAgIHJldHVybiBmYWxzZTtcbiAgICB9XG5cbiAgICBpZiAodGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHNbJ2FjdGl2YXRpb25Db2RlVmFsJ10udmFsdWUgIT09IHVuZGVmaW5lZCAmJlxuICAgICAgdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHNbJ2FjdGl2YXRpb25Db2RlVmFsJ10udmFsdWUgIT09ICcnKSB7XG4gICAgICB0aGlzLmxvYWRTcGlubmVyID0gdHJ1ZTtcbiAgICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUuYWN0aXZhdGlvbkNvZGUgPSB0aGlzLmxpY2VuY2VBY3RpdmF0aW9uRm9ybS5jb250cm9sc1snYWN0aXZhdGlvbkNvZGVWYWwnXS52YWx1ZTtcbiAgICAgIHRoaXMuaGVscGVyLmFjdGl2YXRlTW9kdWxlTGljZW5jZSh0aGlzLmFjdGl2YXRpb25Db2RlKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XG4gICAgICAgIHRoaXMubG9hZFNwaW5uZXIgPSBmYWxzZTtcbiAgICAgICAgcmVzcG9uc2UuYWN0aXZhdGlvbkNvZGUgPSB0aGlzLmFjdGl2YXRpb25Db2RlLmFjdGl2YXRpb25Db2RlO1xuICAgICAgICBpZiAocmVzcG9uc2UgIT09IHVuZGVmaW5lZCAmJiByZXNwb25zZS5pc1ZhbGlkQ29kZSkge1xuICAgICAgICAgIHRoaXMub25DbG9zZS5lbWl0KHJlc3BvbnNlKTtcbiAgICAgICAgICB0aGlzLmlzSW52bGFpZENvZGUgPSBmYWxzZTtcbiAgICAgICAgfSBlbHNlIHtcbiAgICAgICAgICB0aGlzLmlzSW52bGFpZENvZGUgPSB0cnVlO1xuICAgICAgICB9XG4gICAgICB9KTtcbiAgICB9IGVsc2Uge1xuICAgICAgdGhpcy5jbG9zZUFjdGl2YXRpb25EaWFsb2coKTtcbiAgICB9XG4gIH1cblxuXG5cbiAgZ2V0IGFjdGl2YXRpb25Db2RlQ3RybCgpIHtcbiAgICByZXR1cm4gdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uZ2V0KCdhY3RpdmF0aW9uQ29kZVZhbCcpO1xuICB9XG5cbn1cbiJdfQ==