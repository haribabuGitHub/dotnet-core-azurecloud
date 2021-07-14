import { Component, Input, Output, EventEmitter, HostBinding, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { coerceNumberProperty, coerceArray } from "@angular/cdk/coercion";
import { css } from "emotion";
export class DxcPaginatorComponent {
    constructor() {
        this.showGoToPage = false;
        this.showDefaultCounter = true;
        this.onGoToPage = new EventEmitter();
        this.itemsPerPageFunction = new EventEmitter();
        this.buttonMargin = { left: "xxsmall", right: "xxsmall" };
        this.selectMargin = { left: "xxsmall", right: "small" };
        this.firstImgSrc = "assets/previousPage.svg";
        this.prevImgSrc = "assets/previous.svg";
        this.nextImgSrc = "assets/next.svg";
        this.lastImgSrc = "assets/nextPage.svg";
        this.showFirst = false;
        this.showLast = false;
        this.showNext = false;
        this.showPrev = false;
        this.defaultInputs = new BehaviorSubject({
            currentPage: 1,
            itemsPerPage: 5,
            totalItems: 1,
            paginationActions: 0,
            itemsPerPageOptions: [],
            tabIndexValue: 0
        });
        this.currentPage = 1;
        this.itemsPerPage = 5;
        this.totalItems = 1;
    }
    get currentPage() {
        return this._currentPage;
    }
    set currentPage(value) {
        this._currentPage = coerceNumberProperty(value);
    }
    get itemsPerPage() {
        return this._itemsPerPage;
    }
    set itemsPerPage(value) {
        this._itemsPerPage = coerceNumberProperty(value);
    }
    get totalItems() {
        return this._totalItems;
    }
    set totalItems(value) {
        this._totalItems = coerceNumberProperty(value);
    }
    get paginationActions() {
        return this._paginationActions;
    }
    set paginationActions(value) {
        this._paginationActions = coerceArray(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        this.calculateInternalValues(this.defaultInputs.getValue());
        this.setButtonVisibility(this.paginationActions);
        this.className = `${this.getDynamicStyle()}`;
    }
    ngOnChanges(changes) {
        this.selectOptions = [];
        if (this.itemsPerPageOptions) {
            this.itemsPerPageOptions.map((value) => {
                const option = { label: value.toString(), value: value };
                this.selectOptions.push(option);
            });
        }
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.calculateInternalValues(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle()}`;
    }
    onFirstHandler($event) {
        this.onGoToPage.emit(1);
    }
    onNextHandler($event) {
        this.onGoToPage.emit(+this.currentPage + 1);
    }
    onPrevHandler($event) {
        this.onGoToPage.emit(+this.currentPage - 1);
    }
    onLastHandler($event) {
        this.onGoToPage.emit(this.totalPages);
    }
    onItemsPerPageHandler($event) {
        this.itemsPerPageFunction.emit($event);
    }
    goToPageHandler($event) {
        this.onGoToPage.emit($event);
    }
    setButtonVisibility(paginationActions) {
        if (paginationActions) {
            paginationActions.forEach((item) => {
                switch (item) {
                    case "first":
                        this.showFirst = true;
                        break;
                    case "next":
                        this.showNext = true;
                        break;
                    case "prev":
                        this.showPrev = true;
                        break;
                    case "last":
                        this.showLast = true;
                        break;
                }
            });
        }
        else {
            this.showFirst = true;
            this.showNext = true;
            this.showPrev = true;
            this.showLast = true;
        }
    }
    calculateInternalValues(input) {
        this.totalPages = Math.ceil(input.totalItems / input.itemsPerPage);
        this.currentPageInternal =
            input.currentPage === -1 ? this.totalPages : input.currentPage;
        this.minItemsPerPage =
            this.currentPageInternal === 1
                ? this.currentPageInternal
                : (this.currentPageInternal - 1) * input.itemsPerPage + 1;
        this.maxItemsPerPage =
            this.minItemsPerPage - 1 + +input.itemsPerPage > +input.totalItems
                ? input.totalItems
                : this.minItemsPerPage - 1 + +input.itemsPerPage;
    }
    getDynamicStyle() {
        return css `
      .mat-select-trigger {
        margin-top: 10px;
      }
      .mat-button-disabled {
        background-color: transparent !important;
        opacity: 0.3 !important;
      }
    `;
    }
}
DxcPaginatorComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-paginator",
                template: "<div class=\"paginator-container\">\r\n  <div class=\"labels-container\">\r\n    <span *ngIf=\"itemsPerPageOptions\" class=\"items-per-page\">\r\n      <span>Items per page</span>\r\n      <dxc-select\r\n        (onChange)=\"onItemsPerPageHandler($event)\"\r\n        [value]=\"itemsPerPage\"\r\n        [margin]=\"selectMargin\"\r\n        size=\"small\"\r\n        [tabIndexValue]=\"tabIndexValue\"\r\n      >\r\n        <dxc-select-option\r\n          *ngFor=\"let option of selectOptions\"\r\n          [label]=\"option.label\"\r\n          [value]=\"option.value\"\r\n        ></dxc-select-option>\r\n      </dxc-select>\r\n    </span>\r\n\r\n    <span class=\"total-items-container\" *ngIf=\"showDefaultCounter\">\r\n      {{ minItemsPerPage }} to {{ maxItemsPerPage }} of {{ totalItems }}\r\n    </span>\r\n\r\n    <dxc-button\r\n      *ngIf=\"showFirst\"\r\n      mode=\"secondary\"\r\n      (onClick)=\"onFirstHandler($event)\"\r\n      size=\"small\"\r\n      [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"firstImgSrc\"\r\n      [disabled]=\"currentPageInternal === 1\"\r\n      [tabIndexValue]=\"tabIndexValue\"\r\n    ></dxc-button>\r\n    <dxc-button\r\n      *ngIf=\"showPrev\"\r\n      mode=\"secondary\"\r\n      (onClick)=\"onPrevHandler($event)\"\r\n      size=\"small\"\r\n      [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"prevImgSrc\"\r\n      [disabled]=\"currentPageInternal === 1\"\r\n      [tabIndexValue]=\"tabIndexValue\"\r\n    ></dxc-button>\r\n    <span *ngIf=\"!showGoToPage\"> Page: {{ currentPageInternal }} of {{ totalPages }} </span>\r\n    <span *ngIf=\"showGoToPage\" class=\"go-to-page\">\r\n      <span>Go to page</span>\r\n      <dxc-select\r\n        (onChange)=\"goToPageHandler($event)\"\r\n        [value]=\"currentPage\"\r\n        [margin]=\"selectMargin\"\r\n        size=\"small\"\r\n        [tabIndexValue]=\"tabIndexValue\"\r\n      >\r\n        <dxc-select-option\r\n          *ngFor=\"let item of [].constructor(totalPages); let i = index\"\r\n          [label]=\"i + 1\"\r\n          [value]=\"i + 1\"\r\n        ></dxc-select-option>\r\n      </dxc-select>\r\n    </span>\r\n    <dxc-button\r\n      *ngIf=\"showNext\"\r\n      mode=\"secondary\"\r\n      (onClick)=\"onNextHandler($event)\"\r\n      size=\"small\"\r\n      [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"nextImgSrc\"\r\n      [disabled]=\"currentPageInternal === totalPages\"\r\n      [tabIndexValue]=\"tabIndexValue\"\r\n    >\r\n  </dxc-button>\r\n    <dxc-button\r\n      *ngIf=\"showLast\"\r\n      mode=\"secondary\"\r\n      (onClick)=\"onLastHandler($event)\"\r\n      size=\"small\"\r\n      [margin]=\"buttonMargin\"\r\n      [iconSrc]=\"lastImgSrc\"\r\n      [disabled]=\"currentPageInternal === totalPages\"\r\n      [tabIndexValue]=\"tabIndexValue\"\r\n    >\r\n  </dxc-button>\r\n  </div>\r\n</div>\r\n",
                styles: [".go-to-page,.items-per-page{align-items:center;display:flex}.go-to-page span,.items-per-page span{white-space:nowrap}.pagination{align-items:center;display:flex;flex-direction:row;justify-content:center;margin-top:20px}.paginator-container{background-color:var(--paginator-paginatorBackgroundColor);color:var(--paginator-paginatorFontColor);display:flex}.total-items-container{margin-right:30px}.labels-container{align-items:center;display:flex;font-family:var(--fontFamily);font-size:14px;justify-content:flex-end;margin:0 40px 0 20px;width:100%}"]
            },] }
];
DxcPaginatorComponent.ctorParameters = () => [];
DxcPaginatorComponent.propDecorators = {
    currentPage: [{ type: Input }],
    itemsPerPage: [{ type: Input }],
    totalItems: [{ type: Input }],
    paginationActions: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    itemsPerPageOptions: [{ type: Input }],
    showGoToPage: [{ type: Input }],
    showDefaultCounter: [{ type: Input }],
    onGoToPage: [{ type: Output }],
    itemsPerPageFunction: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXBhZ2luYXRvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1wYWdpbmF0b3IvZHhjLXBhZ2luYXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFFWixXQUFXLEdBQ1osTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsb0JBQW9CLEVBQUUsV0FBVyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDMUUsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQU85QixNQUFNLE9BQU8scUJBQXFCO0lBb0ZoQztRQXJDZ0IsaUJBQVksR0FBWSxLQUFLLENBQUM7UUFDOUIsdUJBQWtCLEdBQVksSUFBSSxDQUFDO1FBQ3pDLGVBQVUsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUN4RCx5QkFBb0IsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUk1RSxpQkFBWSxHQUFHLEVBQUUsSUFBSSxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsU0FBUyxFQUFFLENBQUM7UUFDckQsaUJBQVksR0FBRyxFQUFFLElBQUksRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLE9BQU8sRUFBRSxDQUFDO1FBQ25ELGdCQUFXLEdBQUcseUJBQXlCLENBQUM7UUFDeEMsZUFBVSxHQUFHLHFCQUFxQixDQUFDO1FBQ25DLGVBQVUsR0FBRyxpQkFBaUIsQ0FBQztRQUMvQixlQUFVLEdBQUcscUJBQXFCLENBQUM7UUFXbkMsY0FBUyxHQUFZLEtBQUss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WSxHQUFHLENBQUMsQ0FBQztRQUM5RCxJQUFJLENBQUMsZUFBZTtZQUNsQixJQUFJLENBQUMsZUFBZSxHQUFHLENBQUMsR0FBRyxDQUFDLEtBQUssQ0FBQyxZQUFZLEdBQUcsQ0FBQyxLQUFLLENBQUMsVUFBVTtnQkFDaEUsQ0FBQyxDQUFDLEtBQUssQ0FBQyxVQUFVO2dCQUNsQixDQUFDLENBQUMsSUFBSSxDQUFDLGVBQWUsR0FBRyxDQUFDLEdBQUcsQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDO0lBQ3ZELENBQUM7SUFFRCxlQUFlO1FBQ2IsT0FBTyxHQUFHLENBQUE7Ozs7Ozs7O0tBUVQsQ0FBQztJQUNKLENBQUM7OztZQW5NRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGVBQWU7Z0JBQ3pCLG95RkFBNkM7O2FBRTlDOzs7OzBCQUVFLEtBQUs7MkJBU0wsS0FBSzt5QkFTTCxLQUFLO2dDQVNMLEtBQUs7NEJBU0wsS0FBSztrQ0FTTCxLQUFLOzJCQUNMLEtBQUs7aUNBQ0wsS0FBSzt5QkFDTCxNQUFNO21DQUNOLE1BQU07d0JBRU4sV0FBVyxTQUFDLE9BQU8iLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5LCBjb2VyY2VBcnJheSB9IGZyb20gXCJAYW5ndWxhci9jZGsvY29lcmNpb25cIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1wYWdpbmF0b3JcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1wYWdpbmF0b3IuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXBhZ2luYXRvci5jb21wb25lbnQuc2Nzc1wiXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1BhZ2luYXRvckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KClcclxuICBnZXQgY3VycmVudFBhZ2UoKTogbnVtYmVyIHtcclxuICAgIHJldHVybiB0aGlzLl9jdXJyZW50UGFnZTtcclxuICB9XHJcbiAgc2V0IGN1cnJlbnRQYWdlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2N1cnJlbnRQYWdlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9jdXJyZW50UGFnZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgaXRlbXNQZXJQYWdlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5faXRlbXNQZXJQYWdlO1xyXG4gIH1cclxuICBzZXQgaXRlbXNQZXJQYWdlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2l0ZW1zUGVyUGFnZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfaXRlbXNQZXJQYWdlO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0b3RhbEl0ZW1zKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdG90YWxJdGVtcztcclxuICB9XHJcbiAgc2V0IHRvdGFsSXRlbXModmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdG90YWxJdGVtcyA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdG90YWxJdGVtcztcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcGFnaW5hdGlvbkFjdGlvbnMoKTogQXJyYXk8c3RyaW5nPiB7XHJcbiAgICByZXR1cm4gdGhpcy5fcGFnaW5hdGlvbkFjdGlvbnM7XHJcbiAgfVxyXG4gIHNldCBwYWdpbmF0aW9uQWN0aW9ucyh2YWx1ZTogQXJyYXk8c3RyaW5nPikge1xyXG4gICAgdGhpcy5fcGFnaW5hdGlvbkFjdGlvbnMgPSBjb2VyY2VBcnJheSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3BhZ2luYXRpb25BY3Rpb25zO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIGl0ZW1zUGVyUGFnZU9wdGlvbnM6IG51bWJlcltdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaG93R29Ub1BhZ2U6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2hvd0RlZmF1bHRDb3VudGVyOiBib29sZWFuID0gdHJ1ZTtcclxuICBAT3V0cHV0KCkgb25Hb1RvUGFnZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgaXRlbXNQZXJQYWdlRnVuY3Rpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgYnV0dG9uTWFyZ2luID0geyBsZWZ0OiBcInh4c21hbGxcIiwgcmlnaHQ6IFwieHhzbWFsbFwiIH07XHJcbiAgc2VsZWN0TWFyZ2luID0geyBsZWZ0OiBcInh4c21hbGxcIiwgcmlnaHQ6IFwic21hbGxcIiB9O1xyXG4gIGZpcnN0SW1nU3JjID0gXCJhc3NldHMvcHJldmlvdXNQYWdlLnN2Z1wiO1xyXG4gIHByZXZJbWdTcmMgPSBcImFzc2V0cy9wcmV2aW91cy5zdmdcIjtcclxuICBuZXh0SW1nU3JjID0gXCJhc3NldHMvbmV4dC5zdmdcIjtcclxuICBsYXN0SW1nU3JjID0gXCJhc3NldHMvbmV4dFBhZ2Uuc3ZnXCI7XHJcblxyXG4gIHRvdGFsUGFnZXM6IG51bWJlcjtcclxuICBjdXJyZW50UGFnZUludGVybmFsOiBudW1iZXI7XHJcbiAgbWluSXRlbXNQZXJQYWdlOiBudW1iZXI7XHJcbiAgbWF4SXRlbXNQZXJQYWdlOiBudW1iZXI7XHJcbiAgc2VsZWN0T3B0aW9uczoge1xyXG4gICAgbGFiZWw6IHN0cmluZztcclxuICAgIHZhbHVlOiBhbnk7XHJcbiAgfVtdO1xyXG5cclxuICBzaG93Rmlyc3Q6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBzaG93TGFzdDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHNob3dOZXh0OiBib29sZWFuID0gZmFsc2U7XHJcbiAgc2hvd1ByZXY6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBjdXJyZW50UGFnZTogMSxcclxuICAgIGl0ZW1zUGVyUGFnZTogNSxcclxuICAgIHRvdGFsSXRlbXM6IDEsXHJcbiAgICBwYWdpbmF0aW9uQWN0aW9uczogMCxcclxuICAgIGl0ZW1zUGVyUGFnZU9wdGlvbnM6IFtdLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHtcclxuICAgIHRoaXMuY3VycmVudFBhZ2UgPSAxO1xyXG4gICAgdGhpcy5pdGVtc1BlclBhZ2UgPSA1O1xyXG4gICAgdGhpcy50b3RhbEl0ZW1zID0gMTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jYWxjdWxhdGVJbnRlcm5hbFZhbHVlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgICB0aGlzLnNldEJ1dHRvblZpc2liaWxpdHkodGhpcy5wYWdpbmF0aW9uQWN0aW9ucyk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKCl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICB0aGlzLnNlbGVjdE9wdGlvbnMgPSBbXTtcclxuICAgIGlmICh0aGlzLml0ZW1zUGVyUGFnZU9wdGlvbnMpIHtcclxuICAgICAgdGhpcy5pdGVtc1BlclBhZ2VPcHRpb25zLm1hcCgodmFsdWUpID0+IHtcclxuICAgICAgICBjb25zdCBvcHRpb24gPSB7IGxhYmVsOiB2YWx1ZS50b1N0cmluZygpLCB2YWx1ZTogdmFsdWUgfTtcclxuICAgICAgICB0aGlzLnNlbGVjdE9wdGlvbnMucHVzaChvcHRpb24pO1xyXG4gICAgICB9KTtcclxuICAgIH1cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jYWxjdWxhdGVJbnRlcm5hbFZhbHVlcyh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICAuLi5pbnB1dHMsXHJcbiAgICB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uRmlyc3RIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uR29Ub1BhZ2UuZW1pdCgxKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbk5leHRIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uR29Ub1BhZ2UuZW1pdCgrdGhpcy5jdXJyZW50UGFnZSArIDEpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uUHJldkhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Hb1RvUGFnZS5lbWl0KCt0aGlzLmN1cnJlbnRQYWdlIC0gMSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25MYXN0SGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkdvVG9QYWdlLmVtaXQodGhpcy50b3RhbFBhZ2VzKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkl0ZW1zUGVyUGFnZUhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuaXRlbXNQZXJQYWdlRnVuY3Rpb24uZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgZ29Ub1BhZ2VIYW5kbGVyKCRldmVudDogYW55KSB7XHJcbiAgICB0aGlzLm9uR29Ub1BhZ2UuZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRCdXR0b25WaXNpYmlsaXR5KHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+KSB7XHJcbiAgICBpZiAocGFnaW5hdGlvbkFjdGlvbnMpIHtcclxuICAgICAgcGFnaW5hdGlvbkFjdGlvbnMuZm9yRWFjaCgoaXRlbSkgPT4ge1xyXG4gICAgICAgIHN3aXRjaCAoaXRlbSkge1xyXG4gICAgICAgICAgY2FzZSBcImZpcnN0XCI6XHJcbiAgICAgICAgICAgIHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIFwibmV4dFwiOlxyXG4gICAgICAgICAgICB0aGlzLnNob3dOZXh0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIFwicHJldlwiOlxyXG4gICAgICAgICAgICB0aGlzLnNob3dQcmV2ID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIFwibGFzdFwiOlxyXG4gICAgICAgICAgICB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2hvd0ZpcnN0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5zaG93TmV4dCA9IHRydWU7XHJcbiAgICAgIHRoaXMuc2hvd1ByZXYgPSB0cnVlO1xyXG4gICAgICB0aGlzLnNob3dMYXN0ID0gdHJ1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlSW50ZXJuYWxWYWx1ZXMoaW5wdXQ6IGFueSkge1xyXG4gICAgdGhpcy50b3RhbFBhZ2VzID0gTWF0aC5jZWlsKGlucHV0LnRvdGFsSXRlbXMgLyBpbnB1dC5pdGVtc1BlclBhZ2UpO1xyXG4gICAgdGhpcy5jdXJyZW50UGFnZUludGVybmFsID1cclxuICAgICAgaW5wdXQuY3VycmVudFBhZ2UgPT09IC0xID8gdGhpcy50b3RhbFBhZ2VzIDogaW5wdXQuY3VycmVudFBhZ2U7XHJcbiAgICB0aGlzLm1pbkl0ZW1zUGVyUGFnZSA9XHJcbiAgICAgIHRoaXMuY3VycmVudFBhZ2VJbnRlcm5hbCA9PT0gMVxyXG4gICAgICAgID8gdGhpcy5jdXJyZW50UGFnZUludGVybmFsXHJcbiAgICAgICAgOiAodGhpcy5jdXJyZW50UGFnZUludGVybmFsIC0gMSkgKiBpbnB1dC5pdGVtc1BlclBhZ2UgKyAxO1xyXG4gICAgdGhpcy5tYXhJdGVtc1BlclBhZ2UgPVxyXG4gICAgICB0aGlzLm1pbkl0ZW1zUGVyUGFnZSAtIDEgKyAraW5wdXQuaXRlbXNQZXJQYWdlID4gK2lucHV0LnRvdGFsSXRlbXNcclxuICAgICAgICA/IGlucHV0LnRvdGFsSXRlbXNcclxuICAgICAgICA6IHRoaXMubWluSXRlbXNQZXJQYWdlIC0gMSArICtpbnB1dC5pdGVtc1BlclBhZ2U7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAubWF0LXNlbGVjdC10cmlnZ2VyIHtcclxuICAgICAgICBtYXJnaW4tdG9wOiAxMHB4O1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtYnV0dG9uLWRpc2FibGVkIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB0cmFuc3BhcmVudCAhaW1wb3J0YW50O1xyXG4gICAgICAgIG9wYWNpdHk6IDAuMyAhaW1wb3J0YW50O1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=