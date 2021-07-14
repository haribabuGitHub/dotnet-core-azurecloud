import { Component, Input, Output, EventEmitter, HostBinding, ChangeDetectorRef, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { css } from "emotion";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
import { ToggleGroupService } from "./services/toggleGroup.service";
export class DxcToggleGroupComponent {
    constructor(utils, service, cdRef) {
        this.utils = utils;
        this.service = service;
        this.cdRef = cdRef;
        this._multiple = false;
        this._disabled = false;
        this.onChange = new EventEmitter();
        this.selectedOptions = [];
        this.defaultInputs = new BehaviorSubject({
            multiple: false,
            disabled: false,
            margin: null,
            tabIndexValue: 0
        });
    }
    get multiple() {
        return this._multiple;
    }
    set multiple(value) {
        this._multiple = coerceBooleanProperty(value);
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        this.styledDxcToggleGroup = `${this.setDxcToggleGroupDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngAfterViewInit() {
        if (this.value || this.value === "") {
            this.getSelectedByValue();
        }
        this.service.values.subscribe((valuesSelected) => {
            if (valuesSelected && valuesSelected[0]) {
                this.selectedOptions = valuesSelected;
            }
            else {
                this.selectedOptions = [];
            }
        });
        this.service.selected.subscribe((selected) => {
            this.valueChanged(selected);
        });
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.styledDxcToggleGroup = `${this.setDxcToggleGroupDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.value || this.value === "") {
            this.getSelectedByValue();
        }
        this.service.setTabIndexValue(this.disabled ? -1 : this.tabIndexValue);
    }
    getSelectedByValue() {
        this.selectedOptions = [];
        if (this.value !== "") {
            if (Array.isArray(this.value)) {
                this.selectedOptions = this.value;
            }
            else {
                this.selectedOptions.push(this.value);
            }
        }
        this.service.setValues(this.selectedOptions);
        this.cdRef.detectChanges();
    }
    valueChanged(newSelected) {
        if (!this.disabled) {
            const selectedValues = [];
            if (this.value || this.value === "") {
                if (this.multiple) {
                    this.selectedOptions.map((value) => {
                        if (newSelected && value !== newSelected) {
                            selectedValues.push(value);
                        }
                    });
                }
                if (!this.selectedOptions.includes(newSelected)) {
                    selectedValues.push(newSelected);
                }
            }
            else {
                if (newSelected &&
                    this.selectedOptions &&
                    this.selectedOptions.includes(newSelected)) {
                    const index = this.selectedOptions.indexOf(newSelected);
                    this.selectedOptions.splice(index, 1);
                }
                else {
                    if (this.multiple && newSelected) {
                        this.selectedOptions.push(newSelected);
                    }
                    else {
                        this.selectedOptions = [newSelected];
                    }
                }
                this.selectedOptions.map((value) => {
                    selectedValues.push(value);
                });
                this.service.setValues(selectedValues);
            }
            if (newSelected && this.multiple && selectedValues && selectedValues[0]) {
                this.onChange.emit(selectedValues);
            }
            else if (newSelected) {
                this.onChange.emit(selectedValues[0] || "");
            }
            this.cdRef.detectChanges();
        }
    }
    disabledStyles() {
        if (this.disabled) {
            return css `
        dxc-toggle {
          background: var(--toggle-disabledUnselectedBackgroundColor) !important;
          color: var(--toggle-disabledUnselectedFontColor) !important;
          .toggleContent{
            outline: none;
          }
          &:hover {
            cursor: not-allowed;
          }
          &.selected {
            background: var(--toggle-disabledSelectedBackgroundColor) !important;
            color: var(--toggle-disabledSelectedFontColor) !important;
          }
        }
      `;
        }
        else {
            return css `
        dxc-toggle {
          &:hover {
            cursor: pointer;
          }
          &:hover {
            background: var(--toggle-unselectedBackgroundHoverColor);
            color: var(--toggle-unselectedHoverFontColor);
          }
          &.selected {
            background: var(--toggle-selectedBackgroundColor);
            color: var(--toggle-selectedFontColor);
            &:hover {
              background: var(--toggle-selectedHoverBackgroundColor);
              color: var(--toggle-selectedHoverFontColor);
            }
          }
        }
      `;
        }
    }
    setDxcToggleGroupDynamicStyle(inputs) {
        return css `
      display: flex;
      align-items: center;
      height: 43px;
      width: fit-content;
      border-radius: 4px;
      overflow: hidden;
      ${this.utils.getMargins(inputs.margin)}

      ${this.disabledStyles()}
        dxc-toggle {
        height: 100%;
        display: flex;
        background: var(--toggle-unselectedBackgroundColor);
        color: var(--toggle-unselectedFontColor);

        .toggleContent {
          height: 100%;
          display: flex;
          align-items: center;
          .label {
            margin: 12px 30px;
            letter-spacing: 1.25px;
            font: normal 14px  font-family: var(--fontFamily);
          }
          dxc-toggle-icon {
            display: flex;
          }
          .icon {
            width: 24px;
            height: 24px;
            margin: 10px 12px;
          }
        }
      }
    `;
    }
}
DxcToggleGroupComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-togglegroup",
                template: "<ng-content></ng-content>",
                providers: [CssUtils, ToggleGroupService]
            },] }
];
DxcToggleGroupComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ToggleGroupService },
    { type: ChangeDetectorRef }
];
DxcToggleGroupComponent.propDecorators = {
    multiple: [{ type: Input }],
    disabled: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    margin: [{ type: Input }],
    value: [{ type: Input }],
    onChange: [{ type: Output }],
    styledDxcToggleGroup: [{ type: HostBinding, args: ["class",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRvZ2dsZUdyb3VwLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXRvZ2dsZUdyb3VwL2R4Yy10b2dnbGVHcm91cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFFWixXQUFXLEVBQ1gsaUJBQWlCLEdBQ2xCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3BGLE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBUXBFLE1BQU0sT0FBTyx1QkFBdUI7SUF1Q2xDLFlBQ1UsS0FBZSxFQUNmLE9BQTJCLEVBQzNCLEtBQXdCO1FBRnhCLFVBQUssR0FBTCxLQUFLLENBQVU7UUFDZixZQUFPLEdBQVAsT0FBTyxDQUFvQjtRQUMzQixVQUFLLEdBQUwsS0FBSyxDQUFtQjtRQWxDMUIsY0FBUyxHQUFHLEtBQUssQ0FBQztRQVFsQixjQUFTLEdBQUcsS0FBSyxDQUFDO1FBV1QsYUFBUSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBRXZFLG9CQUFlLEdBQUcsRUFBRSxDQUFDO1FBSXJCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsUUFBUSxFQUFFLEtBQUs7WUFDZixRQUFRLEVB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Ozs7Ozs7Ozs7Ozs7O09Ba0JULENBQUM7U0FDSDtJQUNILENBQUM7SUFFRCw2QkFBNkIsQ0FBQyxNQUFXO1FBQ3ZDLE9BQU8sR0FBRyxDQUFBOzs7Ozs7O1FBT04sSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQzs7UUFFcEMsSUFBSSxDQUFDLGNBQWMsRUFBRTs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7S0EwQnhCLENBQUM7SUFDSixDQUFDOzs7WUEvTkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxpQkFBaUI7Z0JBQzNCLHFDQUErQztnQkFFL0MsU0FBUyxFQUFFLENBQUMsUUFBUSxFQUFFLGtCQUFrQixDQUFDO2FBQzFDOzs7WUFWUSxRQUFRO1lBR1Isa0JBQWtCO1lBTnpCLGlCQUFpQjs7O3VCQWVoQixLQUFLO3VCQVFMLEtBQUs7NEJBUUwsS0FBSztxQkFRTCxLQUFLO29CQUNMLEtBQUs7dUJBQ0wsTUFBTTttQ0FJTixXQUFXLFNBQUMsT0FBTyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5LCBjb2VyY2VOdW1iZXJQcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcbmltcG9ydCB7IFRvZ2dsZUdyb3VwU2VydmljZSB9IGZyb20gXCIuL3NlcnZpY2VzL3RvZ2dsZUdyb3VwLnNlcnZpY2VcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10b2dnbGVncm91cFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXRvZ2dsZUdyb3VwLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlscywgVG9nZ2xlR3JvdXBTZXJ2aWNlXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RvZ2dsZUdyb3VwQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKVxyXG4gIGdldCBtdWx0aXBsZSgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9tdWx0aXBsZTtcclxuICB9XHJcbiAgc2V0IG11bHRpcGxlKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9tdWx0aXBsZSA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX211bHRpcGxlID0gZmFsc2U7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGlzYWJsZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fZGlzYWJsZWQ7XHJcbiAgfVxyXG4gIHNldCBkaXNhYmxlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZGlzYWJsZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9kaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRhYkluZGV4VmFsdWUoKTogbnVtYmVyIHtcclxuICAgIHJldHVybiB0aGlzLl90YWJJbmRleFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGFiSW5kZXhWYWx1ZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl90YWJJbmRleFZhbHVlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF90YWJJbmRleFZhbHVlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWU6IGFueTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBzZWxlY3RlZE9wdGlvbnMgPSBbXTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgc3R5bGVkRHhjVG9nZ2xlR3JvdXA7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbXVsdGlwbGU6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMFxyXG4gIH0pO1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsXHJcbiAgICBwcml2YXRlIHNlcnZpY2U6IFRvZ2dsZUdyb3VwU2VydmljZSxcclxuICAgIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmXHJcbiAgKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuc3R5bGVkRHhjVG9nZ2xlR3JvdXAgPSBgJHt0aGlzLnNldER4Y1RvZ2dsZUdyb3VwRHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgaWYgKHRoaXMudmFsdWUgfHwgdGhpcy52YWx1ZSA9PT0gXCJcIikge1xyXG4gICAgICB0aGlzLmdldFNlbGVjdGVkQnlWYWx1ZSgpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5zZXJ2aWNlLnZhbHVlcy5zdWJzY3JpYmUoKHZhbHVlc1NlbGVjdGVkKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZXNTZWxlY3RlZCAmJiB2YWx1ZXNTZWxlY3RlZFswXSkge1xyXG4gICAgICAgIHRoaXMuc2VsZWN0ZWRPcHRpb25zID0gdmFsdWVzU2VsZWN0ZWQ7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5zZWxlY3RlZE9wdGlvbnMgPSBbXTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgdGhpcy5zZXJ2aWNlLnNlbGVjdGVkLnN1YnNjcmliZSgoc2VsZWN0ZWQpID0+IHtcclxuICAgICAgdGhpcy52YWx1ZUNoYW5nZWQoc2VsZWN0ZWQpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKSB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuc3R5bGVkRHhjVG9nZ2xlR3JvdXAgPSBgJHt0aGlzLnNldER4Y1RvZ2dsZUdyb3VwRHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgaWYgKHRoaXMudmFsdWUgfHwgdGhpcy52YWx1ZSA9PT0gXCJcIikge1xyXG4gICAgICB0aGlzLmdldFNlbGVjdGVkQnlWYWx1ZSgpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5zZXJ2aWNlLnNldFRhYkluZGV4VmFsdWUodGhpcy5kaXNhYmxlZCA/IC0xIDogdGhpcy50YWJJbmRleFZhbHVlKTtcclxuICB9XHJcblxyXG4gIGdldFNlbGVjdGVkQnlWYWx1ZSgpIHtcclxuICAgIHRoaXMuc2VsZWN0ZWRPcHRpb25zID0gW107XHJcbiAgICBpZiAodGhpcy52YWx1ZSAhPT0gXCJcIikge1xyXG4gICAgICBpZiAoQXJyYXkuaXNBcnJheSh0aGlzLnZhbHVlKSkge1xyXG4gICAgICAgIHRoaXMuc2VsZWN0ZWRPcHRpb25zID0gdGhpcy52YWx1ZTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLnNlbGVjdGVkT3B0aW9ucy5wdXNoKHRoaXMudmFsdWUpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLnNlcnZpY2Uuc2V0VmFsdWVzKHRoaXMuc2VsZWN0ZWRPcHRpb25zKTtcclxuICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHZhbHVlQ2hhbmdlZChuZXdTZWxlY3RlZDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAoIXRoaXMuZGlzYWJsZWQpIHtcclxuICAgICAgY29uc3Qgc2VsZWN0ZWRWYWx1ZXMgPSBbXTtcclxuICAgICAgaWYgKHRoaXMudmFsdWUgfHwgdGhpcy52YWx1ZSA9PT0gXCJcIikge1xyXG4gICAgICAgIGlmICh0aGlzLm11bHRpcGxlKSB7XHJcbiAgICAgICAgICB0aGlzLnNlbGVjdGVkT3B0aW9ucy5tYXAoKHZhbHVlKSA9PiB7XHJcbiAgICAgICAgICAgIGlmIChuZXdTZWxlY3RlZCAmJiB2YWx1ZSAhPT0gbmV3U2VsZWN0ZWQpIHtcclxuICAgICAgICAgICAgICBzZWxlY3RlZFZhbHVlcy5wdXNoKHZhbHVlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmICghdGhpcy5zZWxlY3RlZE9wdGlvbnMuaW5jbHVkZXMobmV3U2VsZWN0ZWQpKSB7XHJcbiAgICAgICAgICBzZWxlY3RlZFZhbHVlcy5wdXNoKG5ld1NlbGVjdGVkKTtcclxuICAgICAgICB9XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgaWYgKFxyXG4gICAgICAgICAgbmV3U2VsZWN0ZWQgJiZcclxuICAgICAgICAgIHRoaXMuc2VsZWN0ZWRPcHRpb25zICYmXHJcbiAgICAgICAgICB0aGlzLnNlbGVjdGVkT3B0aW9ucy5pbmNsdWRlcyhuZXdTZWxlY3RlZClcclxuICAgICAgICApIHtcclxuICAgICAgICAgIGNvbnN0IGluZGV4ID0gdGhpcy5zZWxlY3RlZE9wdGlvbnMuaW5kZXhPZihuZXdTZWxlY3RlZCk7XHJcbiAgICAgICAgICB0aGlzLnNlbGVjdGVkT3B0aW9ucy5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICBpZiAodGhpcy5tdWx0aXBsZSAmJiBuZXdTZWxlY3RlZCkge1xyXG4gICAgICAgICAgICB0aGlzLnNlbGVjdGVkT3B0aW9ucy5wdXNoKG5ld1NlbGVjdGVkKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWRPcHRpb25zID0gW25ld1NlbGVjdGVkXTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgdGhpcy5zZWxlY3RlZE9wdGlvbnMubWFwKCh2YWx1ZSkgPT4ge1xyXG4gICAgICAgICAgc2VsZWN0ZWRWYWx1ZXMucHVzaCh2YWx1ZSk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgdGhpcy5zZXJ2aWNlLnNldFZhbHVlcyhzZWxlY3RlZFZhbHVlcyk7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKG5ld1NlbGVjdGVkICYmIHRoaXMubXVsdGlwbGUgJiYgc2VsZWN0ZWRWYWx1ZXMgJiYgc2VsZWN0ZWRWYWx1ZXNbMF0pIHtcclxuICAgICAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoc2VsZWN0ZWRWYWx1ZXMpO1xyXG4gICAgICB9IGVsc2UgaWYgKG5ld1NlbGVjdGVkKSB7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZS5lbWl0KHNlbGVjdGVkVmFsdWVzWzBdIHx8IFwiXCIpO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZGlzYWJsZWRTdHlsZXMoKSB7XHJcbiAgICBpZiAodGhpcy5kaXNhYmxlZCkge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGR4Yy10b2dnbGUge1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tdG9nZ2xlLWRpc2FibGVkVW5zZWxlY3RlZEJhY2tncm91bmRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS10b2dnbGUtZGlzYWJsZWRVbnNlbGVjdGVkRm9udENvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgLnRvZ2dsZUNvbnRlbnR7XHJcbiAgICAgICAgICAgIG91dGxpbmU6IG5vbmU7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgICYuc2VsZWN0ZWQge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS10b2dnbGUtZGlzYWJsZWRTZWxlY3RlZEJhY2tncm91bmRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXRvZ2dsZS1kaXNhYmxlZFNlbGVjdGVkRm9udENvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgZHhjLXRvZ2dsZSB7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXRvZ2dsZS11bnNlbGVjdGVkQmFja2dyb3VuZEhvdmVyQ29sb3IpO1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0tdG9nZ2xlLXVuc2VsZWN0ZWRIb3ZlckZvbnRDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmLnNlbGVjdGVkIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tdG9nZ2xlLXNlbGVjdGVkQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXRvZ2dsZS1zZWxlY3RlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXRvZ2dsZS1zZWxlY3RlZEhvdmVyQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICAgICAgICBjb2xvcjogdmFyKC0tdG9nZ2xlLXNlbGVjdGVkSG92ZXJGb250Q29sb3IpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2V0RHhjVG9nZ2xlR3JvdXBEeW5hbWljU3R5bGUoaW5wdXRzOiBhbnkpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIGhlaWdodDogNDNweDtcclxuICAgICAgd2lkdGg6IGZpdC1jb250ZW50O1xyXG4gICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG5cclxuICAgICAgJHt0aGlzLmRpc2FibGVkU3R5bGVzKCl9XHJcbiAgICAgICAgZHhjLXRvZ2dsZSB7XHJcbiAgICAgICAgaGVpZ2h0OiAxMDAlO1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tdG9nZ2xlLXVuc2VsZWN0ZWRCYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS10b2dnbGUtdW5zZWxlY3RlZEZvbnRDb2xvcik7XHJcblxyXG4gICAgICAgIC50b2dnbGVDb250ZW50IHtcclxuICAgICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgLmxhYmVsIHtcclxuICAgICAgICAgICAgbWFyZ2luOiAxMnB4IDMwcHg7XHJcbiAgICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAxLjI1cHg7XHJcbiAgICAgICAgICAgIGZvbnQ6IG5vcm1hbCAxNHB4ICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBkeGMtdG9nZ2xlLWljb24ge1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLmljb24ge1xyXG4gICAgICAgICAgICB3aWR0aDogMjRweDtcclxuICAgICAgICAgICAgaGVpZ2h0OiAyNHB4O1xyXG4gICAgICAgICAgICBtYXJnaW46IDEwcHggMTJweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==