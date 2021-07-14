import { Component, Input, HostListener, ViewChild, ElementRef, HostBinding, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { responsiveSizes } from "./../variables";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
import { SidenavService } from './services/sidenav.service';
export class DxcSidenavComponent {
    constructor(utils, service) {
        this.utils = utils;
        this.service = service;
        this.mode = "push";
        this._displayArrow = true;
        this.firstClick = false; //remove animation on first load
        this.isResponsive = true;
        this.defaultInputs = new BehaviorSubject({
            displayArrow: true,
            padding: null,
        });
    }
    get displayArrow() {
        return this._displayArrow;
    }
    set displayArrow(value) {
        this._displayArrow = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    onResize(event) {
        this.updateCss();
    }
    ngOnInit() {
        this.updateState();
        this.sidenavStyles = `${this.getDynamicStyle(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }))}`;
    }
    arrowClicked() {
        this.isShown = !this.isShown;
        this.firstClick = true;
        console.log(this.isShown);
        this.updateCss();
    }
    arrowKey($event) {
        if ($event.keyCode && $event.keyCode === 32) {
            $event.preventDefault();
            this.isShown = !this.isShown;
            this.updateCss();
        }
    }
    ngOnChanges(changes) {
        this.service.setTabIndexValue(this.tabIndexValue);
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        if (this.sidenav) {
            this.updateCss();
        }
    }
    updateState() {
        this.innerWidth = window.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
            if (!this.displayArrow) {
                this.displayArrow = true;
            }
        }
        else {
            this.isResponsive = false;
            if (!this.displayArrow && !this.isShown) {
                this.isShown = true;
            }
        }
        this.isShown =
            this.isShown !== undefined
                ? this.isShown
                : this.innerWidth <= responsiveSizes.tablet
                    ? false
                    : true;
    }
    updateCss() {
        this.updateState();
        this.sidenavStyles = `${this.getDynamicStyle(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }))}`;
    }
    getDynamicStyle(inputs) {
        return css `
      z-index: auto;
      width: 300px;
      max-width: 300px;
      position: relative;
      height: 100%;
      background-color: var(--sidenav-backgroundColor);
      position: sticky;
      display: flex;
      .sidenavMenu {
        display: flex;
        flex-direction: column;
        ${this.utils.getPaddings(inputs.padding)}
        width: ${"calc(300px" +
            this.utils.getPaddingOrMargin(null, inputs.padding) +
            ")"};
        overflow-y: auto;
        overflow-x: hidden;
        &::-webkit-scrollbar {
          width: 2px;
        }
        &::-webkit-scrollbar-track {
          background-color: #d9d9d9;
          border-radius: 3px;
        }
        &::-webkit-scrollbar-thumb {
          background-color: #66666626;
          border-radius: 3px;
        }
        dxc-sidenav-title {
          font: 24px / 33px var(--fontFamily);
          letter-spacing: 0px;
          color: rgba(0, 0, 0, 0.87);
          margin: 15px 0px;
        }
        dxc-sidenav-subtitle {
          font: 12px / 17px var(--fontFamily);
          letter-spacing: 1.88px;
          color: rgba(0, 0, 0, 0.6);
          text-transform: uppercase;
          margin-top: 15px;
        }
        dxc-sidenav-link {
          text-decoration: none;
          font: 14px / 19px var(--fontFamily);
          letter-spacing: 0.24px;
          color: rgba(0, 0, 0, 0.6);
          margin: 6px 18px;
          cursor: pointer;
          a {
            text-decoration: inherit;
            color: inherit;
          }
        }
      }
    `;
    }
}
DxcSidenavComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-sidenav",
                template: "<div class=\"sidenavMenu\">\r\n  <ng-content></ng-content>\r\n</div>",
                providers: [CssUtils, SidenavService],
                styles: [":host{width:100%}"]
            },] }
];
DxcSidenavComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: SidenavService }
];
DxcSidenavComponent.propDecorators = {
    sidenavStyles: [{ type: HostBinding, args: ["class",] }],
    mode: [{ type: Input }],
    padding: [{ type: Input }],
    displayArrow: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    sidenav: [{ type: ViewChild, args: ["sidenavContainer", { static: false },] }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpZGVuYXYuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtc2lkZW5hdi9keGMtc2lkZW5hdi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBRUwsWUFBWSxFQUNaLFNBQVMsRUFDVCxVQUFVLEVBRVYsV0FBVyxHQUNaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNqRCxPQUFPLEVBQUUscUJBQXFCLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUNwRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFRNUQsTUFBTSxPQUFPLG1CQUFtQjtJQWtDOUIsWUFBb0IsS0FBZSxFQUFVLE9BQXVCO1FBQWhELFVBQUssR0FBTCxLQUFLLENBQVU7UUFBVSxZQUFPLEdBQVAsT0FBTyxDQUFnQjtRQWhDM0QsU0FBSSxHQUFXLE1BQU0sQ0FBQztRQVMvQixrQkFBYSxHQUFHLElBQUksQ0FBQztRQVVyQixlQUFVLEdBQVksS0FBSyxDQUFDLENBQUMsZ0NBQWdDO1FBRTdELGlCQUFZLEdBQUcsSUFBSSxDQUFDO1FBR3BCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsWUFBWSxFQUFFLElBQUk7WUFDbEIsT0FBTyxFQUFFLElBQUk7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Q0FBQzs7YUFDdEM7OztZQVZRLFFBQVE7WUFHUixjQUFjOzs7NEJBU3BCLFdBQVcsU0FBQyxPQUFPO21CQUNuQixLQUFLO3NCQUNMLEtBQUs7MkJBQ0wsS0FBSzs0QkFRTCxLQUFLO3NCQW1CTCxTQUFTLFNBQUMsa0JBQWtCLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFO3VCQUsvQyxZQUFZLFNBQUMsZUFBZSxFQUFFLENBQUMsUUFBUSxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgSG9zdExpc3RlbmVyLFxyXG4gIFZpZXdDaGlsZCxcclxuICBFbGVtZW50UmVmLFxyXG4gIENoYW5nZURldGVjdG9yUmVmLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IHJlc3BvbnNpdmVTaXplcyB9IGZyb20gXCIuLy4uL3ZhcmlhYmxlc1wiO1xyXG5pbXBvcnQgeyBjb2VyY2VCb29sZWFuUHJvcGVydHksIGNvZXJjZU51bWJlclByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuaW1wb3J0IHsgU2lkZW5hdlNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3NpZGVuYXYuc2VydmljZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtc2lkZW5hdlwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXNpZGVuYXYuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXNpZGVuYXYuY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHMsIFNpZGVuYXZTZXJ2aWNlXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1NpZGVuYXZDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIHNpZGVuYXZTdHlsZXM7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nID0gXCJwdXNoXCI7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRpc3BsYXlBcnJvdygpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9kaXNwbGF5QXJyb3c7XHJcbiAgfVxyXG4gIHNldCBkaXNwbGF5QXJyb3codmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2Rpc3BsYXlBcnJvdyA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIF9kaXNwbGF5QXJyb3cgPSB0cnVlO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRhYkluZGV4VmFsdWUoKTogbnVtYmVyIHtcclxuICAgIHJldHVybiB0aGlzLl90YWJJbmRleFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGFiSW5kZXhWYWx1ZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl90YWJJbmRleFZhbHVlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF90YWJJbmRleFZhbHVlO1xyXG5cclxuICBmaXJzdENsaWNrOiBib29sZWFuID0gZmFsc2U7IC8vcmVtb3ZlIGFuaW1hdGlvbiBvbiBmaXJzdCBsb2FkXHJcbiAgaW5uZXJXaWR0aDtcclxuICBpc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gIGlzU2hvd246IGJvb2xlYW47XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgZGlzcGxheUFycm93OiB0cnVlLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICB9KTtcclxuXHJcbiAgQFZpZXdDaGlsZChcInNpZGVuYXZDb250YWluZXJcIiwgeyBzdGF0aWM6IGZhbHNlIH0pIHNpZGVuYXY6IEVsZW1lbnRSZWY7XHJcbiAgc2lkZW5hdkFycm93OiBhbnk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBwcml2YXRlIHNlcnZpY2U6IFNpZGVuYXZTZXJ2aWNlKSB7fVxyXG5cclxuICBASG9zdExpc3RlbmVyKFwid2luZG93OnJlc2l6ZVwiLCBbXCIkZXZlbnRcIl0pXHJcbiAgb25SZXNpemUoZXZlbnQpIHtcclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMudXBkYXRlU3RhdGUoKTtcclxuICAgIHRoaXMuc2lkZW5hdlN0eWxlcyA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHtcclxuICAgICAgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksXHJcbiAgICAgIG1vZGU6IHRoaXMubW9kZSxcclxuICAgICAgaW5uZXJXaWR0aDogdGhpcy5pbm5lcldpZHRoLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpc1Nob3duOiB0aGlzLmlzU2hvd24sXHJcbiAgICB9KX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGFycm93Q2xpY2tlZCgpIHtcclxuICAgIHRoaXMuaXNTaG93biA9ICF0aGlzLmlzU2hvd247XHJcbiAgICB0aGlzLmZpcnN0Q2xpY2sgPSB0cnVlO1xyXG4gICAgY29uc29sZS5sb2codGhpcy5pc1Nob3duKTtcclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgYXJyb3dLZXkoJGV2ZW50KSB7XHJcbiAgICBpZiAoJGV2ZW50LmtleUNvZGUgJiYgJGV2ZW50LmtleUNvZGUgPT09IDMyKSB7XHJcbiAgICAgICRldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgICB0aGlzLmlzU2hvd24gPSAhdGhpcy5pc1Nob3duO1xyXG4gICAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIHRoaXMuc2VydmljZS5zZXRUYWJJbmRleFZhbHVlKHRoaXMudGFiSW5kZXhWYWx1ZSk7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIGlmICh0aGlzLnNpZGVuYXYpIHtcclxuICAgICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHVwZGF0ZVN0YXRlKCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQpIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gICAgICBpZiAoIXRoaXMuZGlzcGxheUFycm93KSB7XHJcbiAgICAgICAgdGhpcy5kaXNwbGF5QXJyb3cgPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgICBpZiAoIXRoaXMuZGlzcGxheUFycm93ICYmICF0aGlzLmlzU2hvd24pIHtcclxuICAgICAgICB0aGlzLmlzU2hvd24gPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzU2hvd24gPVxyXG4gICAgICB0aGlzLmlzU2hvd24gIT09IHVuZGVmaW5lZFxyXG4gICAgICAgID8gdGhpcy5pc1Nob3duXHJcbiAgICAgICAgOiB0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldFxyXG4gICAgICAgID8gZmFsc2VcclxuICAgICAgICA6IHRydWU7XHJcbiAgfVxyXG5cclxuICB1cGRhdGVDc3MoKSB7XHJcbiAgICB0aGlzLnVwZGF0ZVN0YXRlKCk7XHJcbiAgICB0aGlzLnNpZGVuYXZTdHlsZXMgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICBtb2RlOiB0aGlzLm1vZGUsXHJcbiAgICAgIGlubmVyV2lkdGg6IHRoaXMuaW5uZXJXaWR0aCxcclxuICAgICAgaXNSZXNwb25zaXZlOiB0aGlzLmlzUmVzcG9uc2l2ZSxcclxuICAgICAgaXNTaG93bjogdGhpcy5pc1Nob3duLFxyXG4gICAgfSl9YDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHotaW5kZXg6IGF1dG87XHJcbiAgICAgIHdpZHRoOiAzMDBweDtcclxuICAgICAgbWF4LXdpZHRoOiAzMDBweDtcclxuICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXNpZGVuYXYtYmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgcG9zaXRpb246IHN0aWNreTtcclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgLnNpZGVuYXZNZW51IHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgICAgICB3aWR0aDogJHtcImNhbGMoMzAwcHhcIiArXHJcbiAgICAgICAgdGhpcy51dGlscy5nZXRQYWRkaW5nT3JNYXJnaW4obnVsbCwgaW5wdXRzLnBhZGRpbmcpICtcclxuICAgICAgICBcIilcIn07XHJcbiAgICAgICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgICAgICBvdmVyZmxvdy14OiBoaWRkZW47XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgICAgd2lkdGg6IDJweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2Q5ZDlkOTtcclxuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzY2NjY2NjI2O1xyXG4gICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBkeGMtc2lkZW5hdi10aXRsZSB7XHJcbiAgICAgICAgICBmb250OiAyNHB4IC8gMzNweCB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAwcHg7XHJcbiAgICAgICAgICBjb2xvcjogcmdiYSgwLCAwLCAwLCAwLjg3KTtcclxuICAgICAgICAgIG1hcmdpbjogMTVweCAwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGR4Yy1zaWRlbmF2LXN1YnRpdGxlIHtcclxuICAgICAgICAgIGZvbnQ6IDEycHggLyAxN3B4IHZhcigtLWZvbnRGYW1pbHkpO1xyXG4gICAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDEuODhweDtcclxuICAgICAgICAgIGNvbG9yOiByZ2JhKDAsIDAsIDAsIDAuNik7XHJcbiAgICAgICAgICB0ZXh0LXRyYW5zZm9ybTogdXBwZXJjYXNlO1xyXG4gICAgICAgICAgbWFyZ2luLXRvcDogMTVweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgZHhjLXNpZGVuYXYtbGluayB7XHJcbiAgICAgICAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcbiAgICAgICAgICBmb250OiAxNHB4IC8gMTlweCB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjI0cHg7XHJcbiAgICAgICAgICBjb2xvcjogcmdiYSgwLCAwLCAwLCAwLjYpO1xyXG4gICAgICAgICAgbWFyZ2luOiA2cHggMThweDtcclxuICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgIGEge1xyXG4gICAgICAgICAgICB0ZXh0LWRlY29yYXRpb246IGluaGVyaXQ7XHJcbiAgICAgICAgICAgIGNvbG9yOiBpbmhlcml0O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19