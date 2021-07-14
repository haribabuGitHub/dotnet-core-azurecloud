import { DxcActivationcodeService } from './dxc-activationcode.service';
import { FormBuilder, Validators } from '@angular/forms';
import { Component, Input, Output, EventEmitter, ElementRef, ViewChild } from '@angular/core';
export class DxcActivationcodeComponent {
    constructor(helper, fb) {
        this.helper = helper;
        this.fb = fb;
        this.noteText = '';
        this.isInvlaidCode = false;
        this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
        this.activationCode = { value: true, activationCode: '', moduleName: '' };
        this.loadSpinner = false;
        this.closeActivationDialog = () => {
            this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
            this.activationCode.activationCode = '';
            this.activationCode.value = false;
            this.onClose.emit(this.activationCode);
        };
        this.activationCodeBlurEvent = (value) => {
            let el = this.field.nativeElement.querySelector('.suffixElement');
            if (this.licenceActivationForm.invalid || !this.licenceActivationForm.controls.activationCodeVal.valid) {
                return false;
            }
            if (this.licenceActivationForm.controls['activationCodeVal'].value !== undefined &&
                this.licenceActivationForm.controls['activationCodeVal'].value !== '') {
                this.loadSpinner = true;
                this.activationCode.activationCode = this.licenceActivationForm.controls['activationCodeVal'].value;
                this.helper.activateModuleLicence(this.activationCode).subscribe((response) => {
                    this.loadSpinner = false;
                    response.activationCode = this.activationCode.activationCode;
                    if (response !== undefined && response.isValidCode) {
                        this.onClose.emit(response);
                        this.isInvlaidCode = false;
                    }
                    else {
                        this.isInvlaidCode = true;
                    }
                });
            }
            else {
                this.closeActivationDialog();
            }
        };
        this.onClose = new EventEmitter();
    }
    ngOnInit() {
        this.licenceActivationForm = this.fb.group({
            activationCodeVal: ['', Validators.required]
        });
        this.activationCode.moduleName = this.name;
        this.activationCode.value = this.value;
    }
    get activationCodeCtrl() {
        return this.licenceActivationForm.get('activationCodeVal');
    }
}
DxcActivationcodeComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-activationcode',
                template: "<dxc-dialog #activationdialog arialabelledby=\"lblActivationCode\" [isCloseVisible]=\"isCloseVisible\"\r\n  (onCloseClick)=\"closeActivationDialog()\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\">\r\n    <div class=\"modal-header\">\r\n      <dxc-label id=\"lblActivationCode\" [text]=\"'Activation Code -'+ label\"></dxc-label>\r\n    </div>\r\n    <form [formGroup]=\"licenceActivationForm\">\r\n      <div class=\"modal-body\">\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12 text-right mr-3\">\r\n            <dxc-button  size=\"small\" mode=\"secondary\" [title]=\"'Validate'\" (onClick)=\"activationCodeBlurEvent($event)\">\r\n              <dxc-button-icon>\r\n                <span class=\"icon-dxc-wrapper\">\r\n                  <mat-icon class=\"mat-icon material-icons\">check_circle_outline</mat-icon>\r\n                </span>\r\n              </dxc-button-icon>\r\n            </dxc-button>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12\">\r\n            <dxc-label [text]=\"label\" required=\"true\" id=\"lbl_activationCodeVal\"></dxc-label>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-11\">\r\n            <div>\r\n              <dxc-input-text id=\"activationCodeVal\" arialabelledby=\"lbl_activationCodeVal\" type=\"text\"\r\n                [isMasked]=\"'true'\" formControlName=\"activationCodeVal\" class=\"displayrow\" size=\"fillParent\"\r\n                [className]=\"activationCodeCtrl.errors?.required ? 'displayrow classinavlid' : 'displayrow classvalid'\">\r\n              </dxc-input-text>\r\n              <dxc-show-errors [attr.tabindex]=\"licenceActivationForm.get('activationCodeVal').value != '' ? -1 : 0\"\r\n                [control]=\"licenceActivationForm.controls.activationCodeVal\"></dxc-show-errors>\r\n            </div>\r\n          </div>\r\n          <div class=\"col-md-1\" style=\"text-align: center;\r\n        top: 14px;\">\r\n            <span class=\"material-icons\" style=\"color: red\" *ngIf=\"isInvlaidCode\">\r\n              error_outline\r\n            </span>\r\n            <!-- <mat-spinner strokeWidth=\"2\" value=\"100\" ProgressSpinnerMode=\"indeterminate\" diameter=\"20\">\r\n            </mat-spinner> -->\r\n          </div>\r\n        </div>\r\n        <div class=\"row alert alert-info\" tabindex=\"0\" *ngIf=\"noteText !== ''\">\r\n          <p>{{noteText}}</p>\r\n        </div>\r\n      </div>\r\n    </form>\r\n  </div>\r\n</dxc-dialog>\r\n",
                providers: [DxcActivationcodeService],
                styles: [".btnValidate{cursor:pointer;font-size:32px}"]
            },] }
];
DxcActivationcodeComponent.ctorParameters = () => [
    { type: DxcActivationcodeService },
    { type: FormBuilder }
];
DxcActivationcodeComponent.propDecorators = {
    label: [{ type: Input }],
    name: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    value: [{ type: Input }],
    noteText: [{ type: Input, args: ['notetext',] }],
    onClose: [{ type: Output }],
    field: [{ type: ViewChild, args: ['activationdialog', { read: ElementRef, static: false },] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFjdGl2YXRpb24tY29kZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1hY3RpdmF0aW9uLWNvZGUvZHhjLWFjdGl2YXRpb24tY29kZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLHdCQUF3QixFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDeEUsT0FBTyxFQUFhLFdBQVcsRUFBRSxVQUFVLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNwRSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFjdEcsTUFBTSxPQUFPLDBCQUEwQjtJQWlCckMsWUFBb0IsTUFBZ0MsRUFBVSxFQUFlO1FBQXpELFdBQU0sR0FBTixNQUFNLENBQTBCO1FBQVUsT0FBRSxHQUFGLEVBQUUsQ0FBYTtRQVoxRCxhQUFRLEdBQUcsRUFBRSxDQUFDO1FBSWpDLGtCQUFhLEdBQUcsS0FBSyxDQUFDO1FBQ3RCLGVBQVUsR0FBRyw0Q0FBNEMsQ0FBQztRQUMxRCxtQkFBYyxHQUFrQixFQUFFLEtBQUssRUFBRSxJQUFJLEVBQUUsY0FBYyxFQUFFLEVBQUUsRUFBRSxVQUFVLEVBQUUsRUFBRSxFQUFFLENBQUM7UUFDcEYsZ0JBQVcsR0FBRyxLQUFLLENBQUM7UUFpQnBCLDBCQUFxQixHQUFHLEdBQUcsRUFBRTtZQUMzQixJQUFJLENBQUMsVUFBVSxHQUFHLDRDQUE0QyxDQUFDO1lBQy9ELElBQUksQ0FBQyxjQUFjLENBQUMsY0FBYyxHQUFHLEVBQUUsQ0FBQztZQUN4QyxJQUFJLENBQUMsY0FBYyxDQUFDLEtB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eyBEeGNBY3RpdmF0aW9uY29kZVNlcnZpY2UgfSBmcm9tICcuL2R4Yy1hY3RpdmF0aW9uY29kZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycyB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgRWxlbWVudFJlZiwgVmlld0NoaWxkIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5pbnRlcmZhY2UgSUFjdGl2YXRlQ29kZSB7XHJcbiAgdmFsdWU6IGJvb2xlYW47XHJcbiAgYWN0aXZhdGlvbkNvZGU6IHN0cmluZztcclxuICBtb2R1bGVOYW1lOiBzdHJpbmc7XHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWFjdGl2YXRpb25jb2RlJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLWFjdGl2YXRpb24tY29kZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLWFjdGl2YXRpb24tY29kZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0R4Y0FjdGl2YXRpb25jb2RlU2VydmljZV1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0FjdGl2YXRpb25jb2RlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBpc0Nsb3NlVmlzaWJsZTogdHJ1ZTtcclxuICBASW5wdXQoKSB2YWx1ZTogZmFsc2U7XHJcbiAgQElucHV0KCdub3RldGV4dCcpIG5vdGVUZXh0ID0gJyc7XHJcbiAgQE91dHB1dCgpIG9uQ2xvc2U6IEV2ZW50RW1pdHRlcjxJQWN0aXZhdGVDb2RlPjtcclxuICBwdWJsaWMgbGljZW5jZUFjdGl2YXRpb25Gb3JtOiBGb3JtR3JvdXA7XHJcblxyXG4gIGlzSW52bGFpZENvZGUgPSBmYWxzZTtcclxuICBzdWZmaXhJY29uID0gJy4uL2Fzc2V0cy9pbWFnZXMvdmlzaWJpbGl0eS1ibGFjay0xOGRwLnN2Zyc7XHJcbiAgYWN0aXZhdGlvbkNvZGU6IElBY3RpdmF0ZUNvZGUgPSB7IHZhbHVlOiB0cnVlLCBhY3RpdmF0aW9uQ29kZTogJycsIG1vZHVsZU5hbWU6ICcnIH07XHJcbiAgbG9hZFNwaW5uZXIgPSBmYWxzZTtcclxuXHJcbiAgQFZpZXdDaGlsZCgnYWN0aXZhdGlvbmRpYWxvZycsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaGVscGVyOiBEeGNBY3RpdmF0aW9uY29kZVNlcnZpY2UsIHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyKSB7XHJcbiAgICB0aGlzLm9uQ2xvc2UgPSBuZXcgRXZlbnRFbWl0dGVyPElBY3RpdmF0ZUNvZGU+KCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7XHJcbiAgICAgIGFjdGl2YXRpb25Db2RlVmFsOiBbJycsIFZhbGlkYXRvcnMucmVxdWlyZWRdXHJcbiAgICB9KTtcclxuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUubW9kdWxlTmFtZSA9IHRoaXMubmFtZTtcclxuICAgIHRoaXMuYWN0aXZhdGlvbkNvZGUudmFsdWUgPSB0aGlzLnZhbHVlO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VBY3RpdmF0aW9uRGlhbG9nID0gKCkgPT4ge1xyXG4gICAgdGhpcy5zdWZmaXhJY29uID0gJy4uL2Fzc2V0cy9pbWFnZXMvdmlzaWJpbGl0eS1ibGFjay0xOGRwLnN2Zyc7XHJcbiAgICB0aGlzLmFjdGl2YXRpb25Db2RlLmFjdGl2YXRpb25Db2RlID0gJyc7XHJcbiAgICB0aGlzLmFjdGl2YXRpb25Db2RlLnZhbHVlID0gZmFsc2U7XHJcbiAgICB0aGlzLm9uQ2xvc2UuZW1pdCh0aGlzLmFjdGl2YXRpb25Db2RlKTtcclxuICB9XHJcblxyXG4gIGFjdGl2YXRpb25Db2RlQmx1ckV2ZW50ID0gKHZhbHVlKSA9PiB7XHJcbiAgICBsZXQgZWwgPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignLnN1ZmZpeEVsZW1lbnQnKTtcclxuXHJcbiAgICBpZiAodGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uaW52YWxpZCB8fCAhdGhpcy5saWNlbmNlQWN0aXZhdGlvbkZvcm0uY29udHJvbHMuYWN0aXZhdGlvbkNvZGVWYWwudmFsaWQpIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmxpY2VuY2VBY3RpdmF0aW9uRm9ybS5jb250cm9sc1snYWN0aXZhdGlvbkNvZGVWYWwnXS52YWx1ZSAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzWydhY3RpdmF0aW9uQ29kZVZhbCddLnZhbHVlICE9PSAnJykge1xyXG4gICAgICB0aGlzLmxvYWRTcGlubmVyID0gdHJ1ZTtcclxuICAgICAgdGhpcy5hY3RpdmF0aW9uQ29kZS5hY3RpdmF0aW9uQ29kZSA9IHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmNvbnRyb2xzWydhY3RpdmF0aW9uQ29kZVZhbCddLnZhbHVlO1xyXG4gICAgICB0aGlzLmhlbHBlci5hY3RpdmF0ZU1vZHVsZUxpY2VuY2UodGhpcy5hY3RpdmF0aW9uQ29kZSkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgIHRoaXMubG9hZFNwaW5uZXIgPSBmYWxzZTtcclxuICAgICAgICByZXNwb25zZS5hY3RpdmF0aW9uQ29kZSA9IHRoaXMuYWN0aXZhdGlvbkNvZGUuYWN0aXZhdGlvbkNvZGU7XHJcbiAgICAgICAgaWYgKHJlc3BvbnNlICE9PSB1bmRlZmluZWQgJiYgcmVzcG9uc2UuaXNWYWxpZENvZGUpIHtcclxuICAgICAgICAgIHRoaXMub25DbG9zZS5lbWl0KHJlc3BvbnNlKTtcclxuICAgICAgICAgIHRoaXMuaXNJbnZsYWlkQ29kZSA9IGZhbHNlO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLmlzSW52bGFpZENvZGUgPSB0cnVlO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmNsb3NlQWN0aXZhdGlvbkRpYWxvZygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG5cclxuICBnZXQgYWN0aXZhdGlvbkNvZGVDdHJsKCkge1xyXG4gICAgcmV0dXJuIHRoaXMubGljZW5jZUFjdGl2YXRpb25Gb3JtLmdldCgnYWN0aXZhdGlvbkNvZGVWYWwnKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==