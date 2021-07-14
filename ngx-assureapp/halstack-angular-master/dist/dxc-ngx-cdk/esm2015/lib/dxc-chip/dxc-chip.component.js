import { Component, Input, HostBinding, Output, EventEmitter, ContentChildren, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { coerceBooleanProperty, coerceNumberProperty, } from "@angular/cdk/coercion";
import { ChangeDetectorRef, QueryList } from "@angular/core";
import { DxcChipPrefixIconComponent } from "./dxc-chip-prefix-icon/dxc-chip-prefix-icon.component";
import { DxcChipSuffixIconComponent } from "./dxc-chip-suffix-icon/dxc-chip-suffix-icon.component";
export class DxcChipComponent {
    constructor(utils, cdRef) {
        this.utils = utils;
        this.cdRef = cdRef;
        this.hasTabIndexPrefix = false;
        this.hasTabIndexSuffix = false;
        this.suffixIconClick = new EventEmitter();
        this.prefixIconClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            label: "",
            suffixIconSrc: null,
            prefixIconSrc: null,
            disabled: false,
            magin: "",
            tabIndexValue: 0,
        });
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
    ngAfterViewInit() {
        if (this.dxcChipPrefixIcon.length !== 0) {
            this.prefixIconSrc = "";
        }
        if (this.dxcChipSuffixIcon.length !== 0) {
            this.suffixIconSrc = "";
        }
        this.cdRef.detectChanges();
    }
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.prefixIconClick.observers.length <= 0 &&
            this.suffixIconClick.observers.length <= 0) {
            this.tabIndexValue = -1;
        }
    }
    handlePrefrixClick() {
        this.prefixIconClick.emit();
    }
    handleSuffixClick() {
        this.suffixIconClick.emit();
    }
    handlePrefrixKey($event) {
        if ($event.keyCode && $event.keyCode === 32) {
            $event.preventDefault();
            this.prefixIconClick.emit();
        }
    }
    handleSuffixKey($event) {
        if ($event.keyCode && $event.keyCode === 32) {
            $event.preventDefault();
            this.suffixIconClick.emit();
        }
    }
    getDisabledStyleSuffixIcon(disabled) {
        if (disabled) {
            if (this.suffixIconClick.observers.length > 0) {
                return css `
          cursor: not-allowed;
        `;
            }
        }
        else {
            if (this.suffixIconClick.observers.length > 0) {
                return css `
          cursor: pointer;
        `;
            }
        }
        return css `
      cursor: default;
    `;
    }
    getDisabledStylePrefixIcon(disabled) {
        if (disabled) {
            if (this.prefixIconClick.observers.length > 0) {
                return css `
          cursor: not-allowed;
        `;
            }
        }
        else {
            if (this.prefixIconClick.observers.length > 0) {
                return css `
          cursor: pointer;
        `;
            }
        }
        return css `
      cursor: default;
    `;
    }
    getDynamicStyle(inputs) {
        return css `
      height: 22px;
      ${this.utils.getMargins(inputs.margin)}
      display: flex;
      max-width: calc(100% - 40px);
      flex-wrap: nowrap;
      text-overflow: ellipsis;
      border-radius: 48px;
      background-color: ${inputs.disabled
            ? "var(--chip-disabledBackgroundColor)"
            : "var(--chip-backgroundColor)"};
      padding: 10px 20px;
      width: fit-content;
      border: ${inputs.disabled
            ? "1px solid var(--chip-disabledBackgroundColor)"
            : "1px solid var(--chip-outlinedColor)"};
      .labelContainer {
        font-size: 16px;
        font-family: var(--fontFamily);
        line-height: 24px;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
        color: ${inputs.disabled
            ? "var(--chip-disabledFontColor)"
            : "var(--chip-fontColor)"};
      }
      img,
      svg {
        max-width: 24px;
        max-height: 24px;
      }
      .prefixIcon {
        opacity: ${inputs.disabled ? "0.34" : "1"};
        ${this.label ? "margin-right: 10px;" : ""};
        height: 24px;
        width: 24px;
        &:hover {
          ${this.getDisabledStylePrefixIcon(inputs.disabled)};
        }
        &:focus {
          ${this.tabIndexValue === -1 || inputs.disabled
            ? "outline: none;"
            : ""};
        }
      }
      .suffixIcon {
        opacity: ${inputs.disabled ? "0.34" : "1"};
        ${this.label ? "margin-left: 10px;" : ""};
        height: 24px;
        width: 24px;
        &:hover {
          ${this.getDisabledStyleSuffixIcon(inputs.disabled)};
        }
        &:focus {
          ${this.tabIndexValue === -1 || inputs.disabled
            ? "outline: none;"
            : ""};
        }
      }
    `;
    }
}
DxcChipComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-chip",
                template: "<img\r\n  (click)=\"handlePrefrixClick()\"\r\n  [tabindex]=\"tabIndexValue\"\r\n  (keydown)=\"handlePrefrixKey($event)\"\r\n  class=\"prefixIcon\"\r\n  *ngIf=\"prefixIconSrc\"\r\n  src=\"{{ prefixIconSrc }}\"\r\n/>\r\n<span\r\n  class=\"prefixIcon\"\r\n  (click)=\"handlePrefrixClick()\"\r\n  [tabindex]=\"tabIndexValue\"\r\n  (keydown)=\"handlePrefrixKey($event)\"\r\n  *ngIf=\"dxcChipPrefixIcon.length !== 0\"\r\n>\r\n  <ng-content select=\"dxc-chip-prefix-icon\"></ng-content>\r\n</span>\r\n\r\n<span class=\"labelContainer\">{{ label }}</span>\r\n\r\n<span\r\n  (click)=\"handleSuffixClick()\"\r\n  [tabindex]=\"tabIndexValue\"\r\n  (keydown)=\"handleSuffixKey($event)\"\r\n  class=\"suffixIcon\"\r\n  *ngIf=\"dxcChipSuffixIcon.length !== 0\"\r\n>\r\n  <ng-content select=\"dxc-chip-suffix-icon\"></ng-content>\r\n</span>\r\n<img\r\n  (click)=\"handleSuffixClick()\"\r\n  [tabindex]=\"tabIndexValue\"\r\n  (keydown)=\"handleSuffixKey($event)\"\r\n  class=\"suffixIcon\"\r\n  *ngIf=\"suffixIconSrc\"\r\n  src=\"{{ suffixIconSrc }}\"\r\n/>\r\n",
                providers: [CssUtils]
            },] }
];
DxcChipComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef }
];
DxcChipComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    hasTabIndexPrefix: [{ type: HostBinding, args: ["class.hasTabIndexPrefix",] }],
    hasTabIndexSuffix: [{ type: HostBinding, args: ["class.hasTabIndexSuffix",] }],
    label: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    disabled: [{ type: Input }],
    margin: [{ type: Input }],
    suffixIconClick: [{ type: Output }],
    prefixIconClick: [{ type: Output }],
    dxcChipPrefixIcon: [{ type: ContentChildren, args: [DxcChipPrefixIconComponent,] }],
    dxcChipSuffixIcon: [{ type: ContentChildren, args: [DxcChipSuffixIconComponent,] }],
    tabIndexValue: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNoaXAuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtY2hpcC9keGMtY2hpcC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLE1BQU0sRUFDTixZQUFZLEVBRVosZUFBZSxHQUNoQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQ0wscUJBQXFCLEVBQ3JCLG9CQUFvQixHQUNyQixNQUFNLHVCQUF1QixDQUFDO0FBQy9CLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxTQUFTLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDN0QsT0FBTyxFQUFFLDBCQUEwQixFQUFFLE1BQU0sdURBQXVELENBQUM7QUFDbkcsT0FBTyxFQUFFLDBCQUEwQixFQUFFLE1BQU0sdURBQXVELENBQUM7QUFPbkcsTUFBTSxPQUFPLGdCQUFnQjtJQTRDM0IsWUFBb0IsS0FBZSxFQUFVLEtBQXdCO1FBQWpELFVBQUssR0FBTCxLQUFLLENBQVU7UUFBVSxVQUFLLEdBQUwsS0FBSyxDQUFtQjtRQTFDN0Isc0JBQWlCLEdBQVksS0FBSyxDQUFDO1FBQ25DLHNCQUFpQixHQUFZLEtBQUssQ0FBQztRQWNqRSxvQkFBZSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDMUMsb0JBQWUsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBaUJwRCxrQkFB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TCxLQUFLO3FCQVFMLEtBQUs7OEJBRUwsTUFBTTs4QkFDTixNQUFNO2dDQUVOLGVBQWUsU0FBQywwQkFBMEI7Z0NBRzFDLGVBQWUsU0FBQywwQkFBMEI7NEJBRzFDLEtBQUsiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIENvbnRlbnRDaGlsZHJlbixcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQge1xyXG4gIGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSxcclxuICBjb2VyY2VOdW1iZXJQcm9wZXJ0eSxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY2RrL2NvZXJjaW9uXCI7XHJcbmltcG9ydCB7IENoYW5nZURldGVjdG9yUmVmLCBRdWVyeUxpc3QgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBEeGNDaGlwUHJlZml4SWNvbkNvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1jaGlwLXByZWZpeC1pY29uL2R4Yy1jaGlwLXByZWZpeC1pY29uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNDaGlwU3VmZml4SWNvbkNvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1jaGlwLXN1ZmZpeC1pY29uL2R4Yy1jaGlwLXN1ZmZpeC1pY29uLmNvbXBvbmVudFwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWNoaXBcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1jaGlwLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQ2hpcENvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmhhc1RhYkluZGV4UHJlZml4XCIpIGhhc1RhYkluZGV4UHJlZml4OiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuaGFzVGFiSW5kZXhTdWZmaXhcIikgaGFzVGFiSW5kZXhTdWZmaXg6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHN1ZmZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwcmVmaXhJY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGlzYWJsZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fZGlzYWJsZWQ7XHJcbiAgfVxyXG4gIHNldCBkaXNhYmxlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZGlzYWJsZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9kaXNhYmxlZDtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgQE91dHB1dCgpIHN1ZmZpeEljb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwcmVmaXhJY29uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNDaGlwUHJlZml4SWNvbkNvbXBvbmVudClcclxuICBkeGNDaGlwUHJlZml4SWNvbjogUXVlcnlMaXN0PER4Y0NoaXBQcmVmaXhJY29uQ29tcG9uZW50PjtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNDaGlwU3VmZml4SWNvbkNvbXBvbmVudClcclxuICBkeGNDaGlwU3VmZml4SWNvbjogUXVlcnlMaXN0PER4Y0NoaXBTdWZmaXhJY29uQ29tcG9uZW50PjtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgdGFiSW5kZXhWYWx1ZSgpOiBudW1iZXIge1xyXG4gICAgcmV0dXJuIHRoaXMuX3RhYkluZGV4VmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0YWJJbmRleFZhbHVlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3RhYkluZGV4VmFsdWUgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3RhYkluZGV4VmFsdWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbGFiZWw6IFwiXCIsXHJcbiAgICBzdWZmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgcHJlZml4SWNvblNyYzogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIG1hZ2luOiBcIlwiLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMCxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmKSB7fVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5keGNDaGlwUHJlZml4SWNvbi5sZW5ndGggIT09IDApIHtcclxuICAgICAgdGhpcy5wcmVmaXhJY29uU3JjID0gXCJcIjtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLmR4Y0NoaXBTdWZmaXhJY29uLmxlbmd0aCAhPT0gMCkge1xyXG4gICAgICB0aGlzLnN1ZmZpeEljb25TcmMgPSBcIlwiO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jZFJlZi5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLnByZWZpeEljb25DbGljay5vYnNlcnZlcnMubGVuZ3RoIDw9IDAgJiZcclxuICAgICAgdGhpcy5zdWZmaXhJY29uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA8PSAwXHJcbiAgICApIHtcclxuICAgICAgdGhpcy50YWJJbmRleFZhbHVlID0gLTE7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBoYW5kbGVQcmVmcml4Q2xpY2soKSB7XHJcbiAgICB0aGlzLnByZWZpeEljb25DbGljay5lbWl0KCk7XHJcbiAgfVxyXG5cclxuICBoYW5kbGVTdWZmaXhDbGljaygpIHtcclxuICAgIHRoaXMuc3VmZml4SWNvbkNsaWNrLmVtaXQoKTtcclxuICB9XHJcblxyXG4gIGhhbmRsZVByZWZyaXhLZXkoJGV2ZW50KSB7XHJcbiAgICBpZiAoJGV2ZW50LmtleUNvZGUgJiYgJGV2ZW50LmtleUNvZGUgPT09IDMyKSB7XHJcbiAgICAgICRldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgICB0aGlzLnByZWZpeEljb25DbGljay5lbWl0KCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBoYW5kbGVTdWZmaXhLZXkoJGV2ZW50KSB7XHJcbiAgICBpZiAoJGV2ZW50LmtleUNvZGUgJiYgJGV2ZW50LmtleUNvZGUgPT09IDMyKSB7XHJcbiAgICAgICRldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgICB0aGlzLnN1ZmZpeEljb25DbGljay5lbWl0KCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREaXNhYmxlZFN0eWxlU3VmZml4SWNvbihkaXNhYmxlZCkge1xyXG4gICAgaWYgKGRpc2FibGVkKSB7XHJcbiAgICAgIGlmICh0aGlzLnN1ZmZpeEljb25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIGA7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIGlmICh0aGlzLnN1ZmZpeEljb25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgICAgYDtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgY3Vyc29yOiBkZWZhdWx0O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldERpc2FibGVkU3R5bGVQcmVmaXhJY29uKGRpc2FibGVkKSB7XHJcbiAgICBpZiAoZGlzYWJsZWQpIHtcclxuICAgICAgaWYgKHRoaXMucHJlZml4SWNvbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgYDtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgaWYgKHRoaXMucHJlZml4SWNvbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICBgO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBjdXJzb3I6IGRlZmF1bHQ7XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgaGVpZ2h0OiAyMnB4O1xyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgbWF4LXdpZHRoOiBjYWxjKDEwMCUgLSA0MHB4KTtcclxuICAgICAgZmxleC13cmFwOiBub3dyYXA7XHJcbiAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICBib3JkZXItcmFkaXVzOiA0OHB4O1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAke2lucHV0cy5kaXNhYmxlZFxyXG4gICAgICAgID8gXCJ2YXIoLS1jaGlwLWRpc2FibGVkQmFja2dyb3VuZENvbG9yKVwiXHJcbiAgICAgICAgOiBcInZhcigtLWNoaXAtYmFja2dyb3VuZENvbG9yKVwifTtcclxuICAgICAgcGFkZGluZzogMTBweCAyMHB4O1xyXG4gICAgICB3aWR0aDogZml0LWNvbnRlbnQ7XHJcbiAgICAgIGJvcmRlcjogJHtpbnB1dHMuZGlzYWJsZWRcclxuICAgICAgICA/IFwiMXB4IHNvbGlkIHZhcigtLWNoaXAtZGlzYWJsZWRCYWNrZ3JvdW5kQ29sb3IpXCJcclxuICAgICAgICA6IFwiMXB4IHNvbGlkIHZhcigtLWNoaXAtb3V0bGluZWRDb2xvcilcIn07XHJcbiAgICAgIC5sYWJlbENvbnRhaW5lciB7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICBsaW5lLWhlaWdodDogMjRweDtcclxuICAgICAgICB3aGl0ZS1zcGFjZTogbm93cmFwO1xyXG4gICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgY29sb3I6ICR7aW5wdXRzLmRpc2FibGVkXHJcbiAgICAgICAgICA/IFwidmFyKC0tY2hpcC1kaXNhYmxlZEZvbnRDb2xvcilcIlxyXG4gICAgICAgICAgOiBcInZhcigtLWNoaXAtZm9udENvbG9yKVwifTtcclxuICAgICAgfVxyXG4gICAgICBpbWcsXHJcbiAgICAgIHN2ZyB7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAyNHB4O1xyXG4gICAgICAgIG1heC1oZWlnaHQ6IDI0cHg7XHJcbiAgICAgIH1cclxuICAgICAgLnByZWZpeEljb24ge1xyXG4gICAgICAgIG9wYWNpdHk6ICR7aW5wdXRzLmRpc2FibGVkID8gXCIwLjM0XCIgOiBcIjFcIn07XHJcbiAgICAgICAgJHt0aGlzLmxhYmVsID8gXCJtYXJnaW4tcmlnaHQ6IDEwcHg7XCIgOiBcIlwifTtcclxuICAgICAgICBoZWlnaHQ6IDI0cHg7XHJcbiAgICAgICAgd2lkdGg6IDI0cHg7XHJcbiAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAke3RoaXMuZ2V0RGlzYWJsZWRTdHlsZVByZWZpeEljb24oaW5wdXRzLmRpc2FibGVkKX07XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgICAgJHt0aGlzLnRhYkluZGV4VmFsdWUgPT09IC0xIHx8IGlucHV0cy5kaXNhYmxlZFxyXG4gICAgICAgICAgICA/IFwib3V0bGluZTogbm9uZTtcIlxyXG4gICAgICAgICAgICA6IFwiXCJ9O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuc3VmZml4SWNvbiB7XHJcbiAgICAgICAgb3BhY2l0eTogJHtpbnB1dHMuZGlzYWJsZWQgPyBcIjAuMzRcIiA6IFwiMVwifTtcclxuICAgICAgICAke3RoaXMubGFiZWwgPyBcIm1hcmdpbi1sZWZ0OiAxMHB4O1wiIDogXCJcIn07XHJcbiAgICAgICAgaGVpZ2h0OiAyNHB4O1xyXG4gICAgICAgIHdpZHRoOiAyNHB4O1xyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgJHt0aGlzLmdldERpc2FibGVkU3R5bGVTdWZmaXhJY29uKGlucHV0cy5kaXNhYmxlZCl9O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgICR7dGhpcy50YWJJbmRleFZhbHVlID09PSAtMSB8fCBpbnB1dHMuZGlzYWJsZWRcclxuICAgICAgICAgICAgPyBcIm91dGxpbmU6IG5vbmU7XCJcclxuICAgICAgICAgICAgOiBcIlwifTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==