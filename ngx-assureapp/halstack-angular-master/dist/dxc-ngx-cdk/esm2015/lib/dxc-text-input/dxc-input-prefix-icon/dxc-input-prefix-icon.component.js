import { coerceNumberProperty } from '@angular/cdk/coercion';
import { Input } from '@angular/core';
import { InputTextService } from '../services/inputText.service';
import { Component, EventEmitter, HostBinding, HostListener, Output, } from "@angular/core";
export class DxcInputPrefixIconComponent {
    constructor(service) {
        this.service = service;
        this.onClickPrefix = new EventEmitter();
        this.hasOnClick = false;
        this.isDisabled = false;
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    prefixClicked() {
        this.onClickPrefix.emit();
    }
    ngOnChanges() { }
    ngOnInit() {
        this.service.isDisabled.subscribe((value) => {
            if (value) {
                this.isDisabled = value;
            }
        });
        if (this.onClickPrefix.observers.length > 0) {
            this.hasOnClick = true;
        }
    }
}
DxcInputPrefixIconComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-input-prefix-icon",
                template: "<div class=\"containerIcon\" [tabindex]=\"hasOnClick && !isDisabled ? tabIndexValue : -1\">\r\n  <ng-content></ng-content>\r\n</div>\r\n"
            },] }
];
DxcInputPrefixIconComponent.ctorParameters = () => [
    { type: InputTextService }
];
DxcInputPrefixIconComponent.propDecorators = {
    tabIndexValue: [{ type: Input }],
    onClickPrefix: [{ type: Output }],
    hasOnClick: [{ type: HostBinding, args: ["class.onClickIconElement",] }],
    prefixClicked: [{ type: HostListener, args: ["click",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWlucHV0LXByZWZpeC1pY29uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXByZWZpeC1pY29uL2R4Yy1pbnB1dC1wcmVmaXgtaWNvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDN0QsT0FBTyxFQUFFLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0QyxPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUNqRSxPQUFPLEVBQ0wsU0FBUyxFQUNULFlBQVksRUFDWixXQUFXLEVBQ1gsWUFBWSxFQUVaLE1BQU0sR0FDUCxNQUFNLGVBQWUsQ0FBQztBQU12QixNQUFNLE9BQU8sMkJBQTJCO0lBa0J0QyxZQUFvQixPQUF5QjtRQUF6QixZQUFPLEdBQVAsT0FBTyxDQUFrQjtRQVQ1QixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ25DLGVBQVUsR0FBWSxLQUFLLENBQUM7UUFNckUsZUFBVSxHQUFZLEtBQUssQ0FBQztJQUVvQixDQUFDO0lBakJqRCxJQUNJLGFBQWE7UUFDZixPQUFPLElBQUksQ0FBQyxjQUFjLENBQUM7SUFDN0IsQ0FBQztJQUNELElBQUksYUFBYSxDQUFDLEtBQWE7UUFDN0IsSUFBSSxDQUFDLGNBQWMsR0FBRyxvQkFBb0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNwRCxDQUFDO0lBS3NCLGFBQWE7UUFDbEMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLEVBQUUsQ0FBQztJQUM1QixDQUFDO0lBTU0sV0FBVyxLQUFVLENBQUM7SUFFN0IsUUFBUTtRQUNOLElBQUksQ0FBQyxPQUFPLENBQUMsVUFBVSxDQUFDLFNBQVMsQ0FBQyxDQUFDLEtBQUssRUFBRSxFQUFFO1lBQzFDLElBQUksS0FBSyxFQUFFO2dCQUNULElBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSyxDQUFDO2FBQ3pCO1FBQ0gsQ0FBQyxDQUFDLENBQUM7UUFDSCxJQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsU0FBUyxDQUFDLE1BQU0sR0FBRyxDQUFDLEVBQUM7WUFDekMsSUFBSSxDQUFDLFVBQVUsR0FBRyxJQUFJLENBQUM7U0FDeEI7SUFDSCxDQUFDOzs7WUFuQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSx1QkFBdUI7Z0JBQ2pDLG9KQUFxRDthQUN0RDs7O1lBYlEsZ0JBQWdCOzs7NEJBZXRCLEtBQUs7NEJBUUwsTUFBTTt5QkFDTixXQUFXLFNBQUMsMEJBQTBCOzRCQUV0QyxZQUFZLFNBQUMsT0FBTyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuaW1wb3J0IHsgSW5wdXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSW5wdXRUZXh0U2VydmljZSB9IGZyb20gJy4uL3NlcnZpY2VzL2lucHV0VGV4dC5zZXJ2aWNlJztcclxuaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIEhvc3RMaXN0ZW5lcixcclxuICBPbkNoYW5nZXMsXHJcbiAgT3V0cHV0LFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtaW5wdXQtcHJlZml4LWljb25cIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1pbnB1dC1wcmVmaXgtaWNvbi5jb21wb25lbnQuaHRtbFwiLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjSW5wdXRQcmVmaXhJY29uQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3Mub25DbGlja0ljb25FbGVtZW50XCIpIGhhc09uQ2xpY2s6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcImNsaWNrXCIpIHByZWZpeENsaWNrZWQoKSB7XHJcbiAgICB0aGlzLm9uQ2xpY2tQcmVmaXguZW1pdCgpO1xyXG4gIH1cclxuXHJcbiAgaXNEaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHNlcnZpY2U6IElucHV0VGV4dFNlcnZpY2UpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5zZXJ2aWNlLmlzRGlzYWJsZWQuc3Vic2NyaWJlKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUpIHtcclxuICAgICAgICB0aGlzLmlzRGlzYWJsZWQgPSB2YWx1ZTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBpZih0aGlzLm9uQ2xpY2tQcmVmaXgub2JzZXJ2ZXJzLmxlbmd0aCA+IDApe1xyXG4gICAgICB0aGlzLmhhc09uQ2xpY2sgPSB0cnVlO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=