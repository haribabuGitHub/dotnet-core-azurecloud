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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbi1jb2RlLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUNqRSxPQUFPLEVBQWEsV0FBVyxFQUFFLFVBQVUsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3BFLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7OztBQUV0Ryw0QkFJQzs7O0lBSEMsOEJBQWU7O0lBQ2YsdUNBQXVCOztJQUN2QixtQ0FBbUI7O0FBU3JCLE1BQU0sT0FBTyx1QkFBdUI7Ozs7O0lBaUJsQyxZQUFvQixNQUE2QixFQUFVLEVBQWU7UUFBdEQsV0FBTSxHQUFOLE1BQU0sQ0FBdUI7UUFBVSxPQUFFLEdBQUYsRUFBRSxDQUFhO1FBWnZELGFBQVEsR0FBRyxFQUFFLENBQUM7UUFJakMsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIsZUFBVSxHQUFHLDRDQUE0QyxDQUFDO1FBQzFELG1CQUFjLEdBQWtCLEVBQUUsS0FBSyxFQUFFLElBQUksRUFBRSxjQUFjLEVBQUUsRUFBRSxFQUFFLFVBQVUsRUFBRSxFQUFFLEVBQUUsQ0FBQztRQUNwRixnQkFBVyxHQUFHLEtBQUssQ0FBQztRQWlCcEIsMEJBQXFCOzs7UUFBRyxHQUFHLEVBQUU7WUFDM0IsSUFBSSxDQUFDLFVBQVUsR0FBRyw0Q0FBNEMsQ0FBQztZQUMvRCxJQUFJLENBQUMsY0FBYyxDQUFDLGNBQWMsR0FBRyxFQUFFLENBQUM7WUFDeEMsSUFBSSxDQUFDLGNBQWMsQ0FBQyxLQUFLLEdBQUcsS0FBSyxDQUFDO1lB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OEI7O0lBQzlCLHdDQUFzQjs7SUFDdEIsMkNBQWlDOztJQUNqQywwQ0FBK0M7O0lBQy9DLHdEQUF3Qzs7SUFFeEMsZ0RBQXNCOztJQUN0Qiw2Q0FBMEQ7O0lBQzFELGlEQUFvRjs7SUFDcEYsOENBQW9COztJQUVwQix3Q0FBc0Y7O0lBZXRGLHdEQUtDOztJQUVELDBEQXdCQzs7Ozs7SUEzQ1cseUNBQXFDOzs7OztJQUFFLHFDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEFjdGl2YXRpb25jb2RlU2VydmljZSB9IGZyb20gJy4vYWN0aXZhdGlvbmNvZGUuc2VydmljZSc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCwgRm9ybUJ1aWxkZXIsIFZhbGlkYXRvcnMgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuaW50ZXJmYWNlIElBY3RpdmF0ZUNvZGUge1xyXG4gIHZhbHVlOiBib29sZWFuO1xyXG4gIGFjdGl2YXRpb25Db2RlOiBzdHJpbmc7XHJcbiAgbW9kdWxlTmFtZTogc3RyaW5nO1xyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2FwcC1hY3RpdmF0aW9uY29kZScsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vYWN0aXZhdGlvbi1jb2RlLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbQWN0aXZhdGlvbmNvZGVTZXJ2aWNlXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQWN0aXZhdGlvbmNvZGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiB0cnVlO1xyXG4gIEBJbnB1dCgpIHZhbHVlOiBmYWxzZTtcclxuICBASW5wdXQoJ25vdGV0ZXh0Jykgbm90ZVRleHQgPSAnJztcclxuICBAT3V0cHV0KCkgb25DbG9zZTogRXZlbnRFbWl0dGVyPElBY3RpdmF0ZUNvZGU+O1xyXG4gIHB1YmxpYyBsaWNlbmNlQWN0aXZhdGlvbkZvcm06IEZvcm1Hcm91cDtcclxuXHJcbiAgaXNJbnZsYWlkQ29kZSA9IGZhbHNlO1xyXG4gIHN1ZmZpeEljb24gPSAnLi4vYXNzZXRzL2ltYWdlcy92aXNpYmlsaXR5LWJsYWNrLTE4ZHAuc3ZnJztcclxuICBhY3RpdmF0aW9uQ29kZTogSUFjdGl2YXRlQ29kZSA9IHsgdmFsdWU6IHRydWUsIGFjdGl2YXRpb25Db2RlOiAnJywgbW9kdWxlTmFtZTogJycgfTtcclxuICBsb2FkU3Bpbm5lciA9IGZhbHNlO1xyXG5cclxuICBAVmlld0NoaWxkKCdhY3RpdmF0aW9uZGlhbG9nJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGZpZWxkOiBFbGVtZW50UmVmO1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBoZWxwZXI6IEFjdGl2YXRpb25jb2RlU2VydmljZSwgcHJpdmF0ZSBmYjogRm9ybUJ1aWxkZXIpIHtcclxuICAgIHRoaXMub25DbG9zZSA9IG5ldyBFdmVudEVtaXR0ZXI8SUFjdGl2YXRlQ29kZT4oKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHtcclxuICAgICAgYWN0aXZhdGlvbkNvZGVWYWw6IFsnJywgVmFsaWRhdG9ycy5yZXF1aXJlZF1cclxuICAgIH0pO1xyXG4gICAgdGhpcy5hY3RpdmF0aW9uQ29kZS5tb2R1bGVOYW1lID0gdGhpcy5uYW1lO1xyXG4gICAgdGhpcy5hY3RpdmF0aW9uQ29kZS52YWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgfVxyXG5cclxuICBjbG9zZUFjdGl2YXRpb25EaWFsb2cgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnN1ZmZpeEljb24gPSAnLi4vYXNzZXRzL2ltYWdlcy92aXNpYmlsaXR5LWJsYWNrLTE4ZHAuc3ZnJztcclxuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUuYWN0aXZhdGlvbkNvZGUgPSAnJztcclxuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUudmFsdWUgPSBmYWxzZTtcclxuICAgIHRoaXMub25DbG9zZS5lbWl0KHRoaXMuYWN0aXZhdGlvbkNvZGUpO1xyXG4gIH1cclxuXHJcbiAgYWN0aXZhdGlvbkNvZGVCbHVyRXZlbnQgPSAodmFsdWUpID0+IHtcclxuICAgIGxldCBlbCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcuc3VmZml4RWxlbWVudCcpO1xyXG5cclxuICAgIGlmICh0aGlzLmxpY2VuY2VBY3RpdmF0aW9uRm9ybS5pbnZhbGlkIHx8ICF0aGlzLmxpY2VuY2VBY3RpdmF0aW9uRm9ybS5jb250cm9scy5hY3RpdmF0aW9uQ29kZVZhbC52YWxpZCkge1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzWydhY3RpdmF0aW9uQ29kZVZhbCddLnZhbHVlICE9PSB1bmRlZmluZWQgJiZcclxuICAgICAgdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHNbJ2FjdGl2YXRpb25Db2RlVmFsJ10udmFsdWUgIT09ICcnKSB7XHJcbiAgICAgIHRoaXMubG9hZFNwaW5uZXIgPSB0cnVlO1xyXG4gICAgICB0aGlzLmFjdGl2YXRpb25Db2RlLmFjdGl2YXRpb25Db2RlID0gdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHNbJ2FjdGl2YXRpb25Db2RlVmFsJ10udmFsdWU7XHJcbiAgICAgIHRoaXMuaGVscGVyLmFjdGl2YXRlTW9kdWxlTGljZW5jZSh0aGlzLmFjdGl2YXRpb25Db2RlKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgdGhpcy5sb2FkU3Bpbm5lciA9IGZhbHNlO1xyXG4gICAgICAgIHJlc3BvbnNlLmFjdGl2YXRpb25Db2RlID0gdGhpcy5hY3RpdmF0aW9uQ29kZS5hY3RpdmF0aW9uQ29kZTtcclxuICAgICAgICBpZiAocmVzcG9uc2UgIT09IHVuZGVmaW5lZCAmJiByZXNwb25zZS5pc1ZhbGlkQ29kZSkge1xyXG4gICAgICAgICAgdGhpcy5vbkNsb3NlLmVtaXQocmVzcG9uc2UpO1xyXG4gICAgICAgICAgdGhpcy5pc0ludmxhaWRDb2RlID0gZmFsc2U7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuaXNJbnZsYWlkQ29kZSA9IHRydWU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuY2xvc2VBY3RpdmF0aW9uRGlhbG9nKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIGdldCBhY3RpdmF0aW9uQ29kZUN0cmwoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uZ2V0KCdhY3RpdmF0aW9uQ29kZVZhbCcpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19