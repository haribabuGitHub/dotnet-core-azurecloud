import { Component, Input, Output, EventEmitter, HostBinding, } from "@angular/core";
import { css } from "emotion";
export class DxcHeaderDropdownComponent {
    constructor() {
        this.iconPosition = "before";
        this.optionsIconPosition = "before";
        this.label = "";
        this.onSelectOption = new EventEmitter();
    }
    ngOnInit() {
        this.triggerStyles = this.triggerButtonStyles();
    }
    ngOnChanges() {
        this.triggerStyles = this.triggerButtonStyles();
    }
    handleSelect($event) {
        this.onSelectOption.emit($event);
    }
    triggerButtonStyles() {
        return css `
      dxc-dropdown {
        .menu-buttom-label {
          font-family: var(--fontFamily);
          color: var(--header-fontColor) !important;
        }
        button {
          background-color: transparent !important;
        }
      }
    `;
    }
}
DxcHeaderDropdownComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-header-dropdown",
                template: "<dxc-dropdown\r\n  [optionsIconPosition]=\"optionsIconPosition\"\r\n  [iconPosition]=\"iconPosition\"\r\n  [label]=\"label\"\r\n  [name]=\"name\"\r\n  [caretHidden]=\"caretHidden\"\r\n  [margin]=\"margin\"\r\n  [size]=\"size\"\r\n></dxc-dropdown>\r\n"
            },] }
];
DxcHeaderDropdownComponent.ctorParameters = () => [];
DxcHeaderDropdownComponent.propDecorators = {
    triggerStyles: [{ type: HostBinding, args: ["class",] }],
    options: [{ type: Input }],
    name: [{ type: Input }],
    iconPosition: [{ type: Input }],
    optionsIconPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    expandOnHover: [{ type: Input }],
    caretHidden: [{ type: Input }],
    iconSrc: [{ type: Input }],
    label: [{ type: Input }],
    onSelectOption: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci1kcm9wZG93bi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1oZWFkZXIvZHhjLWhlYWRlci1kcm9wZG93bi9keGMtaGVhZGVyLWRyb3Bkb3duLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsR0FHWixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBTzlCLE1BQU0sT0FBTywwQkFBMEI7SUFjckM7UUFWZ0IsaUJBQVksR0FBVyxRQUFRLENBQUM7UUFDaEMsd0JBQW1CLEdBQVcsUUFBUSxDQUFDO1FBTXZDLFVBQUssR0FBVyxFQUFFLENBQUM7UUFDbEIsbUJBQWMsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQUU5RCxDQUFDO0lBRWhCLFFBQVE7UUFDTixJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksQ0FBQyxtQkFBbUIsRUFBRSxDQUFDO0lBQ2xELENBQUM7SUFFTSxXQUFXO1FBQ2hCLElBQUksQ0FBQyxhQUFhLEdBQUcsSUFBSSxDQUFDLG1CQUFtQixFQUFFLENBQUM7SUFDbEQsQ0FBQztJQUVELFlBQVksQ0FBQyxNQUFNO1FBQ2pCLElBQUksQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ25DLENBQUM7SUFFRCxtQkFBbUI7UUFDakIsT0FBTyxHQUFHLENBQUE7Ozs7Ozs7Ozs7S0FVVCxDQUFDO0lBQ0osQ0FBQzs7O1lBN0NGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUscUJBQXFCO2dCQUMvQixzUUFBbUQ7YUFFcEQ7Ozs7NEJBRUUsV0FBVyxTQUFDLE9BQU87c0JBQ25CLEtBQUs7bUJBQ0wsS0FBSzsyQkFDTCxLQUFLO2tDQUNMLEtBQUs7cUJBQ0wsS0FBSzttQkFDTCxLQUFLOzRCQUNMLEtBQUs7MEJBQ0wsS0FBSztzQkFDTCxLQUFLO29CQUNMLEtBQUs7NkJBQ0wsTUFBTSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtaGVhZGVyLWRyb3Bkb3duXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtaGVhZGVyLWRyb3Bkb3duLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0hlYWRlckRyb3Bkb3duQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSB0cmlnZ2VyU3R5bGVzO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXTtcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIG9wdGlvbnNJY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBhbnk7XHJcbiAgQElucHV0KCkgZXhwYW5kT25Ib3ZlcjogYm9vbGVhbjtcclxuICBASW5wdXQoKSBjYXJldEhpZGRlbjogYm9vbGVhbjtcclxuICBASW5wdXQoKSBwdWJsaWMgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogc3RyaW5nID0gXCJcIjtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uU2VsZWN0T3B0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy50cmlnZ2VyU3R5bGVzID0gdGhpcy50cmlnZ2VyQnV0dG9uU3R5bGVzKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7XHJcbiAgICB0aGlzLnRyaWdnZXJTdHlsZXMgPSB0aGlzLnRyaWdnZXJCdXR0b25TdHlsZXMoKTtcclxuICB9XHJcblxyXG4gIGhhbmRsZVNlbGVjdCgkZXZlbnQpIHtcclxuICAgIHRoaXMub25TZWxlY3RPcHRpb24uZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgdHJpZ2dlckJ1dHRvblN0eWxlcygpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGR4Yy1kcm9wZG93biB7XHJcbiAgICAgICAgLm1lbnUtYnV0dG9tLWxhYmVsIHtcclxuICAgICAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS1oZWFkZXItZm9udENvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgIH1cclxuICAgICAgICBidXR0b24ge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdHJhbnNwYXJlbnQgIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==