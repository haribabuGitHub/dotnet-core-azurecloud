import { Component, Input, HostBinding, Output, EventEmitter, ViewChild, ElementRef, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { coerceNumberProperty } from '@angular/cdk/coercion';
export class DxcAlertComponent {
    constructor(utils) {
        this.utils = utils;
        this.type = "info";
        this.mode = "inline";
        this.onClose = new EventEmitter();
        this.isCloseVisible = false;
        this.sizes = {
            small: "42px",
            medium: "120px",
            large: "240px",
            fitContent: "unset",
        };
        this.defaultInputs = new BehaviorSubject({
            mode: "inline",
            margin: null,
            type: "info",
            size: "fitContent",
            tabIndexValue: 0
        });
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        this.isCloseVisible = this.onClose.observers.length > 0;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    getDynamicStyle(inputs) {
        return css `
      .container {
        font-size: 12px;
        overflow: hidden;
        box-shadow: 0px 3px 6px #00000012;
        border-radius: 4px;
        font-family: var(--fontFamily);
        z-index: 300;
        ${this.utils.getMargins(inputs.margin)}
        ${this.utils.calculateWidth(this.sizes, inputs)}
      cursor: default;
        ${inputs.mode && inputs.mode === "modal"
            ? css `
              justify-content: center;
              align-items: center;
            `
            : css ``}
        ${this.setBackgroundColorByAlertType(inputs.type)}
      }
    `;
    }
    setBackgroundColorByAlertType(type) {
        switch (type) {
            case "info":
                return css `
          background-color: var(--alert-infoColor);
        `;
            case "confirm":
                return css `
          background-color: var(--alert-confirmColor);
        `;
            case "warning":
                return css `
          background-color:  var(--alert-warningColor);
        `;
            case "error":
                return css `
          background-color: var(--alert-errorColor);
        `;
            default:
                return css `
          background-color: var(--alert-errorColor);
        `;
        }
    }
    onCloseHandler($event) {
        this.onClose.emit($event);
    }
    ngAfterViewChecked() {
        if (this.content &&
            this.content.nativeElement &&
            this.content.nativeElement.children.length > 0) {
            this.content.nativeElement.classList.add("content");
        }
    }
}
DxcAlertComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-alert",
                template: "<div class=\"alert\" [ngClass]=\"{ modal: mode == 'modal' }\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    (click)=\"onCloseHandler($event)\"\r\n    [ngClass]=\"{ backVisible: mode == 'modal' }\"\r\n    *ngIf=\"mode == 'modal'\"\r\n  ></div>\r\n  <div\r\n    class=\"container\"\r\n    [ngClass]=\"{\r\n      infoHeader: type == 'info',\r\n      warningHeader: type == 'warning',\r\n      errorHeader: type == 'error',\r\n      confirmHeader: type == 'confirm'\r\n    }\"\r\n  >\r\n    <div class=\"alertHeader\">\r\n      <div *ngIf=\"type == 'info'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#4A90E2\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\"> INFORMATION </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'warning'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#FFD806\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path d=\"M1 21h22L12 2 1 21zm12-3h-2v-2h2v2zm0-4h-2v-4h2v4z\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\"> WARNING </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'error'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#EE2222\"\r\n          >\r\n            <path\r\n              d=\"M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\"> ERROR </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'confirm'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#7ED321\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\"> SUCCESS </span>\r\n      </div>\r\n      <span *ngIf=\"inlineText\" class=\"spacer\"> - </span>\r\n      <div class=\"inlineContainer\">\r\n        <span *ngIf=\"inlineText\" class=\"inlineText\"> {{ inlineText }} </span>\r\n        <span\r\n          class=\"closeIcon\"\r\n          *ngIf=\"isCloseVisible || mode == 'modal'\"\r\n          (click)=\"onCloseHandler($event)\"\r\n          data-testId=\"closeIcon\"\r\n          [tabindex]=\"tabIndexValue\"\r\n        >\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n          >\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div #contents class=\"contentContainer\">\r\n      <ng-content></ng-content>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host .alert{display:flex}:host .alert.modal{align-items:center;height:100%;justify-content:center;left:0;position:fixed;top:0;width:100%;z-index:1000}:host .alert.modal .container{height:auto;max-height:50vh}:host .alert.modal .container .contentContainer.content{display:block;font:14px var(--fontFamily);height:calc(100% - 72px);overflow:auto;padding:4px 53px 20px}:host .alert.modal .container .contentContainer.content ::ng-deep span{display:block}:host .backOverlay{background-color:transparent;bottom:0;left:0;opacity:1;position:fixed;right:0;top:0;transition:opacity 225ms cubic-bezier(.4,0,.2,1) 0ms}:host .backVisible{background-color:var(--alert-overlayColor);opacity:.8}:host .container{border-radius:4px;box-shadow:0 1px 3px rgba(0,0,0,.2);opacity:1;outline:none;transition:opacity 225ms cubic-bezier(.4,0,.2,1) 0ms;z-index:1}:host .container .alertHeader{align-items:center;color:rgba(0,0,0,.87);display:flex;max-height:100%;position:relative;transition:box-shadow .3s cubic-bezier(.4,0,.2,1) 0ms}:host .container .alertHeader .inlineContainer{align-items:center;display:flex;flex-grow:1;overflow:hidden;padding-right:12px}:host .container .alertHeader .headerLabel{align-items:center;display:flex}:host .container .alertHeader .headerLabel .icon{border-bottom-left-radius:4px;border-top-left-radius:4px;display:inline-flex;padding:14px 12px}:host .container .alertHeader .headerLabel .mainLabel{font:700 12px var(--fontFamily);font-weight:700;padding:0 10px 0 0}:host .container .alertHeader .closeIcon{display:flex;justify-content:flex-end}:host .container .alertHeader .closeIcon svg{cursor:pointer;height:20px;width:20px}:host .container .alertHeader .spacer{font:12px var(--fontFamily);font-weight:bolder;margin-right:10px}:host .container .alertHeader .inlineText{font:12px var(--fontFamily);overflow:hidden;text-overflow:ellipsis;white-space:nowrap}:host .container .contentContainer:not(.content){display:none}:host .container .content{display:block;font:12px var(--fontFamily);padding:4px 53px 20px}"]
            },] }
];
DxcAlertComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcAlertComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    type: [{ type: Input }],
    mode: [{ type: Input }],
    inlineText: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onClose: [{ type: Output }],
    content: [{ type: ViewChild, args: ["contents", { static: true },] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFsZXJ0LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWFsZXJ0L2R4Yy1hbGVydC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLE1BQU0sRUFDTixZQUFZLEVBQ1osU0FBUyxFQUNULFVBQVUsR0FFWCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQVE3RCxNQUFNLE9BQU8saUJBQWlCO0lBbUM1QixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQWpDMUIsU0FBSSxHQUFXLE1BQU0sQ0FBQztRQUN0QixTQUFJLEdBQVcsUUFBUSxDQUFDO1FBYXZCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzVDLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBR3ZCLFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxPQUFPO1NBQ3BCLENBQUM7UUFFRixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxRQUFRO1lBQ2QsTUFBTSxFQUFFLElBQUk7WUFDWixJQUFJLEVBQUUsTUFBTTtZQUNaLElBQUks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QUFXO2dCQUNyQixnaElBQXlDO2dCQUV6QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2FBQ3RCOzs7WUFSUSxRQUFROzs7d0JBVWQsV0FBVyxTQUFDLE9BQU87bUJBQ25CLEtBQUs7bUJBQ0wsS0FBSzt5QkFDTCxLQUFLO3FCQUNMLEtBQUs7bUJBQ0wsS0FBSzs0QkFDTCxLQUFLO3NCQVNMLE1BQU07c0JBRU4sU0FBUyxTQUFDLFVBQVUsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBWaWV3Q2hpbGQsXHJcbiAgRWxlbWVudFJlZixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1hbGVydFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWFsZXJ0LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1hbGVydC5jb21wb25lbnQuc2Nzc1wiXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNBbGVydENvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBJbnB1dCgpIHR5cGU6IHN0cmluZyA9IFwiaW5mb1wiO1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZyA9IFwiaW5saW5lXCI7XHJcbiAgQElucHV0KCkgaW5saW5lVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xvc2UgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBpc0Nsb3NlVmlzaWJsZSA9IGZhbHNlO1xyXG4gIEBWaWV3Q2hpbGQoXCJjb250ZW50c1wiLCB7IHN0YXRpYzogdHJ1ZSB9KSBjb250ZW50OiBFbGVtZW50UmVmO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIxMjBweFwiLFxyXG4gICAgbGFyZ2U6IFwiMjQwcHhcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIixcclxuICB9O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwiaW5saW5lXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICB0eXBlOiBcImluZm9cIixcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pc0Nsb3NlVmlzaWJsZSA9IHRoaXMub25DbG9zZS5vYnNlcnZlcnMubGVuZ3RoID4gMDtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAuY29udGFpbmVyIHtcclxuICAgICAgICBmb250LXNpemU6IDEycHg7XHJcbiAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICBib3gtc2hhZG93OiAwcHggM3B4IDZweCAjMDAwMDAwMTI7XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNHB4O1xyXG4gICAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICB6LWluZGV4OiAzMDA7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyl9XHJcbiAgICAgIGN1cnNvcjogZGVmYXVsdDtcclxuICAgICAgICAke2lucHV0cy5tb2RlICYmIGlucHV0cy5tb2RlID09PSBcIm1vZGFsXCJcclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogY3NzYGB9XHJcbiAgICAgICAgJHt0aGlzLnNldEJhY2tncm91bmRDb2xvckJ5QWxlcnRUeXBlKGlucHV0cy50eXBlKX1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldEJhY2tncm91bmRDb2xvckJ5QWxlcnRUeXBlKHR5cGU6IHN0cmluZykge1xyXG4gICAgc3dpdGNoICh0eXBlKSB7XHJcbiAgICAgIGNhc2UgXCJpbmZvXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWFsZXJ0LWluZm9Db2xvcik7XHJcbiAgICAgICAgYDtcclxuICAgICAgY2FzZSBcImNvbmZpcm1cIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYWxlcnQtY29uZmlybUNvbG9yKTtcclxuICAgICAgICBgO1xyXG4gICAgICBjYXNlIFwid2FybmluZ1wiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAgdmFyKC0tYWxlcnQtd2FybmluZ0NvbG9yKTtcclxuICAgICAgICBgO1xyXG4gICAgICBjYXNlIFwiZXJyb3JcIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYWxlcnQtZXJyb3JDb2xvcik7XHJcbiAgICAgICAgYDtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYWxlcnQtZXJyb3JDb2xvcik7XHJcbiAgICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsb3NlLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpIHtcclxuICAgIGlmIChcclxuICAgICAgdGhpcy5jb250ZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LmNoaWxkcmVuLmxlbmd0aCA+IDBcclxuICAgICkge1xyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5jbGFzc0xpc3QuYWRkKFwiY29udGVudFwiKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19