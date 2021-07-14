import { Component, Input, Output, HostBinding, ViewChild, ElementRef, EventEmitter, ChangeDetectorRef, Inject, Optional } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty, coerceNumberProperty, } from "@angular/cdk/coercion";
import { BackgroundProviderService } from "../background-provider/service/background-provider.service";
export class DxcCardComponent {
    constructor(utils, cdRef, bgProviderService) {
        this.utils = utils;
        this.cdRef = cdRef;
        this.bgProviderService = bgProviderService;
        this._imageCover = false;
        this.onClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            imageSrc: null,
            imagePosition: "before",
            imagePadding: null,
            imageCover: false,
            imageBgColor: "black",
            margin: null,
            linkHref: null,
            tabIndexValue: 0,
        });
    }
    get imageCover() {
        return this._imageCover;
    }
    set imageCover(value) {
        this._imageCover = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnChanges(changes) {
        if (this.onClick.observers.length <= 0 && !this.linkHref) {
            this.tabIndexValue = -1;
        }
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngOnInit() {
        var _a, _b;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        (_b = (_a = this.bgProviderService) === null || _a === void 0 ? void 0 : _a.$changeColor) === null || _b === void 0 ? void 0 : _b.subscribe(resp => {
            console.log(resp);
        });
    }
    ngAfterContentChecked() {
        if (this.content &&
            this.content.nativeElement &&
            this.content.nativeElement.children.length > 0) {
            this.content.nativeElement.classList.add("childComponents");
            this.content.nativeElement.parentElement.classList.add("hasChildren");
        }
        this.cdRef.detectChanges();
    }
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    applyTheme(href, outlined) {
        return css `
    mat-card {
      background-color: var(--card-backgroundColor);
      color: black;
      ${!outlined ? this.utils.getBoxShadow("1") : this.utils.getBoxShadow(0)}
    }

      mat-card:hover {
        ${!outlined
            ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
            : this.utils.getBoxShadow("1")}
      }
    `;
    }
    getCursor(href) {
        if (this.onClick.observers.length > 0 || href) {
            return css `
        cursor: pointer;
      `;
        }
        else {
            return css ``;
        }
    }
    getShadowDepthOnHover(href) {
        if (this.onClick.observers.length > 0 || href) {
            return "2";
        }
        else {
            return "1";
        }
    }
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;
      mat-card {
        ${this.utils.getMargins(inputs.margin)}
        ${this.getCursor(inputs.linkHref)}
        font-family: var(--fontFamily);
        font-size: 14px;
        display: inline-flex;
        width: 400px;
        height: 220px;
        padding: 0px;
        ${this.tabIndexValue === -1 ? "outline:none;" : ""}
        .content {
          overflow: hidden;
          width: 260px;
        }
        img,
        svg {
          height: 100%;
          ${this.utils.calculateWidthWithSize("140px", inputs.imagePadding)}
          ${inputs.imageCover
            ? css `
                object-fit: cover;
              `
            : css `
                object-fit: contain;
              `};
        }

        .imageContainer {
          display: inline-flex;
          background-color: ${inputs.imageBgColor};
          ${this.utils.calculateWidthWithSize("140px", inputs.imagePadding)}
          ${this.utils.getPaddings(inputs.imagePadding)}
        }
      }

      mat-card.after {
        flex-direction: row-reverse;
        align-items: stretch;
      }

      mat-card.before {
        flex-direction: row;
        align-items: stretch;
      }

      mat-card.above {
        flex-direction: column;
        align-items: center;
      }

      mat-card.below {
        flex-direction: column-reverse;
        align-items: center;
      }

      mat-card.before {
        .imageContainer {
          img,
          svg {
            border-top-left-radius: 4px;
            border-bottom-left-radius: 4px;
          }
          border-top-left-radius: 4px;
          border-bottom-left-radius: 4px;
        }
      }

      mat-card.after {
        .imageContainer {
          img,
          svg {
            border-top-right-radius: 4px;
            border-bottom-right-radius: 4px;
          }
          border-top-right-radius: 4px;
          border-bottom-right-radius: 4px;
        }
      }

      ${this.applyTheme(inputs.linkHref, inputs.outlined)}
    `;
    }
}
DxcCardComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-card",
                template: "<mat-card\r\n  (click)=\"onClickHandler($event)\"\r\n  [ngClass]=\"[\r\n    imagePosition === 'before'\r\n      ? 'before'\r\n      : imagePosition === 'after'\r\n      ? 'after'\r\n      : 'before'\r\n  ]\"\r\n  [tabindex]=\"tabIndexValue\"\r\n>\r\n  <div class=\"imageContainer\">\r\n    <img *ngIf=\"imageSrc\" src=\"{{ imageSrc }}\" />\r\n  </div>\r\n  <div class=\"content\" #content>\r\n    <ng-content></ng-content>\r\n  </div>\r\n</mat-card>\r\n",
                providers: [CssUtils]
            },] }
];
DxcCardComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef },
    { type: BackgroundProviderService, decorators: [{ type: Optional }, { type: Inject, args: ["bgService",] }] }
];
DxcCardComponent.propDecorators = {
    imageSrc: [{ type: Input }],
    imagePosition: [{ type: Input }],
    imagePadding: [{ type: Input }],
    imageCover: [{ type: Input }],
    imageBgColor: [{ type: Input }],
    margin: [{ type: Input }],
    linkHref: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    content: [{ type: ViewChild, args: ["content", { static: false },] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNhcmQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtY2FyZC9keGMtY2FyZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFdBQVcsRUFDWCxTQUFTLEVBQ1QsVUFBVSxFQUNWLFlBQVksRUFFWixpQkFBaUIsRUFDakIsTUFBTSxFQUNOLFFBQVEsRUFDVCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQ0wscUJBQXFCLEVBQ3JCLG9CQUFvQixHQUNyQixNQUFNLHVCQUF1QixDQUFDO0FBQy9CLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLDREQUE0RCxDQUFDO0FBUXZHLE1BQU0sT0FBTyxnQkFBZ0I7SUFxRDNCLFlBQW9CLEtBQWUsRUFBVSxLQUF3QixFQUMzQixpQkFBNEM7UUFEbEUsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFVLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBQzNCLHNCQUFpQixHQUFqQixpQkFBaUIsQ0FBMkI7UUEzQzlFLGdCQUFXLEdBQUcsS0FBSyxDQUFDO1FBYWxCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBTTVDLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsUUFBUSxFQUFFLElBQUk7WUFDZCxhQUFhLEVBQUUsUUFBUTtZQUN2QixZQUFZLEVBQUUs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ZUFFRjtZQUNILENBQUMsQ0FBQyxHQUFHLENBQUE7O2VBRUY7Ozs7OzhCQUtlLE1BQU0sQ0FBQyxZQUFZO1lBQ3JDLElBQUksQ0FBQyxLQUFLLENBQUMsc0JBQXNCLENBQUMsT0FBTyxFQUFFLE1BQU0sQ0FBQyxZQUFZLENBQUM7WUFDL0QsSUFBSSxDQUFDLEtBQUssQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLFlBQVksQ0FBQzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7O1FBZ0QvQyxJQUFJLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEVBQUUsTUFBTSxDQUFDLFFBQVEsQ0FBQztLQUNwRCxDQUFDO0lBQ0osQ0FBQzs7O1lBN01GLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsVUFBVTtnQkFDcEIsaWRBQXdDO2dCQUV4QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7YUFDdEI7OztZQVpRLFFBQVE7WUFOZixpQkFBaUI7WUFXVix5QkFBeUIsdUJBOEQ3QixRQUFRLFlBQUksTUFBTSxTQUFDLFdBQVc7Ozt1QkFyRGhDLEtBQUs7NEJBQ0wsS0FBSzsyQkFDTCxLQUFLO3lCQUNMLEtBQUs7MkJBUUwsS0FBSztxQkFDTCxLQUFLO3VCQUNMLEtBQUs7NEJBQ0wsS0FBSztzQkFTTCxNQUFNO3dCQUVOLFdBQVcsU0FBQyxPQUFPO3NCQUVuQixTQUFTLFNBQUMsU0FBUyxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgVmlld0NoaWxkLFxyXG4gIEVsZW1lbnRSZWYsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbiAgSW5qZWN0LFxyXG4gIE9wdGlvbmFsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHtcclxuICBjb2VyY2VCb29sZWFuUHJvcGVydHksXHJcbiAgY29lcmNlTnVtYmVyUHJvcGVydHksXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2Nkay9jb2VyY2lvblwiO1xyXG5pbXBvcnQgeyBCYWNrZ3JvdW5kUHJvdmlkZXJTZXJ2aWNlIH0gZnJvbSBcIi4uL2JhY2tncm91bmQtcHJvdmlkZXIvc2VydmljZS9iYWNrZ3JvdW5kLXByb3ZpZGVyLnNlcnZpY2VcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1jYXJkXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtY2FyZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW10sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQ2FyZENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgaW1hZ2VTcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpbWFnZVBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaW1hZ2VQYWRkaW5nOiBhbnk7XHJcbiAgQElucHV0KClcclxuICBnZXQgaW1hZ2VDb3ZlcigpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9pbWFnZUNvdmVyO1xyXG4gIH1cclxuICBzZXQgaW1hZ2VDb3Zlcih2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5faW1hZ2VDb3ZlciA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2ltYWdlQ292ZXIgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpbWFnZUJnQ29sb3I6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBsaW5rSHJlZjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRhYkluZGV4VmFsdWUoKTogbnVtYmVyIHtcclxuICAgIHJldHVybiB0aGlzLl90YWJJbmRleFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGFiSW5kZXhWYWx1ZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl90YWJJbmRleFZhbHVlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF90YWJJbmRleFZhbHVlO1xyXG5cclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJjb250ZW50XCIsIHsgc3RhdGljOiBmYWxzZSB9KSBjb250ZW50OiBFbGVtZW50UmVmO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGltYWdlU3JjOiBudWxsLFxyXG4gICAgaW1hZ2VQb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIGltYWdlUGFkZGluZzogbnVsbCxcclxuICAgIGltYWdlQ292ZXI6IGZhbHNlLFxyXG4gICAgaW1hZ2VCZ0NvbG9yOiBcImJsYWNrXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBsaW5rSHJlZjogbnVsbCxcclxuICAgIHRhYkluZGV4VmFsdWU6IDAsXHJcbiAgfSk7XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPD0gMCAmJiAhdGhpcy5saW5rSHJlZikge1xyXG4gICAgICB0aGlzLnRhYkluZGV4VmFsdWUgPSAtMTtcclxuICAgIH1cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBwcml2YXRlIGNkUmVmOiBDaGFuZ2VEZXRlY3RvclJlZixcclxuICAgIEBPcHRpb25hbCgpIEBJbmplY3QoXCJiZ1NlcnZpY2VcIikgcHVibGljIGJnUHJvdmlkZXJTZXJ2aWNlOiBCYWNrZ3JvdW5kUHJvdmlkZXJTZXJ2aWNlKSB7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmJnUHJvdmlkZXJTZXJ2aWNlPy4kY2hhbmdlQ29sb3I/LnN1YnNjcmliZShyZXNwID0+IHtcclxuICAgICAgY29uc29sZS5sb2cocmVzcCk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJDb250ZW50Q2hlY2tlZCgpIHtcclxuICAgIGlmIChcclxuICAgICAgdGhpcy5jb250ZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LmNoaWxkcmVuLmxlbmd0aCA+IDBcclxuICAgICkge1xyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5jbGFzc0xpc3QuYWRkKFwiY2hpbGRDb21wb25lbnRzXCIpO1xyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5wYXJlbnRFbGVtZW50LmNsYXNzTGlzdC5hZGQoXCJoYXNDaGlsZHJlblwiKTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIGFwcGx5VGhlbWUoaHJlZiwgb3V0bGluZWQpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICBtYXQtY2FyZCB7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWNhcmQtYmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAkeyFvdXRsaW5lZCA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKSA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KDApfVxyXG4gICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQ6aG92ZXIge1xyXG4gICAgICAgICR7IW91dGxpbmVkXHJcbiAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KHRoaXMuZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpKVxyXG4gICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIil9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRDdXJzb3IoaHJlZikge1xyXG4gICAgaWYgKHRoaXMub25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMCB8fCBocmVmKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpIHtcclxuICAgIGlmICh0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA+IDAgfHwgaHJlZikge1xyXG4gICAgICByZXR1cm4gXCIyXCI7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gXCIxXCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgbWF0LWNhcmQge1xyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgICR7dGhpcy5nZXRDdXJzb3IoaW5wdXRzLmxpbmtIcmVmKX1cclxuICAgICAgICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNHB4O1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIHdpZHRoOiA0MDBweDtcclxuICAgICAgICBoZWlnaHQ6IDIyMHB4O1xyXG4gICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAke3RoaXMudGFiSW5kZXhWYWx1ZSA9PT0gLTEgPyBcIm91dGxpbmU6bm9uZTtcIiA6IFwiXCJ9XHJcbiAgICAgICAgLmNvbnRlbnQge1xyXG4gICAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICAgIHdpZHRoOiAyNjBweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgaW1nLFxyXG4gICAgICAgIHN2ZyB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGhXaXRoU2l6ZShcIjE0MHB4XCIsIGlucHV0cy5pbWFnZVBhZGRpbmcpfVxyXG4gICAgICAgICAgJHtpbnB1dHMuaW1hZ2VDb3ZlclxyXG4gICAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICAgIG9iamVjdC1maXQ6IGNvdmVyO1xyXG4gICAgICAgICAgICAgIGBcclxuICAgICAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgICAgICBvYmplY3QtZml0OiBjb250YWluO1xyXG4gICAgICAgICAgICAgIGB9O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLmltYWdlQ29udGFpbmVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHtpbnB1dHMuaW1hZ2VCZ0NvbG9yfTtcclxuICAgICAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aFdpdGhTaXplKFwiMTQwcHhcIiwgaW5wdXRzLmltYWdlUGFkZGluZyl9XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLmltYWdlUGFkZGluZyl9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5hZnRlciB7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBzdHJldGNoO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5iZWZvcmUge1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3c7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IHN0cmV0Y2g7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmFib3ZlIHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmJlbG93IHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uLXJldmVyc2U7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYmVmb3JlIHtcclxuICAgICAgICAuaW1hZ2VDb250YWluZXIge1xyXG4gICAgICAgICAgaW1nLFxyXG4gICAgICAgICAgc3ZnIHtcclxuICAgICAgICAgICAgYm9yZGVyLXRvcC1sZWZ0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItdG9wLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5hZnRlciB7XHJcbiAgICAgICAgLmltYWdlQ29udGFpbmVyIHtcclxuICAgICAgICAgIGltZyxcclxuICAgICAgICAgIHN2ZyB7XHJcbiAgICAgICAgICAgIGJvcmRlci10b3AtcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItdG9wLXJpZ2h0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDRweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICR7dGhpcy5hcHBseVRoZW1lKGlucHV0cy5saW5rSHJlZiwgaW5wdXRzLm91dGxpbmVkKX1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==