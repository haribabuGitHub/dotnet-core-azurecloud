import { Component, Input, HostListener, ViewChild, ElementRef, HostBinding, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../../utils";
import { responsiveSizes } from "../../variables";
import { coerceBooleanProperty } from "@angular/cdk/coercion";
import { SidenavService } from "./services/sidenav.service";
export class DxcApplicationLayoutSidenavComponent {
    constructor(utils, sidenavService) {
        this.utils = utils;
        this.sidenavService = sidenavService;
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
        this.sidenavService.showMenu(this.isShown);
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
        this.sidenavService.setPushMode(this.mode === "push");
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
        this.sidenavService.showMenu(this.isShown);
    }
    updateCss() {
        this.updateState();
        this.sidenavStyles = `${this.getDynamicStyle(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }))}`;
    }
    getDynamicStyle(inputs) {
        return css `
      z-index: 400;
      position: ${(inputs.mode === "overlay" && this.displayArrow) ||
            inputs.isResponsive
            ? "absolute"
            : "relative"};
      height: ${inputs.mode === "overlay" || inputs.isResponsive ? "100%" : ""};
      .sidenavContainerClass {
        background-color: var(--sidenav-backgroundColor);
        display: flex;
        position: sticky;
        height: 100%;
        .sidenavMenu {
          ${this.isShown ? this.utils.getPaddings(inputs.padding) : ""}
          width: ${inputs.isShown
            ? "calc(300px" +
                this.utils.getPaddingOrMargin(null, inputs.padding) +
                ")"
            : "0px"};
          overflow-y: auto;
          overflow-x: hidden;
          transform: ${inputs.isShown
            ? "translateX(0)"
            : !inputs.isShown
                ? "translateX(-100%) !important"
                : ""};
          opacity: ${inputs.isShown ? "1" : "0"};
          visibility: ${inputs.isShown ? "visible" : "hidden"};
          transition: ${this.firstClick
            ? "transform 0.4s ease-in-out, opacity 0.4s ease-in-out, visibility 0.4s ease-in-out, width 0.4s ease-in-out, padding 0.4s ease-in-out;"
            : "width 0.4s ease-in-out"};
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
        }
        .sidenavArrow {
          visibility: ${!this.displayArrow ? "hidden" : "visible"};
          width: 42px;
          height: 42px;
          background-color: var(--sidenav-arrowContainerColor);
          border-radius: 50%;
          display: flex;
          align-items: center;
          justify-content: center;
          position: fixed;
          left: ${this.isShown ? "calc(300px - 21px)" : "calc(0px - 21px)"};
          top: calc(50% - 21px);
          transition: ${this.firstClick
            ? "transform 0.4s ease-in-out, left 0.4s ease-in-out;"
            : ""};
          cursor: pointer;
          z-index: ${inputs.mode === "overlay" || this.isResponsive
            ? "401"
            : "auto"};
          .sidenavArrowImage {
            height: 18px;
            width: 18px;
            display: flex;
            align-items: center;
            margin-left: ${inputs.isShown ? "0px" : "10px"};
            transform: ${inputs.isShown
            ? "rotate(-180deg)"
            : "rotate(0deg) !important"};
            transition: ${this.firstClick
            ? "margin 0.4s ease-in, transform 0.4s ease-in-out; "
            : ""};
            fill: var(--sidenav-arrowColor);
          }
        }
      }
    `;
    }
}
DxcApplicationLayoutSidenavComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-application-layout-sidenav",
                template: "<div #sidenavContainer class=\"sidenavContainerClass\">\r\n  <div class=\"sidenavMenu\">\r\n    <ng-content></ng-content>\r\n  </div>\r\n  <div\r\n    tabindex=\"0\"\r\n    *ngIf=\"displayArrow || isResponsive\"\r\n    class=\"sidenavArrow\"\r\n    (keydown)=\"arrowKey($event)\"\r\n    (click)=\"arrowClicked()\"\r\n  >\r\n    <span class=\"sidenavArrowImage\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"15.995\"\r\n        height=\"10.01\"\r\n        viewBox=\"0 0 15.995 10.01\"\r\n      >\r\n        <path\r\n          id=\"arrow-to-right\"\r\n          d=\"M17.71,11.29l-4-4a1,1,0,0,0-1.42,1.42L14.59,11H3a1,1,0,0,0,0,2H14.59l-2.3,2.29a1,1,0,1,0,1.42,1.42l4-4a1.034,1.034,0,0,0,0-1.42Z\"\r\n          transform=\"translate(-2 -6.996)\"\r\n        />\r\n      </svg>\r\n    </span>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils]
            },] }
];
DxcApplicationLayoutSidenavComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: SidenavService }
];
DxcApplicationLayoutSidenavComponent.propDecorators = {
    sidenavStyles: [{ type: HostBinding, args: ["class",] }],
    mode: [{ type: Input }],
    padding: [{ type: Input }],
    displayArrow: [{ type: Input }],
    sidenav: [{ type: ViewChild, args: ["sidenavContainer", { static: false },] }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFwcGxpY2F0aW9uLWxheW91dC1zaWRlbmF2LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWFwcGxpY2F0aW9uLWxheW91dC9keGMtYXBwbGljYXRpb24tbGF5b3V0LXNpZGVuYXYvZHhjLWFwcGxpY2F0aW9uLWxheW91dC1zaWRlbmF2LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFFTCxZQUFZLEVBQ1osU0FBUyxFQUNULFVBQVUsRUFFVixXQUFXLEdBQ1osTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxhQUFhLENBQUM7QUFDdkMsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQzlELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQVE1RCxNQUFNLE9BQU8sb0NBQW9DO0lBMEIvQyxZQUNVLEtBQWUsRUFDZixjQUE4QjtRQUQ5QixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBQ2YsbUJBQWMsR0FBZCxjQUFjLENBQWdCO1FBMUIvQixTQUFJLEdBQVcsTUFBTSxDQUFDO1FBUy9CLGtCQUFhLEdBQUcsSUFBSSxDQUFDO1FBRXJCLGVBQVUsR0FBWSxLQUFLLENBQUMsQ0FBQyxnQ0FBZ0M7UUFFN0QsaUJBQVksR0FBRyxJQUFJLENBQUM7UUFHcEIsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxZQUFZLEVBQUUsSUFBSTtZQUNsQixPQUFPLEVBQUUsSUFBSTtTQUNkLENBQUMsQ0FBQztJQVFDLENBQUM7SUF6QkwsSUFDSSxZQUFZO1FBQ2QsT0FBTyxJQUFJLENBQUMsYUFBYSxDQUFDO0lBQzVCLENBQUM7SUFDRCxJQUFJLFlBQVksQ0FBQyxLQUFjO1FBQzdCLElBQUksQ0FBQyxhQUFhLEdBQUcscUJBQXFCLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEQsQ0FBQztJQXNCRCxRQUFRLENBQUMsS0FBSztRQUNaLElBQUksQ0FBQyxTQUFTLEVBQUUsQ0FBQztJQUNuQixDQUFDO0lBRUQsUUFBUTtRQUNOLElBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQztRQUNuQixJQUFJLENBQUMsYUFBYSxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsaUNBQ3ZDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEtBQ2hDLElBQUksRUFBRSxJQUFJLENBQUMsSUFBSSxFQUNmLFVBQVUsRUFBRSxJQUFJLENBQUMsVUFBVSxFQUMzQixZQUFZLEVBQUUsSUFBSSxDQUFDLFlBQVksRUFDL0IsT0FBTyxFQUFFLElBQUksQ0FBQyxPQUFPLElBQ3JCLEVBQUUsQ0FBQztJQUNQLENBQUM7SUFFTSxZQUFZO1FBQ2pCLElBQUksQ0FBQyxPQUFPLEdBQUcsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDO1FBQzdCLElBQUksQ0FBQyxVQUFVLEdBQUcsSUFBSSxDQUFDO1FBQ3ZCLElBQUksQ0FBQyxjQUFjLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQztRQUMzQyxJQUFJLENBQUMsU0FBUyxFQUFFLENBQUM7SUFDbkIsQ0FBQztJQUVNLFFBQVEsQ0FBQyxNQUFNO1FBQ3BCLElBQUksTUFBTSxDQUFDLE9BQU8sSUFBSSxNQUFNLENBQUMsT0FBTyxLQUFLLEVBQUUsRUFBRTtZQUMzQyxNQUFNLENBQUMsY0FBYyxFQUFFLENBQUM7WUFDeEIsSUFBSSxDQUFDLE9BQU8sR0FBRyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUM7WUFDN0IsSUFBSSxDQUFDLFNBQVMsRUFBRSxDQUFDO1NBQ2xCO0lBQ0gsQ0FBQztJQUVNLFdBQVcsQ0FBQyxPQUFzQjtRQUN2QyxNQUFNLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sRUFBRSxJQUFJLEVBQUUsRUFBRTtZQUMxRCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUM7UUFDUCxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksaUNBQU0sSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsR0FBSyxNQUFNLEVBQUcsQ0FBQztRQUN6RSxJQUFJLElBQUksQ0FBQyxPQUFPLEVBQUU7WUFDaEIsSUFBSSxDQUFDLFNBQVMsRUFBRSxDQUFDO1NBQ2xCO0lBQ0gsQ0FBQztJQUVELFdBQVc7UUFDVCxJQUFJLENBQUMsVUFBVSxHQUFHLE1BQU0sQ0FBQyxVQUFVLENBQUM7UUFDcEMsSUFBSSxDQUFDLGNBQWMsQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLElBQUksS0FBSyxNQUFNLENBQUMsQ0FBQztRQUN0RCxJQUFJLElBQUksQ0FBQyxVQUFVLElBQUksZUFBZSxDQUFDLE1BQU0sRUFBRTtZQUM3QyxJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQztZQUN6QixJQUFJLENBQUMsSUFBSSxDQUFDLFlBQVksRUFBRTtnQkFDdEIsSUFBSSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUM7YUFDMUI7U0FDRjthQUFNO1lBQ0wsSUFBSSxDQUFDLFlBQVksR0FBRyxLQUFLLENBQUM7WUFDMUIsSUFBSSxDQUFDLElBQUksQ0FBQyxZQUFZLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFO2dCQUN2QyxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQzthQUNyQjtTQUNGO1FBQ0QsSUFBSSxDQUFDLE9BQU87WUFDVixJQUFJLENBQUMsT0FBTyxLQUFLLFNBQVM7Z0JBQ3hCLENBQUMsQ0FBQyxJQUFJLENBQUMsT0FBTztnQkFDZCxDQUFDLENBQUMsSUFBSSxDQUFDLFVBQVUsSUFBSSxlQUFlLENBQUMsTUFBTTtvQkFDekMsQ0FBQyxDQUFDLEtBQUs7b0JBQ1AsQ0FBQyxDQUFDLElBQUksQ0FBQztRQUNiLElBQUksQ0FBQyxjQUFjLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUM3QyxDQUFDO0lBRUQsU0FBUztRQUNQLElBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQztRQUNuQixJQUFJLENBQUMsYUFBYSxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsaUNBQ3ZDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEtBQ2hDLElBQUksRUFBRSxJQUFJLENBQUMsSUFBSSxFQUNmLFVBQVUsRUFBRSxJQUFJLENBQUMsVUFBVSxFQUMzQixZQUFZLEVBQUUsSUFBSSxDQUFDLFlBQVksRUFDL0IsT0FBTyxFQUFFLElBQUksQ0FBQyxPQUFPLElBQ3JCLEVBQUUsQ0FBQztJQUNQLENBQUM7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTs7a0JBRUksQ0FBQyxNQUFNLENBQUMsSUFBSSxLQUFLLFNBQVMsSUFBSSxJQUFJLENBQUMsWUFBWSxDQUFDO1lBQzFELE1BQU0sQ0FBQyxZQUFZO1lBQ25CLENBQUMsQ0FBQyxVQUFVO1lBQ1osQ0FBQyxDQUFDLFVBQVU7Z0JBQ0osTUFBTSxDQUFDLElBQUksS0FBSyxTQUFTLElBQUksTUFBTSxDQUFDLFlBQVksQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxFQUFFOzs7Ozs7O1lBT2xFLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLENBQUMsRUFBRTttQkFDbkQsTUFBTSxDQUFDLE9BQU87WUFDekIsQ0FBQyxDQUFDLFlBQVk7Z0JBQ2QsSUFBSSxDQUFDLEtBQUssQ0FBQyxrQkFBa0IsQ0FBQyxJQUFJLEVBQUUsTUFBTSxDQUFDLE9BQU8sQ0FBQztnQkFDbkQsR0FBRztZQUNILENBQUMsQ0FBQyxLQUFLOzs7dUJBR1EsTUFBTSxDQUFDLE9BQU87WUFDN0IsQ0FBQyxDQUFDLGVBQWU7WUFDakIsQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDLE9BQU87Z0JBQ2YsQ0FBQyxDQUFDLDhCQUE4QjtnQkFDaEMsQ0FBQyxDQUFDLEVBQUU7cUJBQ08sTUFBTSxDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQyxHQUFHO3dCQUN2QixNQUFNLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDLFFBQVE7d0JBQ3JDLElBQUksQ0FBQyxVQUFVO1lBQy9CLENBQUMsQ0FBQyxzSUFBc0k7WUFDeEksQ0FBQyxDQUFDLHdCQUF3Qjs7Ozs7Ozs7Ozs7Ozs7d0JBY1YsQ0FBQyxJQUFJLENBQUMsWUFBWSxDQUFDLENBQUMsQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLFNBQVM7Ozs7Ozs7OztrQkFTL0MsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsb0JBQW9CLENBQUMsQ0FBQyxDQUFDLGtCQUFrQjs7d0JBRWxELElBQUksQ0FBQyxVQUFVO1lBQy9CLENBQUMsQ0FBQyxvREFBb0Q7WUFDdEQsQ0FBQyxDQUFDLEVBQUU7O3FCQUVTLE1BQU0sQ0FBQyxJQUFJLEtBQUssU0FBUyxJQUFJLElBQUksQ0FBQyxZQUFZO1lBQzNELENBQUMsQ0FBQyxLQUFLO1lBQ1AsQ0FBQyxDQUFDLE1BQU07Ozs7OzsyQkFNVyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDLE1BQU07eUJBQ2pDLE1BQU0sQ0FBQyxPQUFPO1lBQy9CLENBQUMsQ0FBQyxpQkFBaUI7WUFDbkIsQ0FBQyxDQUFDLHlCQUF5QjswQkFDVCxJQUFJLENBQUMsVUFBVTtZQUNqQyxDQUFDLENBQUMsbURBQW1EO1lBQ3JELENBQUMsQ0FBQyxFQUFFOzs7OztLQUtQLENBQUM7SUFDSixDQUFDOzs7WUFqTUYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxnQ0FBZ0M7Z0JBQzFDLDgxQkFBOEQ7Z0JBRTlELFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzthQUN0Qjs7O1lBVlEsUUFBUTtZQUdSLGNBQWM7Ozs0QkFTcEIsV0FBVyxTQUFDLE9BQU87bUJBQ25CLEtBQUs7c0JBQ0wsS0FBSzsyQkFDTCxLQUFLO3NCQW1CTCxTQUFTLFNBQUMsa0JBQWtCLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFO3VCQVEvQyxZQUFZLFNBQUMsZUFBZSxFQUFFLENBQUMsUUFBUSxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgSG9zdExpc3RlbmVyLFxyXG4gIFZpZXdDaGlsZCxcclxuICBFbGVtZW50UmVmLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBIb3N0QmluZGluZyxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi8uLi91dGlsc1wiO1xyXG5pbXBvcnQgeyByZXNwb25zaXZlU2l6ZXMgfSBmcm9tIFwiLi4vLi4vdmFyaWFibGVzXCI7XHJcbmltcG9ydCB7IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSB9IGZyb20gXCJAYW5ndWxhci9jZGsvY29lcmNpb25cIjtcclxuaW1wb3J0IHsgU2lkZW5hdlNlcnZpY2UgfSBmcm9tIFwiLi9zZXJ2aWNlcy9zaWRlbmF2LnNlcnZpY2VcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtc2lkZW5hdlwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWFwcGxpY2F0aW9uLWxheW91dC1zaWRlbmF2LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNBcHBsaWNhdGlvbkxheW91dFNpZGVuYXZDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgc2lkZW5hdlN0eWxlcztcclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmcgPSBcInB1c2hcIjtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGlzcGxheUFycm93KCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Rpc3BsYXlBcnJvdztcclxuICB9XHJcbiAgc2V0IGRpc3BsYXlBcnJvdyh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZGlzcGxheUFycm93ID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgX2Rpc3BsYXlBcnJvdyA9IHRydWU7XHJcblxyXG4gIGZpcnN0Q2xpY2s6IGJvb2xlYW4gPSBmYWxzZTsgLy9yZW1vdmUgYW5pbWF0aW9uIG9uIGZpcnN0IGxvYWRcclxuICBpbm5lcldpZHRoO1xyXG4gIGlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgaXNTaG93bjogYm9vbGVhbjtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBkaXNwbGF5QXJyb3c6IHRydWUsXHJcbiAgICBwYWRkaW5nOiBudWxsLFxyXG4gIH0pO1xyXG5cclxuICBAVmlld0NoaWxkKFwic2lkZW5hdkNvbnRhaW5lclwiLCB7IHN0YXRpYzogZmFsc2UgfSkgc2lkZW5hdjogRWxlbWVudFJlZjtcclxuICBzaWRlbmF2QXJyb3c6IGFueTtcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIHV0aWxzOiBDc3NVdGlscyxcclxuICAgIHByaXZhdGUgc2lkZW5hdlNlcnZpY2U6IFNpZGVuYXZTZXJ2aWNlXHJcbiAgKSB7IH1cclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW1wiJGV2ZW50XCJdKVxyXG4gIG9uUmVzaXplKGV2ZW50KSB7XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnVwZGF0ZVN0YXRlKCk7XHJcbiAgICB0aGlzLnNpZGVuYXZTdHlsZXMgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICBtb2RlOiB0aGlzLm1vZGUsXHJcbiAgICAgIGlubmVyV2lkdGg6IHRoaXMuaW5uZXJXaWR0aCxcclxuICAgICAgaXNSZXNwb25zaXZlOiB0aGlzLmlzUmVzcG9uc2l2ZSxcclxuICAgICAgaXNTaG93bjogdGhpcy5pc1Nob3duLFxyXG4gICAgfSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBhcnJvd0NsaWNrZWQoKSB7XHJcbiAgICB0aGlzLmlzU2hvd24gPSAhdGhpcy5pc1Nob3duO1xyXG4gICAgdGhpcy5maXJzdENsaWNrID0gdHJ1ZTtcclxuICAgIHRoaXMuc2lkZW5hdlNlcnZpY2Uuc2hvd01lbnUodGhpcy5pc1Nob3duKTtcclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgYXJyb3dLZXkoJGV2ZW50KSB7XHJcbiAgICBpZiAoJGV2ZW50LmtleUNvZGUgJiYgJGV2ZW50LmtleUNvZGUgPT09IDMyKSB7XHJcbiAgICAgICRldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgICB0aGlzLmlzU2hvd24gPSAhdGhpcy5pc1Nob3duO1xyXG4gICAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgaWYgKHRoaXMuc2lkZW5hdikge1xyXG4gICAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgdXBkYXRlU3RhdGUoKSB7XHJcbiAgICB0aGlzLmlubmVyV2lkdGggPSB3aW5kb3cuaW5uZXJXaWR0aDtcclxuICAgIHRoaXMuc2lkZW5hdlNlcnZpY2Uuc2V0UHVzaE1vZGUodGhpcy5tb2RlID09PSBcInB1c2hcIik7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQpIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gICAgICBpZiAoIXRoaXMuZGlzcGxheUFycm93KSB7XHJcbiAgICAgICAgdGhpcy5kaXNwbGF5QXJyb3cgPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgICBpZiAoIXRoaXMuZGlzcGxheUFycm93ICYmICF0aGlzLmlzU2hvd24pIHtcclxuICAgICAgICB0aGlzLmlzU2hvd24gPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzU2hvd24gPVxyXG4gICAgICB0aGlzLmlzU2hvd24gIT09IHVuZGVmaW5lZFxyXG4gICAgICAgID8gdGhpcy5pc1Nob3duXHJcbiAgICAgICAgOiB0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldFxyXG4gICAgICAgICAgPyBmYWxzZVxyXG4gICAgICAgICAgOiB0cnVlO1xyXG4gICAgdGhpcy5zaWRlbmF2U2VydmljZS5zaG93TWVudSh0aGlzLmlzU2hvd24pO1xyXG4gIH1cclxuXHJcbiAgdXBkYXRlQ3NzKCkge1xyXG4gICAgdGhpcy51cGRhdGVTdGF0ZSgpO1xyXG4gICAgdGhpcy5zaWRlbmF2U3R5bGVzID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgbW9kZTogdGhpcy5tb2RlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGgsXHJcbiAgICAgIGlzUmVzcG9uc2l2ZTogdGhpcy5pc1Jlc3BvbnNpdmUsXHJcbiAgICAgIGlzU2hvd246IHRoaXMuaXNTaG93bixcclxuICAgIH0pfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB6LWluZGV4OiA0MDA7XHJcbiAgICAgIHBvc2l0aW9uOiAkeyhpbnB1dHMubW9kZSA9PT0gXCJvdmVybGF5XCIgJiYgdGhpcy5kaXNwbGF5QXJyb3cpIHx8XHJcbiAgICAgICAgaW5wdXRzLmlzUmVzcG9uc2l2ZVxyXG4gICAgICAgID8gXCJhYnNvbHV0ZVwiXHJcbiAgICAgICAgOiBcInJlbGF0aXZlXCJ9O1xyXG4gICAgICBoZWlnaHQ6ICR7aW5wdXRzLm1vZGUgPT09IFwib3ZlcmxheVwiIHx8IGlucHV0cy5pc1Jlc3BvbnNpdmUgPyBcIjEwMCVcIiA6IFwiXCJ9O1xyXG4gICAgICAuc2lkZW5hdkNvbnRhaW5lckNsYXNzIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1zaWRlbmF2LWJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBwb3NpdGlvbjogc3RpY2t5O1xyXG4gICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgICAuc2lkZW5hdk1lbnUge1xyXG4gICAgICAgICAgJHt0aGlzLmlzU2hvd24gPyB0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKSA6IFwiXCJ9XHJcbiAgICAgICAgICB3aWR0aDogJHtpbnB1dHMuaXNTaG93blxyXG4gICAgICAgID8gXCJjYWxjKDMwMHB4XCIgK1xyXG4gICAgICAgIHRoaXMudXRpbHMuZ2V0UGFkZGluZ09yTWFyZ2luKG51bGwsIGlucHV0cy5wYWRkaW5nKSArXHJcbiAgICAgICAgXCIpXCJcclxuICAgICAgICA6IFwiMHB4XCJ9O1xyXG4gICAgICAgICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgICAgICAgIG92ZXJmbG93LXg6IGhpZGRlbjtcclxuICAgICAgICAgIHRyYW5zZm9ybTogJHtpbnB1dHMuaXNTaG93blxyXG4gICAgICAgID8gXCJ0cmFuc2xhdGVYKDApXCJcclxuICAgICAgICA6ICFpbnB1dHMuaXNTaG93blxyXG4gICAgICAgICAgPyBcInRyYW5zbGF0ZVgoLTEwMCUpICFpbXBvcnRhbnRcIlxyXG4gICAgICAgICAgOiBcIlwifTtcclxuICAgICAgICAgIG9wYWNpdHk6ICR7aW5wdXRzLmlzU2hvd24gPyBcIjFcIiA6IFwiMFwifTtcclxuICAgICAgICAgIHZpc2liaWxpdHk6ICR7aW5wdXRzLmlzU2hvd24gPyBcInZpc2libGVcIiA6IFwiaGlkZGVuXCJ9O1xyXG4gICAgICAgICAgdHJhbnNpdGlvbjogJHt0aGlzLmZpcnN0Q2xpY2tcclxuICAgICAgICA/IFwidHJhbnNmb3JtIDAuNHMgZWFzZS1pbi1vdXQsIG9wYWNpdHkgMC40cyBlYXNlLWluLW91dCwgdmlzaWJpbGl0eSAwLjRzIGVhc2UtaW4tb3V0LCB3aWR0aCAwLjRzIGVhc2UtaW4tb3V0LCBwYWRkaW5nIDAuNHMgZWFzZS1pbi1vdXQ7XCJcclxuICAgICAgICA6IFwid2lkdGggMC40cyBlYXNlLWluLW91dFwifTtcclxuICAgICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyIHtcclxuICAgICAgICAgICAgd2lkdGg6IDJweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRyYWNrIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2Q5ZDlkOTtcclxuICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjNjY2NjY2MjY7XHJcbiAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLnNpZGVuYXZBcnJvdyB7XHJcbiAgICAgICAgICB2aXNpYmlsaXR5OiAkeyF0aGlzLmRpc3BsYXlBcnJvdyA/IFwiaGlkZGVuXCIgOiBcInZpc2libGVcIn07XHJcbiAgICAgICAgICB3aWR0aDogNDJweDtcclxuICAgICAgICAgIGhlaWdodDogNDJweDtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXNpZGVuYXYtYXJyb3dDb250YWluZXJDb2xvcik7XHJcbiAgICAgICAgICBib3JkZXItcmFkaXVzOiA1MCU7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgcG9zaXRpb246IGZpeGVkO1xyXG4gICAgICAgICAgbGVmdDogJHt0aGlzLmlzU2hvd24gPyBcImNhbGMoMzAwcHggLSAyMXB4KVwiIDogXCJjYWxjKDBweCAtIDIxcHgpXCJ9O1xyXG4gICAgICAgICAgdG9wOiBjYWxjKDUwJSAtIDIxcHgpO1xyXG4gICAgICAgICAgdHJhbnNpdGlvbjogJHt0aGlzLmZpcnN0Q2xpY2tcclxuICAgICAgICA/IFwidHJhbnNmb3JtIDAuNHMgZWFzZS1pbi1vdXQsIGxlZnQgMC40cyBlYXNlLWluLW91dDtcIlxyXG4gICAgICAgIDogXCJcIn07XHJcbiAgICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgICAgICB6LWluZGV4OiAke2lucHV0cy5tb2RlID09PSBcIm92ZXJsYXlcIiB8fCB0aGlzLmlzUmVzcG9uc2l2ZVxyXG4gICAgICAgID8gXCI0MDFcIlxyXG4gICAgICAgIDogXCJhdXRvXCJ9O1xyXG4gICAgICAgICAgLnNpZGVuYXZBcnJvd0ltYWdlIHtcclxuICAgICAgICAgICAgaGVpZ2h0OiAxOHB4O1xyXG4gICAgICAgICAgICB3aWR0aDogMThweDtcclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgICAgbWFyZ2luLWxlZnQ6ICR7aW5wdXRzLmlzU2hvd24gPyBcIjBweFwiIDogXCIxMHB4XCJ9O1xyXG4gICAgICAgICAgICB0cmFuc2Zvcm06ICR7aW5wdXRzLmlzU2hvd25cclxuICAgICAgICA/IFwicm90YXRlKC0xODBkZWcpXCJcclxuICAgICAgICA6IFwicm90YXRlKDBkZWcpICFpbXBvcnRhbnRcIn07XHJcbiAgICAgICAgICAgIHRyYW5zaXRpb246ICR7dGhpcy5maXJzdENsaWNrXHJcbiAgICAgICAgPyBcIm1hcmdpbiAwLjRzIGVhc2UtaW4sIHRyYW5zZm9ybSAwLjRzIGVhc2UtaW4tb3V0OyBcIlxyXG4gICAgICAgIDogXCJcIn07XHJcbiAgICAgICAgICAgIGZpbGw6IHZhcigtLXNpZGVuYXYtYXJyb3dDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=