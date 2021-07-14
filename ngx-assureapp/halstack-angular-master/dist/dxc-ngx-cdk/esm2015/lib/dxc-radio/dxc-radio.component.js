import { Component, Input, Output, HostBinding, } from "@angular/core";
import { EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty } from '@angular/cdk/coercion';
export class DxcRadioComponent {
    constructor(utils) {
        this.utils = utils;
        this.defaultInputs = new BehaviorSubject({
            checked: false,
            disabled: false,
            label: null,
            name: "",
            required: false,
            labelPosition: "after",
            margin: null,
            size: "fitContent",
            value: null,
        });
        this.sizes = {
            small: "120px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset",
        };
        this.onChange = new EventEmitter();
    }
    get checked() {
        return this._checked;
    }
    set checked(value) {
        this._checked = coerceBooleanProperty(value);
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get required() {
        return this._required;
    }
    set required(value) {
        this._required = coerceBooleanProperty(value);
    }
    ngOnChanges(changes) {
        this.renderedChecked = this.checked;
        this.labelPosition === "before" ? "before" : "after";
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    ngOnInit() {
        this.renderedChecked = this.checked;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    onValueChange($event) {
        this.onChange.emit($event.source.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.source.checked;
        }
        else {
            $event.source.checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
    }
    setTextAlign(labelPosition) {
        if (labelPosition === "before") {
            return css `
        text-align: end;
      `;
        }
    }
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;
      ${this.utils.getMargins(inputs.margin)}
      ${this.calculateWidth(inputs)}
      mat-radio-button {
        width: 100%;
        &.cdk-focused:not(.mat-radio-disabled) {
          .mat-radio-label {
            .mat-radio-container {
              .mat-radio-outer-circle {
                outline: -webkit-focus-ring-color auto 1px;
                outline-color: var(--radio-focusColor);
              }
            }
          }
        }
        .mat-radio-label {
          white-space: normal;
          display: inline-flex;
          align-items: center;
          .mat-radio-label-content {
            padding: 0px !important;
            width: calc(100% - 50px);
            ${this.setTextAlign(inputs.labelPosition)}
            color: var(--radio-fontColor);
            font-family: var(--fontFamily);
          }
          .mat-radio-required {
            margin-right: 1px;
          }
          .mat-radio-container {
            ${inputs.labelPosition === "after"
            ? css `
                  margin-right: 15px;
                  margin-left: 15px;
                  margin-top: 10px;
                  margin-bottom: 10px;
                `
            : inputs.labelPosition === "before"
                ? css `
                  margin-left: 15px;
                  margin-right: 15px;
                  margin-top: 10px;
                  margin-bottom: 10px;
                `
                : css ``}
            .mat-radio-inner-circle {
              background-color: var(--radio-color);
            }
            .mat-radio-outer-circle {
              border-color: var(--radio-color);
            }
            .mat-radio-frame {
              border-radius: 4px;
            }
          }
        }

        &.mat-radio-disabled {
          .mat-radio-label {
            .mat-radio-outer-circle{
              border-color: var(--radio-disabledColor);
            }
            .mat-radio-inner-circle{
              background-color: var(--radio-disabledColor);
            }
            .mat-radio-label-content{
              color: var(--radio-disabledFontColor);
              font-family: var(--fontFamily);
            }
            cursor: not-allowed;
          }
        }
      }
    `;
    }
    ngOnDestroy() {
        this.utils = null;
    }
}
DxcRadioComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-radio",
                template: "<mat-radio-button\r\n  disableRipple\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'after'\"\r\n  [disabled]=\"disabled\"\r\n  [name]=\"name\"\r\n  [required]=\"required\"\r\n  (change)=\"onValueChange($event)\"\r\n  [checked]=\"renderedChecked\"\r\n  [value]=\"value\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'before' ? 'label-before' : 'label-after'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-radio-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-radio-button>\r\n",
                providers: [CssUtils]
            },] }
];
DxcRadioComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcRadioComponent.propDecorators = {
    checked: [{ type: Input }],
    disabled: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    required: [{ type: Input }],
    labelPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    value: [{ type: Input }],
    onChange: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXJhZGlvLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXJhZGlvL2R4Yy1yYWRpby5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFdBQVcsR0FFWixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzdDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBTzlELE1BQU0sT0FBTyxpQkFBaUI7SUFzRTVCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBaENuQyxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLE9BQU8sRUFBRSxLQUFLO1lBQ2QsUUFBUSxFQUFFLEtBQUs7WUFDZixLQUFLLEVBQUUsSUFBSTtZQUNYLElBQUksRUFBRSxFQUFFO1lBQ1IsUUFBUSxFQUFFLEtBQUs7WUFDZixhQUFhLEVBQUUsT0FBTztZQUN0QixNQUFNLEVBQUUsSUFBSTtZQUNaLElBQUksRUFBRSxZQUFZO1lBQ2xCLEtBQUssRUFBRSxJQUFJO1NBQ1osQ0FBQyxDQUFDO1FBRUgsVUFBSyxHQUFHO1lBQ04sS0FBSyxFQUFFLE9BQU87WUFDZCxNQUFNLEVBQUUsT0FBTztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFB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cnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1yYWRpb1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXJhZGlvLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjUmFkaW9Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGNoZWNrZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fY2hlY2tlZDtcclxuICB9XHJcbiAgc2V0IGNoZWNrZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2NoZWNrZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9jaGVja2VkO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRpc2FibGVkKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Rpc2FibGVkO1xyXG4gIH1cclxuICBzZXQgZGlzYWJsZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2Rpc2FibGVkID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfZGlzYWJsZWQ7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KClcclxuICBnZXQgcmVxdWlyZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fcmVxdWlyZWQ7XHJcbiAgfVxyXG4gIHNldCByZXF1aXJlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fcmVxdWlyZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9yZXF1aXJlZDtcclxuICBASW5wdXQoKSBsYWJlbFBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHZhbHVlOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT47XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgcmVuZGVyZWRDaGVja2VkOiBib29sZWFuO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGNoZWNrZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBuYW1lOiBcIlwiLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgbGFiZWxQb3NpdGlvbjogXCJhZnRlclwiLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCIsXHJcbiAgICB2YWx1ZTogbnVsbCxcclxuICB9KTtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCIxMjBweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCIsXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIHRoaXMucmVuZGVyZWRDaGVja2VkID0gdGhpcy5jaGVja2VkO1xyXG5cclxuICAgIHRoaXMubGFiZWxQb3NpdGlvbiA9PT0gXCJiZWZvcmVcIiA/IFwiYmVmb3JlXCIgOiBcImFmdGVyXCI7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge1xyXG4gICAgdGhpcy5vbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXIoKTtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZENoZWNrZWQgPSB0aGlzLmNoZWNrZWQ7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgb25WYWx1ZUNoYW5nZSgkZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KCRldmVudC5zb3VyY2UuY2hlY2tlZCk7XHJcblxyXG4gICAgaWYgKHRoaXMuY2hlY2tlZCA9PT0gdW5kZWZpbmVkIHx8IHRoaXMuY2hlY2tlZCA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9ICRldmVudC5zb3VyY2UuY2hlY2tlZDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgICRldmVudC5zb3VyY2UuY2hlY2tlZCA9IHRoaXMucmVuZGVyZWRDaGVja2VkO1xyXG4gICAgICAkZXZlbnQuc291cmNlLl9pbnB1dEVsZW1lbnQubmF0aXZlRWxlbWVudC5jaGVja2VkID0gdGhpcy5yZW5kZXJlZENoZWNrZWQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXRUZXh0QWxpZ24obGFiZWxQb3NpdGlvbikge1xyXG4gICAgaWYgKGxhYmVsUG9zaXRpb24gPT09IFwiYmVmb3JlXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB0ZXh0LWFsaWduOiBlbmQ7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICBtYXQtcmFkaW8tYnV0dG9uIHtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAmLmNkay1mb2N1c2VkOm5vdCgubWF0LXJhZGlvLWRpc2FibGVkKSB7XHJcbiAgICAgICAgICAubWF0LXJhZGlvLWxhYmVsIHtcclxuICAgICAgICAgICAgLm1hdC1yYWRpby1jb250YWluZXIge1xyXG4gICAgICAgICAgICAgIC5tYXQtcmFkaW8tb3V0ZXItY2lyY2xlIHtcclxuICAgICAgICAgICAgICAgIG91dGxpbmU6IC13ZWJraXQtZm9jdXMtcmluZy1jb2xvciBhdXRvIDFweDtcclxuICAgICAgICAgICAgICAgIG91dGxpbmUtY29sb3I6IHZhcigtLXJhZGlvLWZvY3VzQ29sb3IpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LXJhZGlvLWxhYmVsIHtcclxuICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICAubWF0LXJhZGlvLWxhYmVsLWNvbnRlbnQge1xyXG4gICAgICAgICAgICBwYWRkaW5nOiAwcHggIWltcG9ydGFudDtcclxuICAgICAgICAgICAgd2lkdGg6IGNhbGMoMTAwJSAtIDUwcHgpO1xyXG4gICAgICAgICAgICAke3RoaXMuc2V0VGV4dEFsaWduKGlucHV0cy5sYWJlbFBvc2l0aW9uKX1cclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXJhZGlvLWZvbnRDb2xvcik7XHJcbiAgICAgICAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5tYXQtcmFkaW8tcmVxdWlyZWQge1xyXG4gICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDFweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5tYXQtcmFkaW8tY29udGFpbmVyIHtcclxuICAgICAgICAgICAgJHtpbnB1dHMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiXHJcbiAgICAgICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgICAgIG1hcmdpbi1yaWdodDogMTVweDtcclxuICAgICAgICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDE1cHg7XHJcbiAgICAgICAgICAgICAgICAgIG1hcmdpbi10b3A6IDEwcHg7XHJcbiAgICAgICAgICAgICAgICAgIG1hcmdpbi1ib3R0b206IDEwcHg7XHJcbiAgICAgICAgICAgICAgICBgXHJcbiAgICAgICAgICAgICAgOiBpbnB1dHMubGFiZWxQb3NpdGlvbiA9PT0gXCJiZWZvcmVcIlxyXG4gICAgICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgICAgICBtYXJnaW4tbGVmdDogMTVweDtcclxuICAgICAgICAgICAgICAgICAgbWFyZ2luLXJpZ2h0OiAxNXB4O1xyXG4gICAgICAgICAgICAgICAgICBtYXJnaW4tdG9wOiAxMHB4O1xyXG4gICAgICAgICAgICAgICAgICBtYXJnaW4tYm90dG9tOiAxMHB4O1xyXG4gICAgICAgICAgICAgICAgYFxyXG4gICAgICAgICAgICAgIDogY3NzYGB9XHJcbiAgICAgICAgICAgIC5tYXQtcmFkaW8taW5uZXItY2lyY2xlIHtcclxuICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1yYWRpby1jb2xvcik7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgLm1hdC1yYWRpby1vdXRlci1jaXJjbGUge1xyXG4gICAgICAgICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tcmFkaW8tY29sb3IpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIC5tYXQtcmFkaW8tZnJhbWUge1xyXG4gICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDRweDtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJi5tYXQtcmFkaW8tZGlzYWJsZWQge1xyXG4gICAgICAgICAgLm1hdC1yYWRpby1sYWJlbCB7XHJcbiAgICAgICAgICAgIC5tYXQtcmFkaW8tb3V0ZXItY2lyY2xle1xyXG4gICAgICAgICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tcmFkaW8tZGlzYWJsZWRDb2xvcik7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgLm1hdC1yYWRpby1pbm5lci1jaXJjbGV7XHJcbiAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tcmFkaW8tZGlzYWJsZWRDb2xvcik7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgLm1hdC1yYWRpby1sYWJlbC1jb250ZW50e1xyXG4gICAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1yYWRpby1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICAgICAgZm9udC1mYW1pbHk6IHZhcigtLWZvbnRGYW1pbHkpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLnV0aWxzID0gbnVsbDtcclxuICB9XHJcbn1cclxuIl19