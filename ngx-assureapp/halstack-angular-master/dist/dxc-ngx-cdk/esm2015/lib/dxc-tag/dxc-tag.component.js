import { Component, Input, Output, EventEmitter, ElementRef, ViewChildren, QueryList, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { css } from "emotion";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
import { ContentChildren, ChangeDetectorRef } from '@angular/core';
import { DxcTagIconComponent } from './dxc-tag-icon/dxc-tag-icon.component';
export class DxcTagComponent {
    constructor(utils, cdRef) {
        this.utils = utils;
        this.cdRef = cdRef;
        this.isHovered = false;
        this.onClick = new EventEmitter();
        this.isClickDefined = false;
        this.styledLink = css `
    text-decoration: none;
    outline: none;
  `;
        this.styledButton = css `
    background: none;
    border: none;
    padding: 0;
    cursor: pointer;
    outline: 0;
    font-family: inherit;
    font-family: var(--fontFamily);
  `;
        this.defaultInputs = new BehaviorSubject({
            size: "fitContent",
            iconSrc: null,
            iconBgColor: "black",
            label: false,
            linkHref: null,
            labelPosition: "after",
            margin: null,
            newWindow: false,
            tabIndexValue: 0
        });
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset",
        };
        this.tagLabel = css `
    padding: 0px 30px;
    font-size: 14px;
    text-transform: uppercase;
    letter-spacing: 1px;
    color: black;
    flex-grow: 1;
    text-align: center;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
  `;
    }
    get newWindow() {
        return this._newWindow;
    }
    set newWindow(value) {
        this._newWindow = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        this.isClickDefined = this.onClick.observers.length > 0;
        this.styleDxcTag = `${this.setDxcTagDynamicStyle(this.defaultInputs.getValue())}`;
        this.tagContent = `${this.setTagContentDynamicStyle(this.defaultInputs.getValue())}`;
        this.iconContainer = `${this.setIconContainerDynamicStyle(this.defaultInputs.getValue())}`;
        this.shadowDepth = this.getShadowDepth();
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.styleDxcTag = `${this.setDxcTagDynamicStyle(this.defaultInputs.getValue())}`;
        this.tagContent = `${this.setTagContentDynamicStyle(this.defaultInputs.getValue())}`;
        this.iconContainer = `${this.setIconContainerDynamicStyle(this.defaultInputs.getValue())}`;
        this.shadowDepth = this.getShadowDepth();
    }
    ngAfterViewInit() {
        if (this.dxcTagIcon.length !== 0) {
            this.iconSrc = "";
        }
        this.setStyleDxcBox();
        this.cdRef.detectChanges();
    }
    setStyleDxcBox() {
        this.dxcBox.toArray().forEach((el) => {
            el.nativeElement.style.border = "0px solid";
            if (!this.label && this.size == "small") {
                el.nativeElement.style.width = "48px";
            }
        });
    }
    mouseEnter() {
        this.isHovered = true;
        this.shadowDepth = this.getShadowDepth();
    }
    mouseLeave() {
        this.isHovered = false;
        this.shadowDepth = this.getShadowDepth();
    }
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    getShadowDepth() {
        return this.isHovered &&
            (this.isClickDefined ||
                (this.linkHref !== null && this.linkHref !== undefined))
            ? "2"
            : "1";
    }
    setDxcTagDynamicStyle(input) {
        return css `
      display: inline-flex;
      ${this.isClickDefined ||
            (this.linkHref !== null && this.linkHref !== undefined)
            ? css `
            cursor: pointer;
          `
            : css `
            cursor: unset;
          `};
      ${this.utils.getMargins(input.margin)};
    `;
    }
    setTagContentDynamicStyle(input) {
        return css `
      display: inline-flex;
      align-items: center;
      background-color: var(--tag-backgroundColor);
      ${this.utils.calculateWidth(this.sizes, input)};
      ${input.labelPosition &&
            input.labelPosition != null &&
            input.labelPosition === "before"
            ? css `
            flex-direction: row-reverse;
          `
            : css `
            flex-direction: row;
          `};
    `;
    }
    setIconContainerDynamicStyle(input) {
        return css `
      height: 43px;
      display: inline-flex;
      width: 48px;
      justify-content: center;
      ${input.iconBgColor
            ? css `
            background: ${input.iconBgColor};
          `
            : css `
            background: black;
          `}
      dxc-tag-icon{
        img,svg{
          padding: 10px 12px;
          height: 23px;
        }
      }
    `;
    }
}
DxcTagComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tag",
                template: "<div\r\n  [class]=\"styleDxcTag\"\r\n  (mouseenter)=\"mouseEnter()\"\r\n  (mouseleave)=\"mouseLeave()\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <button\r\n    *ngIf=\"isClickDefined == true && linkHref == null\"\r\n    [class]=\"styledButton\"\r\n  >\r\n    <dxc-box [size]=\"size\" [shadowDepth]=\"shadowDepth\" #dxcBox>\r\n      <div [class]=\"tagContent\" [tabindex]=\"tabIndexValue\">\r\n        <div [class]=\"iconContainer\">\r\n          <ng-container *ngTemplateOutlet=\"dxcTagIcon\"></ng-container> \r\n          <img src=\"{{ iconSrc }}\" class=\"tagIcon\" *ngIf=\"iconSrc\"/>\r\n        </div>\r\n        <div\r\n          [class]=\"tagLabel\"\r\n          *ngIf=\"size !== 'small' && (label !== undefined || label !== null)\"\r\n        >\r\n          {{ label }}\r\n        </div>\r\n      </div>\r\n    </dxc-box>\r\n  </button>\r\n  <dxc-box\r\n    *ngIf=\"linkHref == null && isClickDefined == false\"\r\n    [size]=\"size\"\r\n    [shadowDepth]=\"shadowDepth\"\r\n    #dxcBox\r\n  >\r\n    <div [class]=\"tagContent\">\r\n      <div [class]=\"iconContainer\">\r\n        <ng-container *ngTemplateOutlet=\"dxcTagIcon\"></ng-container> \r\n        <img src=\"{{ iconSrc }}\" class=\"tagIcon\" *ngIf=\"iconSrc\"/>\r\n      </div>\r\n      <div\r\n        [class]=\"tagLabel\"\r\n        *ngIf=\"size !== 'small' && (label !== undefined || label !== null)\"\r\n      >\r\n        {{ label }}\r\n      </div>\r\n    </div>\r\n  </dxc-box>\r\n\r\n  <div *ngIf=\"linkHref != null\">\r\n    <a\r\n      [class]=\"styledLink\"\r\n      href=\"{{ linkHref }}\"\r\n      [target]=\"newWindow ? '_blank' : '_self'\"\r\n    >\r\n      <dxc-box [size]=\"size\" [shadowDepth]=\"shadowDepth\" #dxcBox>\r\n        <div [class]=\"tagContent\" [tabindex]=\"tabIndexValue\">\r\n          <div [class]=\"iconContainer\">\r\n            <ng-container *ngTemplateOutlet=\"dxcTagIcon\"></ng-container> \r\n            <img src=\"{{ iconSrc }}\" class=\"tagIcon\" *ngIf=\"iconSrc\"/>\r\n          </div>\r\n          <div\r\n            [class]=\"tagLabel\"\r\n            *ngIf=\"size !== 'small' && (label !== undefined || label !== null)\"\r\n          >\r\n            {{ label }}\r\n          </div>\r\n        </div>\r\n      </dxc-box>\r\n    </a>\r\n  </div>\r\n</div>\r\n<ng-template #dxcTagIcon><ng-content select=\"dxc-tag-icon\"></ng-content></ng-template>",
                providers: [CssUtils],
                styles: [".tagIcon{height:23px;padding:10px 12px}"]
            },] }
];
DxcTagComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef }
];
DxcTagComponent.propDecorators = {
    size: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconBgColor: [{ type: Input }],
    label: [{ type: Input }],
    labelPosition: [{ type: Input }],
    linkHref: [{ type: Input }],
    margin: [{ type: Input }],
    newWindow: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onClick: [{ type: Output }],
    dxcBox: [{ type: ViewChildren, args: ["dxcBox", { read: ElementRef },] }],
    dxcTagIcon: [{ type: ContentChildren, args: [DxcTagIconComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy10YWcvZHhjLXRhZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFFWixVQUFVLEVBQ1YsWUFBWSxFQUNaLFNBQVMsR0FDVixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUscUJBQXFCLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUNwRixPQUFPLEVBQUUsZUFBZSxFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ25FLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBUTVFLE1BQU0sT0FBTyxlQUFlO0lBc0UxQixZQUFvQixLQUFlLEVBQVMsS0FBd0I7UUFBaEQsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFTLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBckVwRSxjQUFTLEdBQUcsS0FBSyxDQUFDO1FBMEJSLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBZXZCLGVBQVUsR0FBVyxHQUFHLENBQUE7OztHQUd2QixDQUFDO1FBRUYsaUJBQVksR0FBVyxHQUFHLENBQUE7Ozs7Ozs7O0dBUXpCLENBQUM7UUFFRixrQkFBYSxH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QUFRLENBQUM7O2FBQ3RCOzs7WUFYUSxRQUFRO1lBR1MsaUJBQWlCOzs7bUJBWXhDLEtBQUs7c0JBQ0wsS0FBSzswQkFDTCxLQUFLO29CQUNMLEtBQUs7NEJBQ0wsS0FBSzt1QkFDTCxLQUFLO3FCQUNMLEtBQUs7d0JBQ0wsS0FBSzs0QkFRTCxLQUFLO3NCQVNMLE1BQU07cUJBWU4sWUFBWSxTQUFDLFFBQVEsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUU7eUJBRTNDLGVBQWUsU0FBQyxtQkFBbUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIEVsZW1lbnRSZWYsXHJcbiAgVmlld0NoaWxkcmVuLFxyXG4gIFF1ZXJ5TGlzdCxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBjb2VyY2VCb29sZWFuUHJvcGVydHksIGNvZXJjZU51bWJlclByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuaW1wb3J0IHsgQ29udGVudENoaWxkcmVuLCBDaGFuZ2VEZXRlY3RvclJlZiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBEeGNUYWdJY29uQ29tcG9uZW50IH0gZnJvbSAnLi9keGMtdGFnLWljb24vZHhjLXRhZy1pY29uLmNvbXBvbmVudCc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdGFnXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdGFnLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy10YWcuY29tcG9uZW50LmNzc1wiXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWdDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIGlzSG92ZXJlZCA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25CZ0NvbG9yOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbFBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGlua0hyZWY6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBuZXdXaW5kb3coKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fbmV3V2luZG93O1xyXG4gIH1cclxuICBzZXQgbmV3V2luZG93KHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9uZXdXaW5kb3cgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9uZXdXaW5kb3c7XHJcbiAgQElucHV0KClcclxuICBnZXQgdGFiSW5kZXhWYWx1ZSgpOiBudW1iZXIge1xyXG4gICAgcmV0dXJuIHRoaXMuX3RhYkluZGV4VmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0YWJJbmRleFZhbHVlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3RhYkluZGV4VmFsdWUgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3RhYkluZGV4VmFsdWU7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIGlzQ2xpY2tEZWZpbmVkID0gZmFsc2U7XHJcblxyXG4gIHN0eWxlRHhjVGFnOiBzdHJpbmc7XHJcblxyXG4gIHRhZ0NvbnRlbnQ6IHN0cmluZztcclxuXHJcbiAgaWNvbkNvbnRhaW5lcjogc3RyaW5nO1xyXG5cclxuICBzaGFkb3dEZXB0aDogc3RyaW5nO1xyXG5cclxuICBAVmlld0NoaWxkcmVuKFwiZHhjQm94XCIsIHsgcmVhZDogRWxlbWVudFJlZiB9KSBkeGNCb3g6IFF1ZXJ5TGlzdDxFbGVtZW50UmVmPjtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNUYWdJY29uQ29tcG9uZW50KVxyXG4gIGR4Y1RhZ0ljb246IFF1ZXJ5TGlzdDxEeGNUYWdJY29uQ29tcG9uZW50PjtcclxuXHJcbiAgc3R5bGVkTGluazogc3RyaW5nID0gY3NzYFxyXG4gICAgdGV4dC1kZWNvcmF0aW9uOiBub25lO1xyXG4gICAgb3V0bGluZTogbm9uZTtcclxuICBgO1xyXG5cclxuICBzdHlsZWRCdXR0b246IHN0cmluZyA9IGNzc2BcclxuICAgIGJhY2tncm91bmQ6IG5vbmU7XHJcbiAgICBib3JkZXI6IG5vbmU7XHJcbiAgICBwYWRkaW5nOiAwO1xyXG4gICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgb3V0bGluZTogMDtcclxuICAgIGZvbnQtZmFtaWx5OiBpbmhlcml0O1xyXG4gICAgZm9udC1mYW1pbHk6IHZhcigtLWZvbnRGYW1pbHkpO1xyXG4gIGA7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCIsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgaWNvbkJnQ29sb3I6IFwiYmxhY2tcIixcclxuICAgIGxhYmVsOiBmYWxzZSxcclxuICAgIGxpbmtIcmVmOiBudWxsLFxyXG4gICAgbGFiZWxQb3NpdGlvbjogXCJhZnRlclwiLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgbmV3V2luZG93OiBmYWxzZSxcclxuICAgIHRhYkluZGV4VmFsdWU6IDBcclxuICB9KTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscyxwcml2YXRlIGNkUmVmOiBDaGFuZ2VEZXRlY3RvclJlZikge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzQ2xpY2tEZWZpbmVkID0gdGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwO1xyXG4gICAgdGhpcy5zdHlsZUR4Y1RhZyA9IGAke3RoaXMuc2V0RHhjVGFnRHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy50YWdDb250ZW50ID0gYCR7dGhpcy5zZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5pY29uQ29udGFpbmVyID0gYCR7dGhpcy5zZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5zdHlsZUR4Y1RhZyA9IGAke3RoaXMuc2V0RHhjVGFnRHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy50YWdDb250ZW50ID0gYCR7dGhpcy5zZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5pY29uQ29udGFpbmVyID0gYCR7dGhpcy5zZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIGlmKHRoaXMuZHhjVGFnSWNvbi5sZW5ndGggIT09IDApe1xyXG4gICAgICB0aGlzLmljb25TcmMgPSBcIlwiO1xyXG4gICAgfVxyXG4gICAgdGhpcy5zZXRTdHlsZUR4Y0JveCgpO1xyXG4gICAgdGhpcy5jZFJlZi5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgfVxyXG5cclxuICBzZXRTdHlsZUR4Y0JveCgpIHtcclxuICAgIHRoaXMuZHhjQm94LnRvQXJyYXkoKS5mb3JFYWNoKChlbCkgPT4ge1xyXG4gICAgICAoZWwubmF0aXZlRWxlbWVudCBhcyBIVE1MRWxlbWVudCkuc3R5bGUuYm9yZGVyID0gXCIwcHggc29saWRcIjtcclxuICAgICAgaWYoIXRoaXMubGFiZWwgJiYgdGhpcy5zaXplID09IFwic21hbGxcIil7XHJcbiAgICAgICAgKGVsLm5hdGl2ZUVsZW1lbnQgYXMgSFRNTEVsZW1lbnQpLnN0eWxlLndpZHRoID0gXCI0OHB4XCJcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBtb3VzZUVudGVyKCkge1xyXG4gICAgdGhpcy5pc0hvdmVyZWQgPSB0cnVlO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcblxyXG4gIG1vdXNlTGVhdmUoKSB7XHJcbiAgICB0aGlzLmlzSG92ZXJlZCA9IGZhbHNlO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCIsXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgZ2V0U2hhZG93RGVwdGgoKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmlzSG92ZXJlZCAmJlxyXG4gICAgICAodGhpcy5pc0NsaWNrRGVmaW5lZCB8fFxyXG4gICAgICAgICh0aGlzLmxpbmtIcmVmICE9PSBudWxsICYmIHRoaXMubGlua0hyZWYgIT09IHVuZGVmaW5lZCkpXHJcbiAgICAgID8gXCIyXCJcclxuICAgICAgOiBcIjFcIjtcclxuICB9XHJcblxyXG4gIHNldER4Y1RhZ0R5bmFtaWNTdHlsZShpbnB1dDogYW55KSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgJHt0aGlzLmlzQ2xpY2tEZWZpbmVkIHx8XHJcbiAgICAgICh0aGlzLmxpbmtIcmVmICE9PSBudWxsICYmIHRoaXMubGlua0hyZWYgIT09IHVuZGVmaW5lZClcclxuICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgYFxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICBjdXJzb3I6IHVuc2V0O1xyXG4gICAgICAgICAgYH07XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0Lm1hcmdpbil9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldFRhZ0NvbnRlbnREeW5hbWljU3R5bGUoaW5wdXQ6IGFueSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXRhZy1iYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXQpfTtcclxuICAgICAgJHtpbnB1dC5sYWJlbFBvc2l0aW9uICYmXHJcbiAgICAgIGlucHV0LmxhYmVsUG9zaXRpb24gIT0gbnVsbCAmJlxyXG4gICAgICBpbnB1dC5sYWJlbFBvc2l0aW9uID09PSBcImJlZm9yZVwiXHJcbiAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICAgIGBcclxuICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdztcclxuICAgICAgICAgIGB9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldEljb25Db250YWluZXJEeW5hbWljU3R5bGUoaW5wdXQ6IGFueSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgaGVpZ2h0OiA0M3B4O1xyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgd2lkdGg6IDQ4cHg7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAke2lucHV0Lmljb25CZ0NvbG9yXHJcbiAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6ICR7aW5wdXQuaWNvbkJnQ29sb3J9O1xyXG4gICAgICAgICAgYFxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kOiBibGFjaztcclxuICAgICAgICAgIGB9XHJcbiAgICAgIGR4Yy10YWctaWNvbntcclxuICAgICAgICBpbWcsc3Zne1xyXG4gICAgICAgICAgcGFkZGluZzogMTBweCAxMnB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHRhZ0xhYmVsOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBwYWRkaW5nOiAwcHggMzBweDtcclxuICAgIGZvbnQtc2l6ZTogMTRweDtcclxuICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICBsZXR0ZXItc3BhY2luZzogMXB4O1xyXG4gICAgY29sb3I6IGJsYWNrO1xyXG4gICAgZmxleC1ncm93OiAxO1xyXG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xyXG4gICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgd2hpdGUtc3BhY2U6IG5vd3JhcDtcclxuICBgO1xyXG59XHJcbiJdfQ==