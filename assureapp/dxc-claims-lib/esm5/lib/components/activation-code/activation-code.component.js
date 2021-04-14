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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbi1jb2RlLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUNqRSxPQUFPLEVBQWEsV0FBVyxFQUFFLFVBQVUsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3BFLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7OztBQUV0Ryw0QkFJQzs7O0lBSEMsOEJBQWU7O0lBQ2YsdUNBQXVCOztJQUN2QixtQ0FBbUI7O0FBR3JCO0lBdUJFLGlDQUFvQixNQUE2QixFQUFVLEVBQWU7UUFBMUUsaUJBRUM7UUFGbUIsV0FBTSxHQUFOLE1BQU0sQ0FBdUI7UUFBVSxPQUFFLEdBQUYsRUFBRSxDQUFhO1FBWnZELGFBQVEsR0FBRyxFQUFFLENBQUM7UUFJakMsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIsZUFBVSxHQUFHLDRDQUE0QyxDQUFDO1FBQzFELG1CQUFjLEdBQWtCLEVBQUUsS0FBSyxFQUFFLElBQUksRUFBRSxjQUFjLEVBQUUsRUFBRSxFQUFFLFVBQVUsRUFBRSxFQUFFLEVBQUUsQ0FBQztRQUNwRixnQkFBVyxHQUFHLEtBQUssQ0FBQztRQWlCcEIsMEJBQXFCOzs7UUFBRztZQUN0QixLQUFJLENBQUMsVUFBVSxHQUFHLDRDQUE0QyxDQUFDO1lBQy9ELEtBQUksQ0FBQyxjQUFjLENBQUMsY0FBYyxHQUFHLEVBQUUsQ0FBQztZQUN4QyxLQUFJLENBQUMsY0FBYyxDQUFDLEtBQUssR0FBRyxLQUFLLENBQUM7WUFDbEMsS0FBSSxDQUFDLE9BQU8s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dUI7O0lBQ3ZCLHVDQUFzQjs7SUFDdEIsaURBQThCOztJQUM5Qix3Q0FBc0I7O0lBQ3RCLDJDQUFpQzs7SUFDakMsMENBQStDOztJQUMvQyx3REFBd0M7O0lBRXhDLGdEQUFzQjs7SUFDdEIsNkNBQTBEOztJQUMxRCxpREFBb0Y7O0lBQ3BGLDhDQUFvQjs7SUFFcEIsd0NBQXNGOztJQWV0Rix3REFLQzs7SUFFRCwwREF3QkM7Ozs7O0lBM0NXLHlDQUFxQzs7Ozs7SUFBRSxxQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBBY3RpdmF0aW9uY29kZVNlcnZpY2UgfSBmcm9tICcuL2FjdGl2YXRpb25jb2RlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1CdWlsZGVyLCBWYWxpZGF0b3JzIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbmludGVyZmFjZSBJQWN0aXZhdGVDb2RlIHtcclxuICB2YWx1ZTogYm9vbGVhbjtcclxuICBhY3RpdmF0aW9uQ29kZTogc3RyaW5nO1xyXG4gIG1vZHVsZU5hbWU6IHN0cmluZztcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhcHAtYWN0aXZhdGlvbmNvZGUnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9hY3RpdmF0aW9uLWNvZGUuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2FjdGl2YXRpb24tY29kZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0FjdGl2YXRpb25jb2RlU2VydmljZV1cclxufSlcclxuZXhwb3J0IGNsYXNzIEFjdGl2YXRpb25jb2RlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBpc0Nsb3NlVmlzaWJsZTogdHJ1ZTtcclxuICBASW5wdXQoKSB2YWx1ZTogZmFsc2U7XHJcbiAgQElucHV0KCdub3RldGV4dCcpIG5vdGVUZXh0ID0gJyc7XHJcbiAgQE91dHB1dCgpIG9uQ2xvc2U6IEV2ZW50RW1pdHRlcjxJQWN0aXZhdGVDb2RlPjtcclxuICBwdWJsaWMgbGljZW5jZUFjdGl2YXRpb25Gb3JtOiBGb3JtR3JvdXA7XHJcblxyXG4gIGlzSW52bGFpZENvZGUgPSBmYWxzZTtcclxuICBzdWZmaXhJY29uID0gJy4uL2Fzc2V0cy9pbWFnZXMvdmlzaWJpbGl0eS1ibGFjay0xOGRwLnN2Zyc7XHJcbiAgYWN0aXZhdGlvbkNvZGU6IElBY3RpdmF0ZUNvZGUgPSB7IHZhbHVlOiB0cnVlLCBhY3RpdmF0aW9uQ29kZTogJycsIG1vZHVsZU5hbWU6ICcnIH07XHJcbiAgbG9hZFNwaW5uZXIgPSBmYWxzZTtcclxuXHJcbiAgQFZpZXdDaGlsZCgnYWN0aXZhdGlvbmRpYWxvZycsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaGVscGVyOiBBY3RpdmF0aW9uY29kZVNlcnZpY2UsIHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyKSB7XHJcbiAgICB0aGlzLm9uQ2xvc2UgPSBuZXcgRXZlbnRFbWl0dGVyPElBY3RpdmF0ZUNvZGU+KCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7XHJcbiAgICAgIGFjdGl2YXRpb25Db2RlVmFsOiBbJycsIFZhbGlkYXRvcnMucmVxdWlyZWRdXHJcbiAgICB9KTtcclxuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUubW9kdWxlTmFtZSA9IHRoaXMubmFtZTtcclxuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUudmFsdWUgPSB0aGlzLnZhbHVlO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VBY3RpdmF0aW9uRGlhbG9nID0gKCkgPT4ge1xyXG4gICAgdGhpcy5zdWZmaXhJY29uID0gJy4uL2Fzc2V0cy9pbWFnZXMvdmlzaWJpbGl0eS1ibGFjay0xOGRwLnN2Zyc7XHJcbiAgICB0aGlzLmFjdGl2YXRpb25Db2RlLmFjdGl2YXRpb25Db2RlID0gJyc7XHJcbiAgICB0aGlzLmFjdGl2YXRpb25Db2RlLnZhbHVlID0gZmFsc2U7XHJcbiAgICB0aGlzLm9uQ2xvc2UuZW1pdCh0aGlzLmFjdGl2YXRpb25Db2RlKTtcclxuICB9XHJcblxyXG4gIGFjdGl2YXRpb25Db2RlQmx1ckV2ZW50ID0gKHZhbHVlKSA9PiB7XHJcbiAgICBsZXQgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignLnN1ZmZpeEVsZW1lbnQnKTtcclxuXHJcbiAgICBpZiAodGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uaW52YWxpZCB8fCAhdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHMuYWN0aXZhdGlvbkNvZGVWYWwudmFsaWQpIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmxpY2VuY2VBY3RpdmF0aW9uRm9ybS5jb250cm9sc1snYWN0aXZhdGlvbkNvZGVWYWwnXS52YWx1ZSAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzWydhY3RpdmF0aW9uQ29kZVZhbCddLnZhbHVlICE9PSAnJykge1xyXG4gICAgICB0aGlzLmxvYWRTcGlubmVyID0gdHJ1ZTtcclxuICAgICAgdGhpcy5hY3RpdmF0aW9uQ29kZS5hY3RpdmF0aW9uQ29kZSA9IHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzWydhY3RpdmF0aW9uQ29kZVZhbCddLnZhbHVlO1xyXG4gICAgICB0aGlzLmhlbHBlci5hY3RpdmF0ZU1vZHVsZUxpY2VuY2UodGhpcy5hY3RpdmF0aW9uQ29kZSkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgIHRoaXMubG9hZFNwaW5uZXIgPSBmYWxzZTtcclxuICAgICAgICByZXNwb25zZS5hY3RpdmF0aW9uQ29kZSA9IHRoaXMuYWN0aXZhdGlvbkNvZGUuYWN0aXZhdGlvbkNvZGU7XHJcbiAgICAgICAgaWYgKHJlc3BvbnNlICE9PSB1bmRlZmluZWQgJiYgcmVzcG9uc2UuaXNWYWxpZENvZGUpIHtcclxuICAgICAgICAgIHRoaXMub25DbG9zZS5lbWl0KHJlc3BvbnNlKTtcclxuICAgICAgICAgIHRoaXMuaXNJbnZsYWlkQ29kZSA9IGZhbHNlO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLmlzSW52bGFpZENvZGUgPSB0cnVlO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmNsb3NlQWN0aXZhdGlvbkRpYWxvZygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG5cclxuICBnZXQgYWN0aXZhdGlvbkNvZGVDdHJsKCkge1xyXG4gICAgcmV0dXJuIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmdldCgnYWN0aXZhdGlvbkNvZGVWYWwnKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==